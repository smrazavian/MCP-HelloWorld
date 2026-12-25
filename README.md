# HelloWorld MCP (.NET)

یک نمونه‌ی ساده و کامل از سرور **MCP (Model Context Protocol)** با C# و .NET 8، ساخته‌شده با
[SDK رسمی MCP برای C#](https://github.com/modelcontextprotocol/csharp-sdk) (`ModelContextProtocol`).

سرور از طریق **stdio** با کلاینت‌های MCP (مثل Claude Desktop، VS Code Copilot و MCP Inspector)
ارتباط برقرار می‌کند و سه ابزار نمونه در اختیار مدل قرار می‌دهد:

| ابزار | توضیح | ورودی | خروجی |
|-------|-------|-------|--------|
| `hello` | سلام کردن به یک نام | `name` (پیش‌فرض: `"World"`) | `Hello, {name}!` |
| `add` | جمع دو عدد | `a`, `b` | حاصل جمع |
| `get_time` | زمان و تاریخ محلی فعلی | — | رشته ISO 8601 |

## ساختار پروژه

```
HelloWorld/
├── HelloWorld.sln
├── .vscode/
│   └── mcp.json                  # معرفی سرور به VS Code
├── HelloWorldMcp/
│   ├── HelloWorldMcp.csproj
│   ├── Program.cs                # راه‌اندازی سرور و اتصال stdio
│   └── Tools/
│       └── HelloTools.cs         # تعریف ابزارها (Tools)
├── nuget.config                  # استفاده فقط از nuget.org (جلوگیری از خطای فیدهای داخلی)
├── .gitignore
└── README.md
```

## پیش‌نیازها

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) یا بالاتر
- (اختیاری) [Node.js](https://nodejs.org/) برای اجرای MCP Inspector

## ساخت و اجرا

```bash
# ساخت پروژه
dotnet build

# اجرای مستقیم سرور (منتظر پیام‌های JSON-RPC روی stdin می‌ماند)
dotnet run --project HelloWorldMcp
```

> **نکته:** این یک برنامه‌ی کنسولی تعاملی نیست. سرور روی stdin منتظر پیام می‌ماند و
> پیام‌ها را روی stdout برمی‌گرداند؛ به همین دلیل اگر مستقیم اجرایش کنید چیزی چاپ نمی‌شود و
> باید توسط یک کلاینت MCP اجرا شود. همه‌ی لاگ‌ها به **stderr** می‌روند تا جریان JSON-RPC روی
> stdout خراب نشود.

## تست با MCP Inspector

ساده‌ترین راه تست، استفاده از MCP Inspector است:

```bash
npx @modelcontextprotocol/inspector dotnet run --project HelloWorldMcp/HelloWorldMcp.csproj
```

سپس در مرورگری که باز می‌شود روی **Connect** کلیک کنید، از تب **Tools** ابزار `hello` را
انتخاب و با `name = "MCP"` اجرا کنید. خروجی باید `Hello, MCP!` باشد.

## اتصال به کلاینت‌ها

### VS Code (GitHub Copilot – Agent Mode)

فایل `.vscode/mcp.json` از قبل در پروژه ساخته شده است. کافی است پوشه را در VS Code باز کنید و
سرور `helloworld-mcp` را در حالت Agent فعال کنید.

### Claude Desktop

فایل تنظیمات Claude Desktop را باز کنید:

- Windows: `%APPDATA%\Claude\claude_desktop_config.json`
- macOS: `~/Library/Application Support/Claude/claude_desktop_config.json`

و این را اضافه کنید (مسیر را با مسیر واقعی پروژه جایگزین کنید):

```json
{
  "mcpServers": {
    "helloworld": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "D:\\My Software Projects\\Develop\\.Net\\MCP\\HelloWorld\\HelloWorldMcp\\HelloWorldMcp.csproj"
      ]
    }
  }
}
```

در محیط واقعی معمولاً بهتر است ابتدا `dotnet publish -c Release -o publish` بگیرید و در تنظیمات
مستقیم به فایل اجراشده‌ی داخل پوشه‌ی `publish` اشاره کنید تا هر بار کامپایل انجام نشود:

```json
{
  "mcpServers": {
    "helloworld": {
      "command": "D:\\path\\to\\HelloWorld\\HelloWorldMcp\\publish\\HelloWorldMcp.exe"
    }
  }
}
```

## افزودن ابزار جدید

کافی است در کلاس `HelloTools` (یا هر کلاس دیگری که `[McpServerToolType]` دارد) متد جدیدی
با `[McpServerTool]` اضافه کنید؛ بقیه‌ی کارها (کشف و ثبت خودکار) توسط
`WithToolsFromAssembly()` انجام می‌شود:

```csharp
[McpServerTool(Name = "goodbye")]
[Description("Says goodbye to the given name.")]
public static string Goodbye(
    [Description("Name of the person to say goodbye to.")] string name)
{
    return $"Goodbye, {name}! See you soon.";
}
```

توضیحات `[Description]` برای مدل خوانده می‌شوند و کیفیت انتخاب ابزار توسط مدل را بالا می‌برند.

## پکیج‌ها و نسخه‌ها

- `ModelContextProtocol` نسخه‌ی **2.4.1** — SDK رسمی MCP برای C# (این نسخه هنوز از `net8.0` پشتیبانی می‌کند؛
  نسخه‌ی 2.5.0 پشتیبانی از `net8.0` را حذف کرده و برای `net10.0`/`net11.0` عرضه شده است).
- `Microsoft.Extensions.Hosting` نسخه‌ی **10.0.14** — برای `Host.CreateApplicationBuilder` (همان نسخه‌ای که
  SDK به‌صورت transitive استفاده می‌کند).

اگر روزی پروژه را به .NET 10+ ارتقا دادید، می‌توانید پکیج‌ها را به آخرین نسخه به‌روزرسانی کنید:

```bash
dotnet add HelloWorldMcp/HelloWorldMcp.csproj package ModelContextProtocol
```

> فایل `nuget.config` در ریشه‌ی پروژه فقط منبع `nuget.org` را فعال می‌کند تا اگر فید داخلی
> سازمان (مثل `tfs:8080`) در دسترس نبود، restore/build با خطای `NU1301` متوقف نشود. اگر به آن
> فید نیاز دارید، می‌توانید آن را به همین فایل یا `%APPDATA%\NuGet\NuGet.Config` برگردانید.

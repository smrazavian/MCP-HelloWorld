# HelloWorld MCP (.NET)

یک نمونه‌ی ساده و کامل از سرور **MCP (Model Context Protocol)** با C# و .NET 8، ساخته‌شده با
[SDK رسمی MCP برای C#](https://github.com/modelcontextprotocol/csharp-sdk) (`ModelContextProtocol`).

سرور از دو طریق با کلاینت‌های MCP ارتباط برقرار می‌کند:

- **Streamable HTTP** روی `http://127.0.0.1:5199/mcp` — برای اجرا و دیباگ مستقیم از VS Code
  (OpenCode به همین آدرس وصل است).
- **stdio** — کلاینت خودش پروسه‌ی سرور را اجرا می‌کند (برای Claude Desktop، VS Code Copilot و ...).

چهار ابزار در اختیار مدل قرار می‌دهد:

| ابزار | توضیح | ورودی | خروجی |
|-------|-------|-------|--------|
| `hello` | سلام کردن به یک نام | `name` (پیش‌فرض: `"World"`) | `Hello, {name}!` |
| `add` | جمع دو عدد | `a`, `b` | حاصل جمع |
| `get_time` | زمان و تاریخ محلی فعلی | — | رشته ISO 8601 |
| `find_poem` | جستجوی شعر فارسی بر اساس موضوع (با API سایت pq.adicon.ir) | `topic`، `limit` (۱ تا ۱۰، پیش‌فرض ۳) | شعر(های) یافت‌شده همراه شاعر و منبع |

## ساختار پروژه

```
HelloWorld/
├── HelloWorld.sln
├── .vscode/
│   ├── mcp.json                  # معرفی سرور stdio به VS Code (Copilot)
│   ├── launch.json               # اجرای HTTP برای دیباگ + دو کانفیگ Attach برای stdio
│   └── tasks.json                # تسک build (Ctrl+Shift+B)
├── HelloWorldMcp/
│   ├── HelloWorldMcp.csproj
│   ├── Program.cs                # انتخاب حالت HTTP/stdio، HttpClient و قلاب انتظار دیباگر (stdio)
│   └── Tools/
│       ├── HelloTools.cs         # ابزارهای hello، add، get_time
│       └── PoemTools.cs          # ابزار find_poem (اتصال به API شعر)
├── opencode.json                 # اتصال OpenCode به سرور HTTP (نوع remote)
├── nuget.config                  # استفاده فقط از nuget.org (جلوگیری از خطای فیدهای داخلی)
├── .gitignore
└── README.md
```

## پیش‌نیازها

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) یا بالاتر
- [VS Code](https://code.visualstudio.com/) با افزونه‌ی C# (`ms-dotnettools.csharp`)
- (اختیاری) [Node.js](https://nodejs.org/) برای اجرای MCP Inspector

## ساخت و اجرا

```powershell
# ساخت پروژه
dotnet build

# اجرای حالت HTTP (همان کاری که کانفیگ VS Code انجام می‌دهد)
$env:MCP_TRANSPORT = "http"
$env:ASPNETCORE_URLS = "http://127.0.0.1:5199"
dotnet run --project HelloWorldMcp

# حذف متغیرها برای برگشتن به حالت پیش‌فرض (stdio)
Remove-Item Env:MCP_TRANSPORT, Env:ASPNETCORE_URLS
```

- اگر `MCP_TRANSPORT=http` باشد، یک وب‌سرور ASP.NET Core با transport از نوع **Streamable HTTP**
  روی مسیر `/mcp` بالا می‌آید (در حالت Development لاگ‌ها روی stdout/کنسول چاپ می‌شوند).
- در غیر این صورت، سرور **stdio** است: روی stdin منتظر JSON-RPC می‌ماند و پاسخ‌ها را روی stdout
  برمی‌گرداند؛ به همین دلیل اگر مستقیم اجرایش کنید چیزی چاپ نمی‌شود و باید توسط یک کلاینت MCP
  اجرا شود. در این حالت همه‌ی لاگ‌ها به **stderr** می‌روند تا جریان JSON-RPC خراب نشود.

## تست با MCP Inspector

برای حالت **stdio**:

```bash
npx @modelcontextprotocol/inspector dotnet run --project HelloWorldMcp/HelloWorldMcp.csproj
```

برای حالت **HTTP**، ابتدا سرور را اجرا کنید (مثلاً با کانفیگ VS Code یا دستور بالا)، سپس:

```bash
npx @modelcontextprotocol/inspector
```

در صفحه‌ی Inspector، نوع اتصال را **Streamable HTTP** و آدرس را `http://127.0.0.1:5199/mcp`
بگذارید و **Connect** را بزنید. از تب **Tools** می‌توانید هر چهار ابزار را تست کنید.

## اتصال به کلاینت‌ها

### OpenCode (حالت HTTP — بدون Attach)

فایل `opencode.json` در ریشه‌ی پروژه از قبل سرور `helloworld` را به‌صورت remote معرفی می‌کند:

```json
{
  "$schema": "https://opencode.ai/config.json",
  "mcp": {
    "servers": {
      "helloworld": {
        "type": "remote",
        "url": "http://127.0.0.1:5199/mcp",
        "protocol": "legacy",
        "oauth": false
      }
    }
  }
}
```

- OpenCode دیگر پروسه‌ی سرور را خودش اجرا نمی‌کند؛ **اول سرور را با VS Code (کانفیگ
  `Launch HelloWorldMcp (HTTP)`) یا دستور CLI بالا بیاورید**، بعد از OpenCode استفاده کنید.
- اتصال به‌صورت خودکار برقرار می‌شود. اگر OpenCode قبل از بالا آمدن سرور باز بوده و خطای اتصال
  داده، ظرف حدود ۳۰ ثانیه دوباره تلاش می‌کند؛ برای اتصال فوری در OpenCode دستور `/mcps` را
  بزنید و `helloworld` را Reconnect کنید (یا `opencode.json` را دوباره ذخیره کنید).
- ابزارها در OpenCode به‌صورت `tools.helloworld.hello`، `tools.helloworld.add`،
  `tools.helloworld.get_time` و `tools.helloworld.find_poem` در دسترس‌اند.
- اگر OpenCode را از پوشه‌ی دیگری اجرا می‌کنید، این تنظیمات را در `opencode.json` همان پوشه هم
  قرار دهید.

### VS Code (GitHub Copilot – Agent Mode)

فایل `.vscode/mcp.json` از قبل سرور `helloworld-mcp` را به‌صورت **stdio** معرفی می‌کند. کافی است
پوشه را در VS Code باز کنید و سرور را در حالت Agent فعال کنید (این کلاینت مستقل از OpenCode است
و پروسه‌ی خودش را اجرا می‌کند).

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

## دیباگ در VS Code (حالت HTTP — بدون Attach)

در این حالت سرور را خود VS Code اجرا و مستقیماً دیباگ می‌کند و OpenCode فقط به‌عنوان کلاینت به
`http://127.0.0.1:5199/mcp` وصل می‌شود. **نه Attach لازم است، نه `MCP_WAIT_FOR_DEBUGGER`.**

### چه چیزهایی از قبل آماده است

- `.vscode/launch.json` → کانفیگ **`Launch HelloWorldMcp (HTTP)`**:
  - اول تسک `build` را اجرا می‌کند (`preLaunchTask`).
  - سپس `HelloWorldMcp.dll` را با `MCP_TRANSPORT=http` و
    `ASPNETCORE_URLS=http://127.0.0.1:5199` زیر دیباگر اجرا می‌کند.
- `.vscode/tasks.json` → تسک build پیش‌فرض (`Ctrl+Shift+B`).
- `opencode.json` → اتصال remote به `http://127.0.0.1:5199/mcp`.
- `Program.cs` → در حالت HTTP با `WebApplication`، `AddMcpServer().WithHttpTransport()` و
  `MapMcp("/mcp")` سرور را بالا می‌آورد؛ در غیر این صورت همان سرور stdio قبلی است.
- `HelloWorldMcp.csproj` → پکیج `ModelContextProtocol.AspNetCore` نسخه‌ی **2.4.1**.

### مراحل

1. پوشه‌ی `HelloWorld` را در VS Code باز کنید.
2. در `HelloWorldMcp/Tools/HelloTools.cs` (یا `PoemTools.cs` / `Program.cs`) روی خطوط دلخواه
   کلیک کنید تا Breakpoint بگذارید؛ مثلاً داخل `Add` روی `return a + b;`.
3. `Ctrl+Shift+D` را بزنید تا تب **Run and Debug** باز شود؛ از منوی کشویی
   **`Launch HelloWorldMcp (HTTP)`** را انتخاب و `F5` را بزنید.
4. VS Code اول پروژه را build می‌کند و بعد سرور را مستقیماً زیر دیباگر اجرا می‌کند. در ترمینال
   باید این‌ها را ببینید:
   ```
   Now listening on: http://127.0.0.1:5199
   Application started. Press Ctrl+C to shut down.
   ```
5. اتصال OpenCode: به‌صورت خودکار برقرار می‌شود (اگر OpenCode قبل از بالا آمدن سرور باز بوده،
   نهایتاً حدود ۳۰ ثانیه بعد از بالا آمدن سرور دوباره تلاش می‌کند). برای اتصال فوری در OpenCode
   دستور `/mcps` را بزنید و `helloworld` را Reconnect کنید یا `opencode.json` را ذخیره کنید.
   در لاگ OpenCode پیام `mcp connected server=helloworld tools=4` دیده می‌شود.
6. در OpenCode از مدل بخواهید ابزار را صدا بزند؛ مثلاً:
   «زمان فعلی را بگیر و ۲۰ و ۵ را جمع کن» یا «یک شعر درباره‌ی عشق بگو».
   به محض ورود درخواست به ابزار، VS Code روی Breakpoint متوقف می‌شود.
7. در VS Code با پنل **Variables** مقادیر را ببینید و با `F10` (Step Over)، `F11` (Step Into)،
   `Shift+F11` (Step Out) و `F5` (Continue) اجرا را جلو ببرید. در **Debug Console** هم می‌توانید
   عبارت‌ها را ارزیابی کنید.
8. برای توقف سرور `Shift+F5` را بزنید (یا ترمینال یکپارچه را با `Ctrl+C` ببندید).

### بعد از تغییر کد

- سرور را با `Shift+F5` متوقف کنید، تغییرات را بدهید و دوباره `F5` بزنید؛ `preLaunchTask` خودش
  build را انجام می‌دهد.
- OpenCode پس از بالا آمدن سرور جدید خودش دوباره وصل می‌شود (برای اتصال فوری: `/mcps` →
  Reconnect).
- اگر خطای `address already in use` گرفتید، یعنی پروسه‌ی دیگری (مثلاً یک `dotnet run` دستی یا
  نمونه‌ی قبلی که هنوز بسته نشده) روی پورت `5199` در حال اجراست؛ آن را ببندید.

## حالت جایگزین: دیباگ stdio با Attach

اگر کلاینتی سرور را به‌صورت stdio اجرا می‌کند (مثل Claude Desktop یا `.vscode/mcp.json`) و
می‌خواهید همان پروسه را دیباگ کنید:

- در `Program.cs` اگر `MCP_WAIT_FOR_DEBUGGER=1` باشد، سرور تا ۱۸۰ ثانیه قبل از شروع MCP منتظر
  وصل‌شدن دیباگر می‌ماند و PID خودش را روی stderr چاپ می‌کند.
- در `.vscode/launch.json` دو کانفیگ Attach آماده است:
  - `Attach to HelloWorldMcp (automatic)` — بر اساس نام پروسه
  - `Attach to HelloWorldMcp (pick process)` — انتخاب دستی پروسه از لیست
- برای دیباگ یک سرور stdio که OpenCode اجرا می‌کند، در `opencode.json` به‌جای کانفیگ remote از
  این کانفیگ local استفاده کنید:
  ```json
  {
    "type": "local",
    "command": [
      "dotnet", "run", "--project",
      "D:/My Software Projects/Develop/.Net/MCP/HelloWorld/HelloWorldMcp/HelloWorldMcp.csproj"
    ],
    "protocol": "legacy",
    "environment": { "MCP_WAIT_FOR_DEBUGGER": "1" }
  }
  ```
  سپس در VS Code کانفیگ Attach را اجرا کنید. برای حالت عادی `MCP_WAIT_FOR_DEBUGGER` را `"0"`
  کنید یا حذف کنید.

> نکته: در حالت stdio، چون سرور را OpenCode اجرا می‌کند، قبل از build مجدد باید پروسه‌ی قبلی
> بسته شود (مثلاً موقتاً `"disabled": true` در `opencode.json` یا disconnect از `/mcps`).

## ابزار جستجوی شعر (`find_poem`)

این ابزار از API جستجوی شعر سایت [pq.adicon.ir](https://pq.adicon.ir) استفاده می‌کند:

```
GET https://pq.adicon.ir/api/quotes/search?q={topic}&limit={limit}
```

- `HttpClient` با `BaseAddress = https://pq.adicon.ir/` در `Program.cs` در DI ثبت شده و SDK
  آن را به‌صورت خودکار به پارامتر `HttpClient` متد تزریق می‌کند؛ بنابراین در JSON Schema ابزار
  فقط `topic` و `limit` دیده می‌شود.
- `topic` موضوع شعر است (مثلاً `سلام`، `عشق`، `اصالت`) و `limit` بین ۱ تا ۱۰ (پیش‌فرض ۳) است.
- خروجی شامل متن شعر، نام شاعر و در صورت وجود عنوان/کتاب/دسته‌بندی است. اگر نتیجه‌ای نباشد پیام
  مناسب برگردانده می‌شود و در صورت خطای شبکه/API خطای قابل‌خواندن (`McpException`) به کلاینت
  برمی‌گردد.

نمونه خروجی برای موضوع `عشق`:

```
Poems about "عشق" (1 shown, 1385 total matches):

1. عاشقان مرده‌اند در عشق زنده / تا ابد در دل جانان پاینده
   Poet: مولانا جلال‌الدین رومی | Source: دیوان شمس | Category: عشق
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
- `ModelContextProtocol.AspNetCore` نسخه‌ی **2.4.1** — افزونه‌ی ASP.NET Core برای transport از نوع
  Streamable HTTP (`WithHttpTransport()` و `MapMcp()`). این پکیج خودش `FrameworkReference`
  مربوط به `Microsoft.AspNetCore.App` را اضافه می‌کند.
- `Microsoft.Extensions.Hosting` نسخه‌ی **10.0.14** — برای `Host.CreateApplicationBuilder` در حالت
  stdio (همان نسخه‌ای که SDK به‌صورت transitive استفاده می‌کند).

اگر روزی پروژه را به .NET 10+ ارتقا دادید، می‌توانید پکیج‌ها را به آخرین نسخه به‌روزرسانی کنید:

```bash
dotnet add HelloWorldMcp/HelloWorldMcp.csproj package ModelContextProtocol
dotnet add HelloWorldMcp/HelloWorldMcp.csproj package ModelContextProtocol.AspNetCore
```

> فایل `nuget.config` در ریشه‌ی پروژه فقط منبع `nuget.org` را فعال می‌کند تا اگر فید داخلی
> سازمان (مثل `tfs:8080`) در دسترس نبود، restore/build با خطای `NU1301` متوقف نشود. اگر به آن
> فید نیاز دارید، می‌توانید آن را به همین فایل یا `%APPDATA%\NuGet\NuGet.Config` برگردانید.

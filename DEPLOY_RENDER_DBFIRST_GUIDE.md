# Huong dan cai dat moi truong, Database First va deploy .NET API len Render

Tai lieu nay duoc viet theo dung flow cua du an hien tai: ASP.NET Core Web API, Entity Framework Core Database First, PostgreSQL va deploy len Render, khong can Docker.

## 1. Muc tieu

Sau khi lam xong, ban se biet cach:

- Cai moi truong de chay du an .NET Web API
- Tao project API moi
- Ket noi PostgreSQL theo Database First
- Sinh model va `DbContext` tu database co san
- Chay thu local
- Deploy len Render
- Tim domain public va mo Swagger

## 2. Cong nghe dung trong mau nay

- .NET 8 SDK
- ASP.NET Core Web API
- Entity Framework Core 8
- Npgsql cho PostgreSQL
- Render Web Service

## 3. Cai dat moi truong

### 3.1. Cai .NET SDK 8

Tai ve va cai .NET 8 SDK:

- Trang chu: `https://dotnet.microsoft.com/en-us/download/dotnet/8.0`

Kiem tra sau khi cai:

```powershell
dotnet --version
```

Neu hien phien ban `8.x.x` la dat.

### 3.2. Cai Visual Studio Code hoac Visual Studio

Neu dung VS Code, nen cai them:

- C# Dev Kit
- C#

### 3.3. Cai PostgreSQL

Co the dung:

- PostgreSQL cai tren may
- Neon
- Supabase
- Render PostgreSQL

Ban can co:

- `Host`
- `Port`
- `Database`
- `Username`
- `Password`

### 3.4. Tao tai khoan Render

Ban can co tai khoan Render va mot repo GitHub de Render lay source deploy.

### 3.5 Thiet lap chatbox

```powershell
dotnet add package Mscc.GenerativeAI
```

## 4. Tao project ASP.NET Core Web API moi

```powershell
dotnet new webapi -n MyApiService
cd MyApiService
```

## 5. Cai package cho Database First

Voi PostgreSQL:

```powershell
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.0
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 8.0.0
dotnet add package Swashbuckle.AspNetCore --version 6.6.2
dotnet add package Mscc.GenerativeAI
```

## 6. Cau hinh connection string

Them vao `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=YOUR_HOST;Port=5432;Database=YOUR_DB;Username=YOUR_USER;Password=YOUR_PASSWORD;SSL Mode=Require;Trust Server Certificate=true"
  },
  "Swagger": {
    "Enabled": true
  }
}
```

Luu y:

- Khong nen de password that trong source khi dua len production
- Tot nhat la dua sang bien moi truong sau khi deploy

## 7. Database First voi Entity Framework Core

Neu database da co san bang va du lieu, dung lenh scaffold:

```powershell
dotnet ef dbcontext scaffold "Host=YOUR_HOST;Port=5432;Database=YOUR_DB;Username=YOUR_USER;Password=YOUR_PASSWORD;SSL Mode=Require;Trust Server Certificate=true" Npgsql.EntityFrameworkCore.PostgreSQL -o Models -c AppDbContext --force
```

Y nghia:

- `-o Models`: sinh model vao thu muc `Models`
- `-c AppDbContext`: dat ten `DbContext`
- `--force`: ghi de file cu

Neu chi muon scaffold mot so bang:

```powershell
dotnet ef dbcontext scaffold "YOUR_CONNECTION_STRING" Npgsql.EntityFrameworkCore.PostgreSQL -o Models -c AppDbContext --table users --table roles --force
```

## 8. Dang ky DbContext trong Program.cs

Vi du:

```csharp
using Microsoft.EntityFrameworkCore;
using MyApiService.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

var enableSwagger = app.Environment.IsDevelopment() ||
    app.Configuration.GetValue<bool>("Swagger:Enabled");

if (enableSwagger)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
```

## 9. Tao controller de test

Vi du controller doc du lieu users:

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApiService.Models;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _context.Users.ToListAsync();
        return Ok(users);
    }
}
```

## 10. Chay local

```powershell
dotnet run
```

Neu project bat Swagger, mo:

```text
http://localhost:xxxx/swagger
```

Hoac neu co HTTPS:

```text
https://localhost:xxxx/swagger
```

## 11. Luu y khi dung Database First

- Moi khi bang trong database thay doi, can scaffold lai model
- Nen scaffold vao mot folder rieng nhu `Models`
- Neu da co code custom trong model, can backup truoc khi scaffold lai voi `--force`
- Thuong nen tach:
  - model scaffold tu DB
  - DTO de tra API
  - service/business logic

## 12. Chuan bi deploy len Render

### 12.1. Day source len GitHub

Render thuong deploy tu repo, vi vay ban nen push source len GitHub.

### 12.2. Cau hinh Build va Start command

Khi tao Web Service tren Render, dung:

```text
Build Command: dotnet restore MyApiService.csproj && dotnet publish MyApiService.csproj -c Release -o out
Start Command: dotnet out/MyApiService.dll
```

Ban can doi:

- `MyApiService.csproj`
- `MyApiService.dll`

theo ten project that cua ban.

### 12.3. File `.renderignore` neu can

Neu ban muon giam file khong can thiet trong context, co the tao:

```gitignore
bin
obj
publish
.vs
.vscode
```

Khong bat buoc nhu Railway, nhung van nen bo cac thu muc build local.

## 13. Deploy bang Render

### 13.1. Tao Web Service

1. Dang nhap Render 
2. Chon `New +`
3. Chon `Web Service`
4. Ket noi repo GitHub
5. Chon repo cua ban

### 13.2. Cau hinh service

Trong man hinh tao service:

- Environment: `.NET`
- Build Command: `dotnet restore MyApiService.csproj && dotnet publish MyApiService.csproj -c Release -o out`
- Start Command: `dotnet out/MyApiService.dll`

## 14. Bien moi truong va connection string tren Render

Tot hon cho production.

Vao Render:

- `Dashboard`
- `Service`
- `Environment`

Them bien:

```text
ConnectionStrings__DefaultConnection=Host=...;Port=5432;Database=...;Username=...;Password=...;SSL Mode=Require;Trust Server Certificate=true
```

Luu y:

- Trong .NET, dau `:` trong config duoc doi thanh `__`
- `ConnectionStrings__DefaultConnection` se override gia tri trong `appsettings.json`

Khuyen nghi:

- local de trong `appsettings.json`
- production dung `Environment Variables` cua Render

## 15. Tim link public cua API sau khi deploy

Sau khi deploy thanh cong:

1. Vao Render project
2. Chon service
3. Mo domain duoc Render cap

Ban se nhan duoc domain kieu:

```text
https://your-service-name.onrender.com
```

## 16. Mo Swagger tren Render

Neu da bat Swagger, mo:

```text
https://your-service-name.onrender.com/swagger
```

Neu can:

```text
https://your-service-name.onrender.com/swagger/index.html
```

## 17. Cau hinh Program.cs cho Render

Khi deploy sau reverse proxy nhu Render, nen them `ForwardedHeaders`:

```csharp
using Microsoft.AspNetCore.HttpOverrides;

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});
```

Neu dang deploy cloud, han che `UseHttpsRedirection()` trong production de tranh loop redirect:

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
```

## 18. Cac loi thuong gap va cach xu ly

### Loi 1. Build fail do `dotnet publish`

Nguyen nhan:

- builder publish khi chua restore package dung cach

Cach xu ly:

- dat dung `dotnet restore ... && dotnet publish ...`

### Loi 2. App chay nhung khong vao duoc database

Nguyen nhan:

- sai connection string
- database khong mo ket noi public
- SSL cua PostgreSQL chua dung

Cach xu ly:

- kiem tra lai `ConnectionStrings__DefaultConnection`
- kiem tra host, port, user, password
- thu them `SSL Mode=Require;Trust Server Certificate=true`

### Loi 3. Khong vao duoc Swagger

Kiem tra:

- da bat `Swagger:Enabled = true` chua
- route co phai `/swagger` khong
- app da deploy thanh cong chua

### Loi 4. App chay nhung frontend goi bi CORS

Kiem tra:

- domain frontend da duoc them vao `WithOrigins(...)` chua
- browser console bao loi CORS hay auth

## 19. Quy trinh mau de ap dung cho du an khac

Moi lan lam du an moi, ban co the di theo checklist sau:

1. Cai .NET SDK
2. Tao project Web API
3. Cai package EF Core + provider DB
4. Them connection string
5. Scaffold Database First
6. Dang ky `DbContext`
7. Tao controller test
8. Chay local va test Swagger
9. Push source len GitHub
10. Tao Web Service tren Render
11. Them environment variables
12. Deploy
13. Test `/swagger`
14. Chuyen connection string sang Render Environment Variables

## 20. Lenh mau tong hop

### Tao project

```powershell
dotnet new webapi -n MyApiService
cd MyApiService
```

### Cai package

```powershell
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.0
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 8.0.0
dotnet add package Swashbuckle.AspNetCore --version 6.6.2
```

### Scaffold DB First

```powershell
dotnet ef dbcontext scaffold "Host=YOUR_HOST;Port=5432;Database=YOUR_DB;Username=YOUR_USER;Password=YOUR_PASSWORD;SSL Mode=Require;Trust Server Certificate=true" Npgsql.EntityFrameworkCore.PostgreSQL -o Models -c AppDbContext --force
```
```powershell
dotnet ef dbcontext scaffold "Host=localhost;Port=5432;Database=checkinprodb;Username=postgres;Password=Quoc@123" Npgsql.EntityFrameworkCore.PostgreSQL -o Models
```
Scaffold again when add new column or table on databse first
```powershell
dotnet ef dbcontext scaffold "Host=localhost;Port=5432;Database=checkinprodb;Username=postgres;Password=Quoc@123" Npgsql.EntityFrameworkCore.PostgreSQL -o Models --force --no-onconfiguring
```

### Chay local

```powershell
dotnet run

dotnet run --launch-profile <ten-profile>
```

### Deploy Render

```text
Tao Web Service tren Render, ket noi GitHub repo, sau do nhap Build Command va Start Command.
```

## 21. Khuyen nghi thuc te

- Khong commit password that len source khi lam du an that
- Dung DTO thay vi tra truc tiep entity scaffold
- Tach business logic ra service
- Production nen dung Render Environment Variables cho connection string
- Nen bo `bin/obj` khoi source deploy
- Neu deploy cloud, can than voi `UseHttpsRedirection()`

## 22. Mau file nen co trong project

### `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=YOUR_HOST;Port=5432;Database=YOUR_DB;Username=YOUR_USER;Password=YOUR_PASSWORD;SSL Mode=Require;Trust Server Certificate=true"
  },
  "Swagger": {
    "Enabled": true
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "Gemini": {
    "ApiKey": "Key",
    "Model": "gemini-2.5-flash"
  },
  "AllowedHosts": "*"
}
```

### `.renderignore`

```gitignore
bin
obj
publish
.vs
.vscode
```

## 23. Ket luan

Neu ban nho 4 diem nay, ban se deploy nhanh hon rat nhieu:

1. Database First thi dung `dotnet ef dbcontext scaffold`
2. Chay local on roi moi deploy
3. Render can Build Command va Start Command ro rang
4. Nen dua secret sang Environment Variables thay vi de trong source

Ban co the dung tai lieu nay lam mau cho cac du an .NET API khac voi PostgreSQL trong tuong lai.

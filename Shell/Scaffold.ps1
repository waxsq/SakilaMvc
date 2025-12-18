# Scaffold.ps1
param(
    [string]$Server = "localhost",
    [int]$Port = 3306,
    [string]$Database = "sakila",
    [string]$UserId = "root",
    [string]$Password = "123456",
    [string]$OutputDir = "Models",
    [string]$ContextDir = "Data",
    [string]$ContextName = "ApplicationDbSet",
    [string[]]$Tables = @()
)

Write-Host "开始生成 EF Core 实体..." -ForegroundColor Cyan

# 构建连接字符串
$connectionString = "server=$Server;port=$Port;database=$Database;user=$UserId;password=$Password;CharSet=utf8mb4;AllowPublicKeyRetrieval=true;"

# 构建命令参数
$scaffoldArgs = @(
    "`"$connectionString`"",
    "Pomelo.EntityFrameworkCore.MySql",
    "-OutputDir", $OutputDir,
    "-ContextDir", $ContextDir,
    "-Context", $ContextName,
    "-DataAnnotations",
    "-UseDatabaseNames",
    "-Force"
)

# 添加表过滤
if ($Tables.Count -gt 0) {
    $tableList = $Tables -join ","
    $scaffoldArgs += "-Tables"
    $scaffoldArgs += "`"$tableList`""
}

Write-Host "执行命令: Scaffold-DbContext $($scaffoldArgs -join ' ')" -ForegroundColor Yellow

# 执行 Scaffold
try {
    Scaffold-DbContext @scaffoldArgs
    Write-Host "✅ 实体生成成功！" -ForegroundColor Green
} catch {
    Write-Host "❌ 实体生成失败: $_" -ForegroundColor Red
    exit 1
}
# 使用方法
# 2. 运行脚本
# .\Scaffold.ps1 -Database "sakila" -Password "123456"

# 3. 只生成指定表
# .\Scaffold.ps1 -Tables "users,orders,products"

# 4. 完全自定义
# .\Scaffold.ps1 -Server "192.168.1.100" -Port 3307 -Database "production_db" -UserId "admin" -Password "secure123" -OutputDir "Entities" -ContextName "AppDbContext"

# dotnet ef dbcontext scaffold "Server=localhost;Port=3306;Database=sakila;User=root;Password=yourpassword;" Pomelo.EntityFrameworkCore.MySql -o Models -c SakilaDbContext

$ErrorActionPreference = "Stop"
$compiler = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:WINDIR "Microsoft.NET\Framework\v4.0.30319\csc.exe"
}
if (-not (Test-Path -LiteralPath $compiler)) {
    throw "The .NET Framework C# compiler was not found. Windows 11 normally includes .NET Framework 4.8."
}
$output = Join-Path $PSScriptRoot "MareYTDownloader.exe"
$icon = Join-Path $PSScriptRoot "MareYTDownloader.ico"
if (-not (Test-Path -LiteralPath $icon)) {
    throw "The application icon is missing: $icon"
}
$sources = @(
    (Join-Path $PSScriptRoot "Core.cs"),
    (Join-Path $PSScriptRoot "Localizer.cs"),
    (Join-Path $PSScriptRoot "UpdateServices.cs"),
    (Join-Path $PSScriptRoot "MainForm.cs"),
    (Join-Path $PSScriptRoot "Program.cs")
)
$arguments = @(
    "/nologo", "/codepage:65001", "/target:winexe", "/platform:anycpu", "/optimize+",
    "/out:$output", "/win32icon:$icon", "/reference:System.Windows.Forms.dll", "/reference:System.Drawing.dll",
    "/reference:System.Web.Extensions.dll", "/reference:System.IO.Compression.dll"
) + $sources
& $compiler @arguments
if ($LASTEXITCODE -ne 0) {
    throw "Build failed with exit code $LASTEXITCODE."
}
Write-Host "Built $output"

$updater = Join-Path $PSScriptRoot "MareYTDownloader.Updater.exe"
$updaterSources = @(
    "/nologo", "/codepage:65001", "/target:winexe", "/platform:anycpu", "/optimize+",
    "/out:$updater", "/win32icon:$icon", "/reference:System.Windows.Forms.dll", "/reference:System.IO.Compression.dll",
    (Join-Path $PSScriptRoot "Localizer.cs"),
    (Join-Path $PSScriptRoot "Updater.cs")
)
& $compiler @updaterSources
if ($LASTEXITCODE -ne 0) {
    throw "Update helper build failed with exit code $LASTEXITCODE."
}
Write-Host "Built $updater"


$ErrorActionPreference = "Stop"
$root = $PSScriptRoot
$compiler = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:WINDIR "Microsoft.NET\Framework\v4.0.30319\csc.exe"
}
if (-not (Test-Path -LiteralPath $compiler)) {
    throw ".NET Framework C# compiler not found."
}
$testExe = Join-Path ([IO.Path]::GetTempPath()) "MareYTDownloader-CoreTests.exe"
$testSources = @("/nologo", "/codepage:65001", "/target:exe", "/out:$testExe", "/reference:System.Web.Extensions.dll", "/reference:System.IO.Compression.dll", (Join-Path $root "Core.cs"), (Join-Path $root "Localizer.cs"), (Join-Path $root "UpdateServices.cs"), (Join-Path $root "Test-Core.cs"))
& $compiler @testSources
if ($LASTEXITCODE -ne 0) { throw "Test build failed." }
& $testExe
if ($LASTEXITCODE -ne 0) { throw "Core tests failed." }
Remove-Item -LiteralPath $testExe -Force -ErrorAction SilentlyContinue

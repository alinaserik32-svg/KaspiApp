$ErrorActionPreference = "Stop"

$testProject = Join-Path $PSScriptRoot "KaspiApp.Tests\KaspiApp.Tests.csproj"

if (-not (Test-Path $testProject)) {
    Write-Host "ERROR: Test project not found!" -ForegroundColor Red
    Write-Host "Expected path: $testProject"
    exit 1
}

Write-Host "STEP 1: Restoring packages..." -ForegroundColor Cyan
dotnet restore $testProject
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "STEP 2: Building project..." -ForegroundColor Cyan
dotnet build $testProject --no-restore
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "STEP 3: Running tests..." -ForegroundColor Cyan
$resultsPath = Join-Path $PSScriptRoot "TestResults"
dotnet test $testProject --no-build --logger "trx;LogFileName=continuous-test-results.trx" --results-directory $resultsPath
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "SUCCESS: Continuous Testing completed!" -ForegroundColor Green

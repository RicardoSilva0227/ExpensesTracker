# Starts the API for a few seconds, saves its OpenAPI document to frontend/openapi.json, then stops it.
# Run from anywhere:  powershell -File frontend/scripts/export-openapi.ps1   then   npm run api:gen
$ErrorActionPreference = 'Stop'
$api = Resolve-Path "$PSScriptRoot/../../ExpenseTrackerAPI"
$out = Join-Path (Resolve-Path "$PSScriptRoot/..") 'openapi.json'
$url = 'http://localhost:5199'

dotnet build $api -v q | Out-Null
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:ASPNETCORE_URLS = $url
$proc = Start-Process dotnet -ArgumentList 'run', '--no-build', '--no-launch-profile', '--project', $api -PassThru -WindowStyle Hidden
try {
    $json = $null
    for ($i = 0; $i -lt 30 -and -not $json; $i++) {
        try { $json = (Invoke-WebRequest "$url/swagger/v1/swagger.json" -UseBasicParsing).Content } catch { Start-Sleep 1 }
    }
    if (-not $json) { throw 'The API did not answer on time.' }
    [IO.File]::WriteAllText($out, $json, (New-Object Text.UTF8Encoding $false))
    Write-Host "Saved $out"
}
finally {
    Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue
    Get-CimInstance Win32_Process -Filter "ParentProcessId = $($proc.Id)" -ErrorAction SilentlyContinue |
        ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
}

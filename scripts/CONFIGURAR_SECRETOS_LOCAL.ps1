$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$apiProject = Join-Path $root "Backend\API\API.csproj"

Write-Host "Configurando secretos locales para StellarMinds..." -ForegroundColor Cyan

$bytes = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
try {
    $rng.GetBytes($bytes)
}
finally {
    $rng.Dispose()
}
$jwtKey = [Convert]::ToBase64String($bytes)

dotnet user-secrets set "Jwt:Key" $jwtKey --project $apiProject | Out-Host

$geminiKey = Read-Host "API key de Gemini (Enter para omitir)"
if (-not [string]::IsNullOrWhiteSpace($geminiKey)) {
    dotnet user-secrets set "Gemini:ApiKey" $geminiKey --project $apiProject | Out-Host
}

Write-Host "" 
Write-Host "Secretos configurados correctamente." -ForegroundColor Green
Write-Host "La clave JWT se generó automáticamente y no se guardó en el repositorio."

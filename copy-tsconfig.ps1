# PowerShell script to copy root tsconfig.json into each web app directory before Docker build
$root = Split-Path -Parent $MyInvocation.MyCommand.Definition
$tsconfig = Join-Path $root 'tsconfig.json'
$apps = @('hospital-web', 'hr-web', 'patient-web')
foreach ($app in $apps) {
    $dest = Join-Path $root "apps\$app\tsconfig.json"
    Copy-Item $tsconfig $dest -Force
    Write-Host "Copied tsconfig.json to apps/$app"
}
Write-Host "All done. You can now run: docker-compose -f docker-compose.dev.yml up --build"

# PowerShell script to copy root pnpm-lock.yaml into each web app directory before Docker build
$root = Split-Path -Parent $MyInvocation.MyCommand.Definition
$lockfile = Join-Path $root 'pnpm-lock.yaml'
$apps = @('hospital-web', 'hr-web', 'patient-web')
foreach ($app in $apps) {
    $dest = Join-Path $root "apps\$app\pnpm-lock.yaml"
    Copy-Item $lockfile $dest -Force
    Write-Host "Copied pnpm-lock.yaml to apps/$app"
}
Write-Host "All done. You can now run: docker-compose -f docker-compose.dev.yml up --build"

# Bootstrap Script for Eye Hospital Monorepo
# Automates backend, frontend, env, and solution setup for all services and apps
# Usage: pwsh ./scripts/bootstrap-all.ps1

# 1. Scaffold .NET Worker in each service (if not present) and add Dockerfile
Get-ChildItem -Directory ../services | ForEach-Object {
    $servicePath = $_.FullName
    $workerName = (Split-Path $servicePath -Leaf) + ".Worker"
    $workerProj = Join-Path $servicePath "$workerName/$workerName.csproj"
    if (-not (Test-Path $workerProj)) {
        dotnet new worker --name $workerName -o (Join-Path $servicePath $workerName)
        Copy-Item ../templates/Dockerfile.worker (Join-Path $servicePath 'Dockerfile') -Force
    }
}

# 2. Scaffold Vite and Expo apps (non-interactive)
Get-ChildItem -Directory ../apps | ForEach-Object {
    $appName = $_.Name
    $appPath = $_.FullName
    if ($appName -like '*expo*') {
        if (-not (Test-Path (Join-Path $appPath 'app.json'))) {
            npx expo init $appPath --yes --template blank
        }
    } else {
        if (-not (Test-Path (Join-Path $appPath 'index.html'))) {
            pnpm create vite $appPath -- --template react-ts --yes
        }
    }
}

# 3. Copy .env.sample to each service/app as .env
$envSample = '../.env.sample'
foreach ($dir in (Get-ChildItem -Directory ../services), (Get-ChildItem -Directory ../apps)) {
    $target = Join-Path $dir.FullName '.env'
    if (Test-Path $envSample) { Copy-Item $envSample $target -Force }
}

# 4. Add all .NET projects to .slnx
$sln = '../eye-hospital-monorepo.slnx'
Get-ChildItem -Recurse -Filter *.csproj ../services | ForEach-Object {
    dotnet sln $sln add $_.FullName
}
Get-ChildItem -Recurse -Filter *.csproj ../libs | ForEach-Object {
    dotnet sln $sln add $_.FullName
}

Write-Host 'Scaffolding complete. Populate secrets via Key Vault in CI. Replace infra placeholders as needed.'

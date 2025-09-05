#!/bin/bash
# Bootstrap Script for Eye Hospital Monorepo (Bash version)
# Automates backend, frontend, env, and solution setup for all services and apps
# Usage: bash ./scripts/bootstrap-all.sh

# 1. Scaffold .NET Worker in each service (if not present) and add Dockerfile
for d in ../services/*; do
  if [ -d "$d" ]; then
    name=$(basename "$d")
    worker="$d/$name.Worker"
    if [ ! -f "$worker/$name.Worker.csproj" ]; then
      dotnet new worker --name "$name.Worker" -o "$worker"
      cp ../templates/Dockerfile.worker "$d/Dockerfile"
    fi
  fi
done

# 2. Scaffold Vite and Expo apps (non-interactive)
for d in ../apps/*; do
  if [ -d "$d" ]; then
    name=$(basename "$d")
    if [[ "$name" == *expo* ]]; then
      if [ ! -f "$d/app.json" ]; then
        npx expo init "$d" --yes --template blank
      fi
    else
      if [ ! -f "$d/index.html" ]; then
        pnpm create vite "$d" -- --template react-ts --yes
      fi
    fi
  fi
done

# 3. Copy .env.sample to each service/app as .env
for d in ../services/* ../apps/*; do
  if [ -d "$d" ] && [ -f ../.env.sample ]; then
    cp ../.env.sample "$d/.env"
  fi
done

# 4. Add all .NET projects to .slnx
sln=../eye-hospital-monorepo.slnx
find ../services ../libs -name '*.csproj' | while read proj; do
  dotnet sln "$sln" add "$proj"
done

echo 'Scaffolding complete. Populate secrets via Key Vault in CI. Replace infra placeholders as needed.'

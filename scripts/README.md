# Eye Hospital Monorepo Bootstrap Instructions

This repo provides automation scripts to scaffold all backend services, frontend apps, environment files, and .NET solution references.

## Usage

### PowerShell (Windows)
```powershell
pwsh ./scripts/bootstrap-all.ps1
```

### Bash (Linux/macOS/WSL)
```bash
bash ./scripts/bootstrap-all.sh
```

## What the scripts do
1. Scaffold a .NET Worker project in each `services/*` folder (if not present) and add a Dockerfile.
2. Scaffold a Vite app in each `apps/*` folder (except Expo, which uses Expo CLI).
3. Scaffold an Expo app in any `apps/*expo*` folder (non-interactive, blank template).
4. Copy `.env.sample` to each service/app as `.env`.
5. Add all .NET projects to the solution (`.slnx`).

## Notes
- Populate secrets via Key Vault in CI for prod/SIT/UAT; use GitHub Secrets/env vars for dev.
- Replace placeholder values (ACR login server, KeyVault name, region) in infra files before deployment.
- Ensure you have `dotnet`, `pnpm`, and `npx` installed.
- For custom Dockerfiles, place a template at `templates/Dockerfile.worker`.

---

For more, see `docs/security-operational-notes.md` and `infra/terraform/README.md`.

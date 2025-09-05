# Human-readable prompts / instructions for Copilot Agent (run these sequentially or feed to the agent interactively)

1. "Create an Nx-style monorepo folder layout (apps/, services/, libs/, infra/) and initialize pnpm workspace. Add a top-level package.json with workspace scripts and a lightweight EyeHospital.slnx marker."

2. "Generate a .NET 8 isolated worker Function project at services/appointments/Appointments.Function. Add Serilog, Azure KeyVault configuration packages. Create a multi-stage Dockerfile that builds using dotnet SDK and uses mcr.microsoft.com/azure-functions/dotnet-isolated:4-dotnet-isolated8.0 as the runtime image. Add host.json and local.settings.json placeholders."

3. "Generate React Vite apps for apps/hospital-web and apps/hr-web. Add Dockerfiles that build (node:18-alpine) and serve the built assets with nginx."

4. "Generate an Expo app at apps/patient-expo and a web React app at apps/patient-web that share common UI components under libs/ui. Ensure libs/ui is a workspace package with a minimal README and example component."

5. "Create Docker Compose dev file (docker-compose.dev.yml) including Postgres, Redis, and example service wiring for appointments service. Provide env examples (.env.example) for connection strings, KeyVault endpoints, and ACR/registry settings."

6. "Create .vscode tasks and launch configurations for:
    - launching docker-compose dev
    - attaching debugger to .NET functions
    - running the Expo dev server
   Include helpful comments for maintainers."

7. "Add GitHub Actions templates:
    - CI (build frontends, build dotnet services, run tests)
    - CD (build + push images to ACR or Docker Hub, deploy to AKS using helm charts or to Azure App Service for frontends)
   For CD, include secrets references (ACR credentials, AKS kubeconfig) and deployment job skeletons."

8. "Create infra skeletons:
    - Helm chart skeleton under infra/helm with templates for deployment, service, ingress.
    - Terraform skeleton under infra/terraform to provision resource group, ACR, AKS, Key Vault, Application Insights (placeholders and provider block only).
   Add README with next steps and required variables."

9. "Add Serilog config skeleton (libs/infra-utils) and configuration loader snippet for .NET that supports pulling instrumentation keys and secrets from Azure Key Vault (use Managed Identity configuration snippet)."

10. "Add sample Kubernetes manifests (Deployment + Service) for Appointments service and a Helm values.yaml example. Add a Helm chart README describing how to set image tags and environment variables."

11. "Create a scripts/ folder with helper scripts:
    - scripts/build-all.sh (build frontends and services)
    - scripts/dev-up.sh (bring up docker-compose.dev)
    - scripts/ci-local.sh (run the CI steps locally)"

12. "Create docs/CONTRIBUTING.md and docs/architecture.md with:
    - high-level architecture diagram (textual),
    - dev/run instructions,
    - branch strategy and environment mapping (dev, sit, uat, prod),
    - guidance for how to add a new microservice or frontend to the monorepo."

13. "Once files are created, run lint/build commands where possible to validate generated projects. Report errors and annotate any manual steps needed (SDK installs, Docker login, Azure CLI login)."

# Tips for the operator:
- Run the agent interactively and allow it to run dotnet/pnpm commands in a safe environment (WSL / dev container).
- After scaffolding, open the monorepo in VS Code and run `pnpm -w install`, then `pnpm -w dev` or use the provided docker-compose.dev.yml.
- Replace placeholders (connection strings, Key Vault names, ACR names) with your actual infra values before CI/CD runs.

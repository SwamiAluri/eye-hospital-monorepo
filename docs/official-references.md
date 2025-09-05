# Official References Used in Infra and App Design

## Azure Functions
- **Container & .NET Isolated Worker Base Images (Recommended Tags):**
  - https://learn.microsoft.com/en-us/azure/azure-functions/functions-create-function-linux-custom-image?tabs=in-process%2Cbash%2Cazure-cli&pivots=programming-language-csharp
  - https://learn.microsoft.com/en-us/azure/azure-functions/dotnet-isolated-process-guide

## Containerized Function Apps & Deploy Flows
- https://learn.microsoft.com/en-us/azure/azure-functions/functions-how-to-deploy-containers
- https://learn.microsoft.com/en-us/azure/container-apps/deploy-github-actions

## GitHub Actions + Azure Key Vault Best Practices
- **OIDC & get-keyvault-secrets pattern:**
  - https://learn.microsoft.com/en-us/azure/developer/github/connect-from-azure?tabs=azure-portal%2Clinux
  - https://learn.microsoft.com/en-us/azure/key-vault/secrets/quick-create-cli
  - https://learn.microsoft.com/en-us/azure/key-vault/general/tutorial-net-identity

---

These links were used to inform the Dockerfiles, deployment flows, and CI/CD patterns in this repo. For more, see `docs/security-operational-notes.md` and `infra/terraform/README.md`.

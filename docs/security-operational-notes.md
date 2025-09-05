# Security & Operational Notes for Eye Hospital System

## Managed Identity & Key Vault
- **AKS workloads** must use Azure Workload Identity (preferred) or Azure pod-identity to access Azure Key Vault. This ensures short-lived, managed credentials for pods.
- **Never store long-lived secrets in GitHub.**
- **Production & SIT/UAT:** Store all secrets in Azure Key Vault. Access via managed identity from AKS workloads.
- **Development:** Use GitHub Secrets or environment variables for local/dev. Do not use Key Vault for dev unless required.

## GitHub Actions & OIDC
- Integrate GitHub Actions with Azure using OIDC for short-lived authentication to Azure resources and Key Vault. This avoids storing credentials in GitHub.

## Function Containers
- Use official Azure Functions base images for all function containers.
- Deploy to AKS (with KEDA for event-driven scaling) as preferred. Optionally, use Azure Container Apps for simpler serverless scaling if requirements change.

## Tagging & Documentation
- Tag all resources with `env` and `region`.
- Document all resource access patterns and security controls.

## References
- [Microsoft Learn: Workload Identity](https://learn.microsoft.com/en-us/azure/aks/workload-identity-overview)
- [Microsoft Learn: Key Vault Integration](https://learn.microsoft.com/en-us/azure/key-vault/general/overview)
- [Microsoft Learn: OIDC with GitHub Actions](https://learn.microsoft.com/en-us/azure/developer/github/connect-from-azure?tabs=azure-portal%2Clinux)
- [Microsoft Learn: KEDA](https://learn.microsoft.com/en-us/azure/aks/keda-deploy-add-on)

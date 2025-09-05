# Eye Hospital Terraform Infrastructure

This directory contains the Terraform configuration for provisioning core Azure resources for the Eye Hospital system. It uses a reusable module for resource group, ACR, AKS, and Key Vault, with consistent naming and tagging per environment and region.

**Security Note:**
- AKS workloads must use managed identity (Workload Identity or pod-identity) to access Key Vault. Never store long-lived secrets in GitHub. See [../docs/security-operational-notes.md](../docs/security-operational-notes.md) for details.

## Structure
- `modules/core`: Reusable module for core Azure resources
- `main.tf`: Example root module usage

## Naming Conventions
- Resource Group: `rg-eh-{env}-{region}`
- ACR: `acrEhs{env}{region}`
- AKS: `aks-eh-{env}-{region}`
- Key Vault: `kv-eh-{env}`

## Tagging
All resources are tagged with `env` and `region`.

## Usage
1. Edit `main.tf` to set your desired `env` and `region`.
    - Example values:
       - ACR login server: `acrEhsdevcentralindia.azurecr.io`
       - KeyVault name: `kv-eh-dev`
       - Region: `centralindia`
2. Run:
   ```powershell
   cd infra/terraform
   terraform init
   terraform plan
   terraform apply
   ```

## Prerequisites
- Terraform >= 1.3.0
- Azure CLI authenticated

## Regions
- Prefer `centralindia` or `southindia` for deployments.

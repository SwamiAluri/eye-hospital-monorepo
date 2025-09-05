# Core Azure Infrastructure Module for Eye Hospital System

This module provisions the following resources per environment and region:
- Resource Group
- Azure Container Registry (ACR)
- Azure Kubernetes Service (AKS)
- Azure Key Vault

All resources are tagged with `env` and `region` and follow the naming convention:
- Resource Group: `rg-eh-{env}-{region}`
- ACR: `acrEhs{env}{region}`
- AKS: `aks-eh-{env}-{region}`
- Key Vault: `kv-eh-{env}`

## Usage Example

```hcl
module "core" {
  source  = "./modules/core"
  env     = "dev"
  region  = "centralindia"
}
```

## Inputs
- `env`: Environment name (e.g., dev, prod)
- `region`: Azure region (e.g., centralindia, southindia)

## Outputs
- Resource IDs and names for all provisioned resources.

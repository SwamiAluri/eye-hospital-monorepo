locals {
  name_rg   = "${var.prefix}-rg-${var.env}"
  name_acr  = "${var.prefix}acr${var.env}"
  name_aks  = "${var.prefix}-aks-${var.env}"
  name_kv   = "${var.prefix}-kv-${var.env}"
  name_ai   = "${var.prefix}-appi-${var.env}"
}

resource "azurerm_resource_group" "rg" {
  name     = local.name_rg
  location = var.location
  tags = {
    env    = var.env
    owner  = "eye-hospital-team"
    region = var.location
  }
}

resource "azurerm_container_registry" "acr" {
  name                = lower(replace(local.name_acr, "_", ""))
  resource_group_name = azurerm_resource_group.rg.name
  location            = azurerm_resource_group.rg.location
  sku                 = var.acr_sku
  admin_enabled       = false
  georeplications     = []
  tags = { env = var.env }
}

resource "azurerm_application_insights" "appinsights" {
  name                = local.name_ai
  location            = azurerm_resource_group.rg.location
  resource_group_name = azurerm_resource_group.rg.name
  application_type    = "web"
  tags = { env = var.env }
}

resource "azurerm_key_vault" "kv" {
  name                        = local.name_kv
  location                    = azurerm_resource_group.rg.location
  resource_group_name         = azurerm_resource_group.rg.name
  tenant_id                   = var.tenant_id
  sku_name                    = "standard"
  purge_protection_enabled    = false
  soft_delete_enabled         = true
  access_policy {
    tenant_id = var.tenant_id
    object_id = data.azurerm_client_config.current.object_id
    secret_permissions = [
      "get","list","set","delete"
    ]
  }
  tags = { env = var.env }
}

data "azurerm_client_config" "current" {}

resource "azurerm_kubernetes_cluster" "aks" {
  name                = local.name_aks
  location            = azurerm_resource_group.rg.location
  resource_group_name = azurerm_resource_group.rg.name
  dns_prefix          = "${var.prefix}-aks-${var.env}"

  default_node_pool {
    name       = "agentpool"
    node_count = var.aks_node_count
    vm_size    = var.aks_node_vm_size
  }

  identity {
    type = "SystemAssigned"
  }

  addon_profile {
    oms_agent {
      enabled = false
    }
  }

  role_based_access_control {
    enabled = true
  }

  network_profile {
    network_plugin    = "azure"
  }

  tags = { env = var.env }
}

resource "azurerm_role_assignment" "aks_kv_get" {
  scope                = azurerm_key_vault.kv.id
  role_definition_name = "Key Vault Secrets User"
  principal_id         = azurerm_kubernetes_cluster.aks.identity[0].principal_id
}

output "resource_group_name" {
  value = azurerm_resource_group.rg.name
}
output "acr_login_server" {
  value = azurerm_container_registry.acr.login_server
}
output "aks_name" {
  value = azurerm_kubernetes_cluster.aks.name
}
output "key_vault_name" {
  value = azurerm_key_vault.kv.name
}
output "app_insights_instrumentation_key" {
  value = azurerm_application_insights.appinsights.instrumentation_key
}

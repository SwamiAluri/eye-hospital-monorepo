resource "azurerm_resource_group" "core" {
  name     = "rg-eh-${var.env}-${var.region}"
  location = var.region
  tags = {
    env    = var.env
    region = var.region
  }
}

resource "azurerm_container_registry" "core" {
  name                = lower("acrEhs${var.env}${var.region}")
  resource_group_name = azurerm_resource_group.core.name
  location            = azurerm_resource_group.core.location
  sku                 = "Standard"
  admin_enabled       = false
  tags = {
    env    = var.env
    region = var.region
  }
}

resource "azurerm_kubernetes_cluster" "core" {
  name                = "aks-eh-${var.env}-${var.region}"
  location            = azurerm_resource_group.core.location
  resource_group_name = azurerm_resource_group.core.name
  dns_prefix          = "eh-${var.env}-${var.region}"

  default_node_pool {
    name       = "default"
    node_count = 1
    vm_size    = "Standard_DS2_v2"
  }

  identity {
    type = "SystemAssigned"
  }

  tags = {
    env    = var.env
    region = var.region
  }
}

resource "azurerm_key_vault" "core" {
  name                = "kv-eh-${var.env}"
  location            = azurerm_resource_group.core.location
  resource_group_name = azurerm_resource_group.core.name
  tenant_id           = data.azurerm_client_config.current.tenant_id
  sku_name            = "standard"
  tags = {
    env    = var.env
    region = var.region
  }
}

data "azurerm_client_config" "current" {}

output "resource_group_name" {
  value = azurerm_resource_group.core.name
}

output "acr_name" {
  value = azurerm_container_registry.core.name
}

output "aks_name" {
  value = azurerm_kubernetes_cluster.core.name
}

output "key_vault_name" {
  value = azurerm_key_vault.core.name
}

variable "subscription_id" {
  type = string
}

variable "tenant_id" {
  type = string
}

variable "prefix" {
  type    = string
  default = "eh"
}

variable "env" {
  type    = string
  default = "dev"
}

variable "location" {
  type    = string
  default = "Central India" # or "South India"
}

variable "acr_sku" {
  type    = string
  default = "Basic"
}

variable "aks_node_count" {
  type    = number
  default = 2
}

variable "aks_node_vm_size" {
  type    = string
  default = "Standard_DS2_v2"
}

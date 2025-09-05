terraform {
  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 3.0"
    }
  }
  required_version = ">= 1.3.0"
}

provider "azurerm" {
  features {}
}

module "core" {
  source = "./modules/core"
  env    = var.env
  region = var.region
}

variable "env" {
  description = "The environment name (e.g., dev, prod)"
  type        = string
  default     = "dev"
}

variable "region" {
  description = "The Azure region (e.g., centralindia, southindia)"
  type        = string
  default     = "centralindia"
}

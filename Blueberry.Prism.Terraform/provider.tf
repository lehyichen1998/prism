terraform {
  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = ">= 5.00"
    }

    cloudflare = {
      source  = "cloudflare/cloudflare"
      version = "4.48.0"
      # using specific version since 4.49.0 has some issues https://github.com/cloudflare/terraform-provider-cloudflare/issues/4818
    }

    auth0 = {
      source  = "auth0/auth0"
      version = "1.13.1"
    }
  }

  required_version = ">= 1.4.2"

  backend "s3" {
    key    = "blueberry-prism-api/blueberry-prism-api-terraform.tfstate"
    region = "ap-southeast-2"
  }
}

provider "aws" {
  region = "ap-southeast-2"
  default_tags {
    tags = {
      ManagedBy    = "Terraform"
      BusinessUnit = "Blueberry."
      Department   = "Operations"
      Project      = "Prism"
    }
  }
}

provider "cloudflare" {
  api_token = local.secrets["CloudflareApiToken"]
}

provider "auth0" {
  client_id     = var.auth0_client_id
  client_secret = local.secrets["Auth0ClientSecret"]
  domain        = "https://${var.auth0_domain}"
}

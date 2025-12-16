variable "datadog_environment" {
    description = "Environment Tag for Datadog"
    type        = string
}

variable "datadog_api_secret_name" {
    description = "Secret name for Datadog API Key"
    type        = string
}

variable "network_infrastructure_bucket_name" {
  description = "Bucket name containing the network infrastructure state"
  type        = string
}

variable "vpc_name" {
  description = "VPC name"
  type        = string
}
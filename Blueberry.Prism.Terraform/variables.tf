variable "network_infrastructure_bucket_name" {
  description = "Bucket name containing the network infrastructure state"
  type        = string
}

variable "api_project_name" {
  description = "Project name that will be used to label all of the objects that will be created"
  type        = string
}

variable "ui_project_name" {
  description = "Project name that will be used to label all of the objects that will be created"
  type        = string
}

variable "api_output_key" {
  description = "Key for retrieving network remote state values"
  type        = string
}

variable "ui_output_key" {
  description = "Key for retrieving network remote state values"
  type        = string
}

variable "api_ecs_memory" {
  description = "ECS Memory"
  type        = number
}

variable "api_ecs_cpu" {
  description = "ECS CPU"
  type        = number
}

variable "ui_ecs_memory" {
  description = "ECS Memory"
  type        = number
}

variable "ui_ecs_cpu" {
  description = "ECS CPU"
  type        = number
}

variable "ecs_minimum_instances" {
  description = "Minimum desired ecs instances"
  type        = number
}

variable "vpc_name" {
  description = "VPC name"
  type        = string
}

variable "domain" {
  description = "Domain"
  type        = string
}

variable "api_subdomain" {
  description = "API subdomain"
  type        = string
}

variable "ui_subdomain" {
  description = "UI subdomain"
  type        = string
}

variable "ui_health_check_path" {
  description = "UI health check path"
  type        = string
}

variable "auth0_client_name" {
  description = "Auth0 client name"
  type        = string
}

variable "auth0_server_name" {
  description = "Auth0 resource server name"
  type        = string
}

variable "auth0_client_description" {
  description = "Description of the auth0 client"
  type        = string
}

variable "auth0_secret_name" {
  description = "Name of the secret to store auth0 credentials"
  type        = string
}

variable "auth0_client_id" {
  description = "Auth0 client ID"
  type        = string
}

variable "auth0_domain" {
  description = "Auth0 domain"
  type        = string
}

variable "db_project_name" {
  description = "Project name for Prism DB"
  type        = string
}

variable "db_allocated_storage" {
  type        = number
  description = "Database Allocated Storage"
}

variable "db_identifier" {
  type        = string
  description = "Database Identifier"
}

variable "db_max_allocated_storage" {
  type        = number
  description = "Database Max Allocated Storage"
}

variable "db_size" {
  type        = string
  description = "Database Size"
}

variable "db_user" {
  type        = string
  description = "Database User"
}

variable "db_name" {
  type        = string
  description = "Database Name"
}

variable "db_multi_az" {
  type        = bool
  description = "Database Multi AZ"
}

variable "db_parameter_group_description" {
  type        = string
  description = "Database parameter group description"
}

variable "db_port" {
  description = "Port for Prism DB"
  type        = number
}

variable "db_cidr_blocks" {
  description = "CIDR blocks to whitelist for Prism DB"
  type        = list(string)
}

variable "db_secret_name" {
  type        = string
  description = "Name of the secret to store DB credentials"
}

variable "gh_runner_sg_id" {
  description = "Security group id for gh runner sg"
  type        = string
}

variable "aws_region" {
  description = "AWS region"
  type        = string
}

variable "datadog_api_secret_name" {
  description = "The secret name for Datadog API key"
  type        = string
}

variable "datadog_environment" {
  description = "Environment for Datadog"
  type        = string
}

variable "api_secret_name" {
  description = "Name of the secret to store Prism API credentials and secrets"
  type        = string
}

variable "finalto_url" {
  description = "Finalto url"
  type        = string
}

variable "finalto_username" {
  description = "Finalto username"
  type        = string
}

variable "isam_url" {
  description = "ISAM url"
  type        = string
}

variable "isam_username" {
  description = "ISAM username"
  type        = string
}

variable "onezero26d_url" {
  description = "26 Degrees url"
  type        = string
}

variable "onezero26d_username" {
  description = "26 Degrees username"
  type        = string
}

variable "onezero26d_version" {
  description = "26 Degrees API version"
  type        = string
}

variable "external_auth0_client_name" {
  description = "Name of the Auth0 client for external app"
  type        = string
}

variable "slack_notifications_enabled" {
  description = "Whether to enable Slack notifications"
  type        = bool
}

variable "external_auth0_secret_name" {
  description = "Name of the secret to store external auth0 credentials"
  type        = string
}

variable "trade_break_alert_api_endpoint" {
  description = "Endpoint for the trade break alert API"
  type        = string
}

variable "event_schedule_state" {
  description = "State of the event schedule"
  type        = string
  default     = "DISABLED"
}

variable "finalto_au_url" {
  description = "Finalto AU url"
  type        = string
}

variable "finalto_au_username" {
  description = "Finalto AU username"
  type        = string
}

variable "finalto_account_id" {
  description = "Finalto account ID"
  type        = number
}

variable "finalto_au_account_id" {
  description = "Finalto AU account ID"
  type        = number
}

variable "memory_alert_api_endpoint" {
  description = "Endpoint for the memory alert API"
  type        = string
}

variable "memory_alert_event_schedule_state" {
  description = "State of the memory alert event schedule"
  type        = string
  default     = "DISABLED"
}

variable "lmax_username" {
  description = "Lmax username"
  type        = string
}

variable "isam_web_username" {
  description = "ISAM web username"
  type        = string
}

variable "onezero26d_sftp_host" {
  description = "OneZero26D SFTP host"
  type        = string
}

variable "onezero26d_sftp_username" {
  description = "OneZero26D SFTP username"
  type        = string
}

variable "webscraper_url" {
  description = "Webscraper url"
  type        = string
}

variable "pricing_alerts_enabled" {
  description = "Enabling the pricing alert"
  type        = bool
}
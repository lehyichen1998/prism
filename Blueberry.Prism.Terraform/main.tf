module "api" {
  source                             = "github.com/Blueberry-Markets/Blueberry-Infra.git//Blueberry.Iac/templates/app"
  network_infrastructure_bucket_name = var.network_infrastructure_bucket_name
  vpc_name                           = var.vpc_name
  project_name                       = var.api_project_name
  ecs_memory                         = var.api_ecs_memory
  ecs_cpu                            = var.api_ecs_cpu
  ecs_minimum_instances              = var.ecs_minimum_instances
  domain                             = var.domain
  subdomain                          = var.api_subdomain
  output_key                         = var.api_output_key
  aws_region                         = var.aws_region
  datadog_api_secret_name            = var.datadog_api_secret_name
  datadog_environment                = var.datadog_environment
  is_windows                         = true
  environment = {
    DD_LOGS_INJECTION                      = "true"
    DD_ENV                                 = var.datadog_environment
    DD_LOGS_DIRECT_SUBMISSION_INTEGRATIONS = "Serilog"  
  }
  secrets = {
    DD_API_KEY                           = var.datadog_api_secret_name  
  }
}

module "ui" {
  source                             = "github.com/Blueberry-Markets/Blueberry-Infra.git//Blueberry.Iac/templates/app"
  network_infrastructure_bucket_name = var.network_infrastructure_bucket_name
  vpc_name                           = var.vpc_name
  project_name                       = var.ui_project_name
  ecs_memory                         = var.ui_ecs_memory
  ecs_cpu                            = var.ui_ecs_cpu
  ecs_minimum_instances              = var.ecs_minimum_instances
  domain                             = var.domain
  subdomain                          = var.ui_subdomain
  output_key                         = var.ui_output_key
  health_check_path                  = var.ui_health_check_path
  aws_region                         = var.aws_region
  datadog_api_secret_name            = var.datadog_api_secret_name
  datadog_environment                = var.datadog_environment
  secrets = {
    AUTH0_SECRET        = "${module.auth0.registry.arn}:Secret::"
    AUTH0_CLIENT_ID     = "${module.auth0.registry.arn}:ClientId::"
    AUTH0_CLIENT_SECRET = "${module.auth0.registry.arn}:ClientSecret::"
    AUTH0_AUDIENCE      = "${module.auth0.registry.arn}:Audience::"
  }

  environment = {
    AUTH0_BASE_URL        = "https://${var.ui_subdomain}.${var.domain}"
    AUTH0_ISSUER_BASE_URL = "https://${var.auth0_domain}"
    API_URL               = "https://${var.api_subdomain}.${var.domain}"
    DD_LOGS_INJECTION     = "true"
    DD_ENV                = var.datadog_environment
  }
}

module "auth0" {
  source             = "github.com/Blueberry-Markets/Blueberry-Infra.git//Blueberry.Iac/templates/auth0"
  client_name        = var.auth0_client_name
  server_name        = var.auth0_server_name
  client_description = var.auth0_client_description
  ui_domain          = "${var.ui_subdomain}.${var.domain}"
  api_domain         = "${var.api_subdomain}.${var.domain}"
  auth0_domain       = "https://${var.auth0_domain}"
  secret_name        = var.auth0_secret_name
  action_name        = "Add Email To Access Token"
  runtime            = "node22"
  code               = <<-EOT
    exports.onExecutePostLogin = async (event, api) => {
      if (event.authorization) {
        api.accessToken.setCustomClaim("email", event.user.email);
      }
    };
  EOT
  api_scopes = [
    "tradingSymbols:swaps:update",
    "tradingSymbols:holidaySetup:update",
    "tradingSymbols:sessions:update",
    "auditLogs:view",
    "tradingServers:update",
    "liquidities:dashboard:view",
    "liquidities:symbolMappings:view",
    "liquidities:symbolMappings:create",
    "liquidities:symbolMappings:update",
    "liquidities:symbolMultipliers:view",
    "liquidities:symbolMultipliers:create",
    "liquidities:symbolMultipliers:update",
    "liquidities:alerts:create",
    "reports:eod:view",
    "interest:view",
    "interest:add",
    "interest:delete"
  ]
}

module "db" {
  source                             = "github.com/Blueberry-Markets/Blueberry-Infra.git//Blueberry.Iac/templates/db"
  vpc_name                           = var.vpc_name
  project_name                       = var.db_project_name
  allocated_storage                  = var.db_allocated_storage
  identifier                         = var.db_identifier
  max_allocated_storage              = var.db_max_allocated_storage
  size                               = var.db_size
  user                               = var.db_user
  name                               = var.db_name
  multi_az                           = var.db_multi_az
  parameter_group_description        = var.db_parameter_group_description
  port                               = var.db_port
  cidr_blocks                        = var.db_cidr_blocks
  security_groups                    = [module.api.registry.security_group_id, var.gh_runner_sg_id]
  network_infrastructure_bucket_name = var.network_infrastructure_bucket_name
  output_key                         = var.api_output_key
  secret_name                        = var.db_secret_name
}

module "api_secrets" {
  source      = "github.com/Blueberry-Markets/Blueberry-Infra.git//Blueberry.Iac/components/security/secret"
  secret_name = var.api_secret_name
  secret_string = jsonencode({
    FinaltoUrl                = var.finalto_url
    FinaltoUsername           = var.finalto_username
    FinaltoAccountId          = var.finalto_account_id
    FinaltoPassword           = local.secrets["FinaltoApiPassword"]
    FinaltoAuUrl              = var.finalto_au_url
    FinaltoAuUsername         = var.finalto_au_username
    FinaltoAuAccountId        = var.finalto_au_account_id
    FinaltoAuPassword         = local.secrets["FinaltoAuApiPassword"]
    IsamUrl                   = var.isam_url
    IsamUsername              = var.isam_username
    IsamPassword              = local.secrets["IsamApiPassword"]
    OneZero26DUrl             = var.onezero26d_url
    OneZero26DUsername        = var.onezero26d_username
    OneZero26DPassword        = local.secrets["OneZero26DApiPassword"]
    OneZero26DVersion         = var.onezero26d_version
    MtReportingHost           = local.secrets["MtReportingHost"]
    MtReportingUser           = local.secrets["MtReportingUser"]
    MtReportingPassword       = local.secrets["MtReportingPassword"]
    SlackAccessToken          = local.secrets["SlackAccessToken"]
    SlackNotificationsEnabled = var.slack_notifications_enabled
    LmaxUsername              = var.lmax_username
    LmaxPassword              = local.secrets["LmaxPassword"]
    IsamWebUsername           = var.isam_web_username
    IsamWebPassword           = local.secrets["IsamWebPassword"]
    OneZero26DSftpHost        = var.onezero26d_sftp_host
    OneZero26DSftpUsername    = var.onezero26d_sftp_username
    OneZero26DSftpPassword    = local.secrets["OneZero26DSftpPassword"]
    WebscraperUrl             = var.webscraper_url
    ScopeMarketsWebhookApiKey = local.secrets["ScopeMarketsWebhookApiKey"]
  })
}

module "external_auth0_m2m_client" {
  depends_on         = [module.auth0]
  source             = "github.com/Blueberry-Markets/Blueberry-Infra.git//Blueberry.Iac/templates/auth0-m2m"
  client_name        = var.external_auth0_client_name
  client_description = "External M2M app to access Blueberry Prism"
  api_identifier     = module.auth0.registry.api_identifier
  secret_name        = var.external_auth0_secret_name
  auth0_domain       = var.auth0_domain
  client_endpoint    = module.auth0.registry.api_identifier
  scopes = [
    "liquidities:alerts:create",
    "interest:view"
  ]
}

module "trade_break_alert_event" {
  source                              = "github.com/Blueberry-Markets/Blueberry-Infra.git//Blueberry.Iac/templates/event-api-destination"
  event_bus_name                      = "prism-alerts"
  connection_name                     = "check-trades-breaks"
  connection_api_key_name             = "X-Api-Key"
  connection_api_key_value            = local.secrets["PrismAlertApiKey"]
  api_destination_name                = "check-trades-breaks"
  api_destination_invocation_endpoint = var.trade_break_alert_api_endpoint
  api_destination_http_method         = "GET"
  event_rule_name                     = "check-trades-breaks"
  event_pattern_source                = "trade-break-alert"
  event_pattern_detail_type           = "check-trades-breaks"
  event_schedule_name                 = "trade-break-alert-schedule"
  event_schedule_state                = var.event_schedule_state
}

module "memory_alert_event" {
  depends_on                          = [module.trade_break_alert_event]
  source                              = "github.com/Blueberry-Markets/Blueberry-Infra.git//Blueberry.Iac/templates/event-api-destination"
  event_bus_name                      = "prism-alerts"
  connection_name                     = "check-memory-usage"
  connection_api_key_name             = "X-Api-Key"
  connection_api_key_value            = local.secrets["PrismAlertApiKey"]
  api_destination_name                = "check-memory-usage"
  api_destination_invocation_endpoint = var.memory_alert_api_endpoint
  api_destination_http_method         = "GET"
  event_rule_name                     = "check-memory-usage"
  event_pattern_source                = "memory-alert"
  event_pattern_detail_type           = "check-memory-usage"
  event_schedule_name                 = "memory-alert-schedule"
  event_schedule_state                = var.memory_alert_event_schedule_state
  schedule_expression                 = "rate(5 minutes)"
  use_existing_event_bus              = true
  event_role_arn                      = module.trade_break_alert_event.registry.role_arn
}

module "price_alert_worker_secret" {
    source = "github.com/Blueberry-Markets/Blueberry-Infra.git//Blueberry.Iac/components/security/secret"
    secret_name = "Blueberry.Prism__PriceAlertWorkerSettings"
    secret_string =  jsonencode({
        Enabled                 = var.pricing_alerts_enabled
        SlackTeamChannel        = "ops-alerts"
        TimeIntervalInSeconds   = 10
    })
}
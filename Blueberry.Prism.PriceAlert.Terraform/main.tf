module "prism-price-alert-background-services" {
  source = "github.com/Blueberry-Markets/Blueberry-Infra.git//Blueberry.Iac/templates/worker-app"
  datadog_environment = var.datadog_environment
  datadog_api_secret_name = var.datadog_api_secret_name
  is_windows = false
  disable_datadog = false
  project_name = "prism-price-background-service"
  output_key = "prism_api"
  network_infrastructure_bucket_name = var.network_infrastructure_bucket_name
}

data "aws_vpc" "target_vpc" {
  tags = {
    Name = var.vpc_name
  }
}

data "aws_route_table" "main" {
  vpc_id = data.aws_vpc.target_vpc.id
}
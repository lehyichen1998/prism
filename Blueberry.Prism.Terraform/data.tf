locals {
  secrets = jsondecode(data.aws_secretsmanager_secret_version.tf_secrets.secret_string)
}

data "aws_secretsmanager_secret_version" "tf_secrets" {
  secret_id = "prism-api-tf-secrets"
}

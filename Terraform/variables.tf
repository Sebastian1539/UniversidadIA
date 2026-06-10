# Terraform/variables.tf
# Variables reutilizables para la infraestructura

variable "prometheus_port" {
  description = "Puerto externo de Prometheus"
  default     = 9091
}

variable "grafana_port" {
  description = "Puerto externo de Grafana"
  default     = 3001
}

variable "prometheus_container_name" {
  description = "Nombre del contenedor Prometheus"
  default     = "andina_prometheus"
}

variable "grafana_container_name" {
  description = "Nombre del contenedor Grafana"
  default     = "andina_grafana"
}

variable "prometheus_version" {
  description = "Imagen Docker de Prometheus"
  default     = "prom/prometheus:v2.52.0"
}

variable "grafana_version" {
  description = "Imagen Docker de Grafana"
  default     = "grafana/grafana:11.0.0"
}

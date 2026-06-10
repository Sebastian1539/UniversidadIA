# Terraform/main.tf
# Infraestructura como Código - Universidad Andina del Cusco

terraform {
  required_providers {
    docker = {
      source  = "kreuzwerker/docker"
      version = "~> 3.0.2"
    }
  }
}

# Provider Docker local
provider "docker" {}

# ─── Imagen Prometheus ────────────────────────────────────────────────────
resource "docker_image" "prometheus_image" {
  name = var.prometheus_version
}

# ─── Contenedor Prometheus ───────────────────────────────────────────────
resource "docker_container" "andina_prometheus" {
  name    = var.prometheus_container_name
  image   = docker_image.prometheus_image.image_id
  restart = "always"

  ports {
    internal = 9090
    external = var.prometheus_port
  }

  volumes {
    host_path      = "${path.cwd}/prometheus.yml"
    container_path = "/etc/prometheus/prometheus.yml"
    read_only      = true
  }
}

# ─── Imagen Grafana ───────────────────────────────────────────────────────
resource "docker_image" "grafana_image" {
  name = var.grafana_version
}

# ─── Contenedor Grafana ───────────────────────────────────────────────────
resource "docker_container" "andina_grafana" {
  name    = var.grafana_container_name
  image   = docker_image.grafana_image.image_id
  restart = "always"

  ports {
    internal = 3000
    external = var.grafana_port
  }
}

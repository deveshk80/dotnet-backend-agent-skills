Our Kubernetes deployment (`deploy/k8s/deployment.yaml`) expects liveness and readiness endpoints, but the Orders API doesn't have them yet. Add them using ASP.NET Core health checks.

#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts
# Functie: load balancer aanmaken
# ===========================================

set -euo pipefail

gcloud compute backend-services create rider-backend \
  --protocol=HTTP \
  --port-name=http \
  --health-checks=rider-health-check \
  --global \
2>/dev/null || echo "Backend service bestaat al, verder gaan..."

gcloud compute backend-services add-backend rider-backend \
  --instance-group=rider-mig \
  --instance-group-region=europe-west1 \
  --global \
2>/dev/null || echo "Backend bestaat al, verder gaan..."

gcloud compute url-maps create rider-url-map \
  --default-service=rider-backend \
2>/dev/null || echo "URL map bestaat al, verder gaan..."

gcloud compute target-http-proxies create rider-http-proxy \
  --url-map=rider-url-map \
2>/dev/null || echo "HTTP proxy bestaat al, verder gaan..."

gcloud compute forwarding-rules create rider-forwarding-rule \
  --global \
  --target-http-proxy=rider-http-proxy \
  --ports=80 \
2>/dev/null || echo "Forwarding rule bestaat al, verder gaan..."

gcloud compute firewall-rules create allow-http \
  --allow=tcp:80 \
  --target-tags=http-server \
  --description="Allow HTTP traffic" \
2>/dev/null || echo "Firewall regel bestaat al, verder gaan..."

echo "Publiek IP:"
gcloud compute forwarding-rules describe rider-forwarding-rule \
  --global \
  --format="get(IPAddress)"
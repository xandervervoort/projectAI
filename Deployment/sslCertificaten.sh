#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts
# Functie: SSL certificaten + HTTPS instellen
# laatst aangepast door: Lauren Cools
# ===========================================

set -euo pipefail

gcloud compute addresses create rider-ip \
  --global \
2>/dev/null || echo "IP bestaat al, verder gaan..."

echo "Gereserveerd IP:"
gcloud compute addresses describe rider-ip \
  --global \
  --format="get(address)"

gcloud compute forwarding-rules delete rider-forwarding-rule --global --quiet || true
gcloud compute forwarding-rules create rider-forwarding-rule \
  --global \
  --target-http-proxy=rider-http-proxy \
  --ports=80 \
  --address=rider-ip

gcloud compute ssl-certificates create rider-ssl-cert \
  --domains=theclub.ddns.net \
  --global \
2>/dev/null || echo "Certificaat bestaat al, verder gaan..."

gcloud compute target-https-proxies create rider-https-proxy \
  --url-map=rider-url-map \
  --ssl-certificates=rider-ssl-cert \
  --global \
2>/dev/null || echo "HTTPS proxy bestaat al, verder gaan..."

gcloud compute forwarding-rules create rider-https-forwarding-rule \
  --global \
  --target-https-proxy=rider-https-proxy \
  --ports=443 \
  --address=rider-ip \
2>/dev/null || echo "HTTPS forwarding rule bestaat al, verder gaan..."

gcloud compute url-maps import rider-http-redirect \
  --global \
  --quiet \
  --source /dev/stdin << 'YAML'
name: rider-http-redirect
defaultUrlRedirect:
  redirectResponseCode: MOVED_PERMANENTLY_DEFAULT
  httpsRedirect: true
YAML

gcloud compute target-http-proxies update rider-http-proxy \
  --url-map=rider-http-redirect \
  --global

echo "Certificaat status:"
gcloud compute ssl-certificates describe rider-ssl-cert \
  --global \
  --format="get(managed.status)"
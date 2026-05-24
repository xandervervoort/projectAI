#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts
# Functie: instance group aanmaken
# laatst aangepast door: Lauren Cools
# ===========================================

set -euo pipefail

gcloud compute instance-groups managed create rider-mig \
  --template=rider-template-v4 \
  --size=2 \
  --region=europe-west1 \
2>/dev/null || echo "Instance group bestaat al, verder gaan..."

gcloud compute instance-groups managed set-autoscaling rider-mig \
  --region=europe-west1 \
  --min-num-replicas=2 \
  --max-num-replicas=5 \
  --target-cpu-utilization=0.6 \
  --cool-down-period=90 \
2>/dev/null || echo "Autoscaling bestaat al, verder gaan..."

gcloud compute health-checks create http rider-health-check \
  --port=5000 \
  --request-path=/health \
  --check-interval=30s \
  --unhealthy-threshold=3 \
2>/dev/null || echo "Health check bestaat al, verder gaan..."

gcloud compute instance-groups managed set-named-ports rider-mig \
  --named-ports=http:5000 \
  --region=europe-west1

echo "Instance group klaar."
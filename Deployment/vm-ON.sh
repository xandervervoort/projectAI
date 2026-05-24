#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts
# Functie: VM aanzetten
# laatst aangepast:door Lauren Cools
# ===========================================

set -euo pipefail

gcloud compute instance-groups managed set-autoscaling rider-mig \
  --region=europe-west1 \
  --min-num-replicas=2 \
  --max-num-replicas=5 \
  --target-cpu-utilization=0.6 \
  --cool-down-period=90

echo "VMs aan."
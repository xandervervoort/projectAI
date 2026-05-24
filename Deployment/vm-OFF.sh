#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts
# Functie: VM uitzetten
# laatst aangepast:door Lauren Cools
# ===========================================

set -euo pipefail

gcloud compute instance-groups managed stop-autoscaling rider-mig \
  --region=europe-west1

gcloud compute instance-groups managed resize rider-mig \
  --size=0 \
  --region=europe-west1

echo "VMs uit."

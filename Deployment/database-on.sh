#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts 
# Functie: databank opzetten       
# laatst aangepast:door Lauren Cools 
# ===========================================
set -euo pipefail

IPS=$(gcloud compute instances list \
  --filter="name~'^rider-'" \
  --format='value(networkInterfaces[0].accessConfigs[0].natIP)' \
  | paste -sd ',')

if [ -z "$IPS" ]; then
  echo "FOUT: geen rider- VMs gevonden"
  exit 1
fi

echo "IPs: $IPS"

gcloud sql instances patch rider-postgres16 \
  --activation-policy=ALWAYS \
  --authorized-networks="$IPS" \
  --quiet

echo "Databank klaar."
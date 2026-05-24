#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts 
# Functie: zero-downtime      
# laatst aangepast:door Lauren Cools 
# ===========================================
set -euo pipefail
MIG_NAME="rider-mig"
REGION="europe-west1"
IMAGE="eu.gcr.io/our-truth-489011-h1/ip-project:latest"
TEMPLATE="rider-template-base"

log() {
  echo -e "$1 "
}

fail() {
  echo "FOUT: $1"
  exit 1
}

log "1/3 Rolling update met bestaande template"

gcloud compute instance-groups managed rolling-action start-update "$MIG_NAME" \
  --region="$REGION" \
  --version=template="$TEMPLATE" \
  --max-surge=3 \
  --max-unavailable=0 \
  --quiet || fail "rolling update mislukt"

log "2/3 Wachten op stabiliteit"

gcloud compute instance-groups managed wait-until "$MIG_NAME" \
  --region="$REGION" \
  --stable \
  --quiet || fail "instances niet stabiel"



log "3/3 Health check"

UNHEALTHY=$(gcloud compute instance-groups managed list-instances "$MIG_NAME" \
  --region="$REGION" \
  --format="value(instanceStatus,currentAction)" \
  | grep -v "RUNNING NONE" | wc -l)

if [ "$UNHEALTHY" -gt 0 ]; then
  echo "Niet-gezonde instances:"
  gcloud compute instance-groups managed list-instances "$MIG_NAME" \
    --region="$REGION" \
    --format="table(name,instanceStatus,currentAction)"
  fail "health check gefaald"
fi

echo "Alle instances gezond"

echo " Deploy succesvol (zero downtime)"
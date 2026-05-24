#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts
# Functie: databank afzetten
# Laatst aangepast door : Lauren Cools
# ===========================================

set -euo pipefail

gcloud sql instances patch rider-postgres16 \
  --activation-policy=NEVER

echo "Databank uit."
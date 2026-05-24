#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts
# Functie: automatische backups instellen
# Laatst aangepast door : Lauren Cools
# ===========================================

set -euo pipefail

gcloud sql instances patch rider-postgres16 \
  --backup-start-time=02:00 \
  --retained-backups-count=7

gcloud sql instances patch rider-postgres16 --enable-point-in-time-recovery

echo "Backups ingesteld."
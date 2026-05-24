#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts
# Functie: monitoring opzetten
# laatst aangepast door: Lauren Cools
# ===========================================

set -euo pipefail

ENV=${1:-prod}
EMAIL=${2:-theclub.admin26@gmail.com}
HOSTNAME=${3:-example.com}

PROJECT_ID=$(gcloud config get-value project)

echo ""
echo "monitoring instellen voor: $ENV"
echo "project: $PROJECT_ID"
echo ""

# monitoring api
echo "stap 1: monitoring api activeren"
gcloud services enable monitoring.googleapis.com \
  logging.googleapis.com \
  2>/dev/null || echo "APIs waren al actief"

# email notificatie
echo ""
echo "stap 2: email notificatie instellen"

gcloud alpha monitoring channels create \
  --display-name="$ENV alerts" \
  --type=email \
  --channel-labels=email_address="$EMAIL" \
  2>/dev/null || echo "Email channel bestaat al"

# uptime check
echo ""
echo "stap 3: uptime check instellen"

gcloud monitoring uptime create \
  --display-name="$ENV uptime check" \
  --resource-type=uptime-url \
  --hostname="$HOSTNAME" \
  --path="/" \
  2>/dev/null || echo "Uptime check bestaat al"

echo ""
echo "monitoring klaar"
#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts
# Functie: enkel toegang voor Europese landen
# laatst aangepast: door Lauren Cools
# ===========================================

set -euo pipefail

gcloud compute security-policies create eu-only-policy \
  --description "Alleen EU toegang" \
  --type CLOUD_ARMOR \
  2>/dev/null || echo "Policy bestaat al, verder gaan..."

if gcloud compute security-policies rules describe 1000 \
  --security-policy eu-only-policy &>/dev/null; then
  echo "Regel 1000 bestaat al, updating..."
  gcloud compute security-policies rules update 1000 \
    --security-policy eu-only-policy \
    --expression "origin.region_code.matches('BE|NL|DE|FR|IT|ES|PT|AT|PL|SE|DK|FI|NO|IE|LU|CZ|SK|HU|RO|BG|HR|SI|EE|LV|LT|CY|MT|GR')" \
    --action allow
else
  echo "Regel 1000 aanmaken..."
  gcloud compute security-policies rules create 1000 \
    --security-policy eu-only-policy \
    --expression "origin.region_code.matches('BE|NL|DE|FR|IT|ES|PT|AT|PL|SE|DK|FI|NO|IE|LU|CZ|SK|HU|RO|BG|HR|SI|EE|LV|LT|CY|MT|GR')" \
    --action allow
fi

gcloud compute security-policies rules update 2147483647 \
  --security-policy eu-only-policy \
  --action deny-403 \
  2>/dev/null || echo "Default deny regel bestaat al"

gcloud compute backend-services update rider-backend \
  --security-policy eu-only-policy \
  --global \
  2>/dev/null || echo "Security policy was al gekoppeld"

echo "Cloud Armor klaar."
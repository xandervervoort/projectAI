#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts
# Functie: Cloud SQL backup restore
# laatst aangepast door : Lauren Cools
# ==========================================

set -euo pipefail

INSTANCE_NAME="rider-postgres16"

# zoek laatste succesvolle backup
echo "Zoeken naar laatste succesvolle backup..."
echo ""

BACKUP_ID=$(gcloud sql backups list \
  --instance="${INSTANCE_NAME}" \
  --filter="status=SUCCESSFUL" \
  --sort-by="~windowStartTime" \
  --limit=1 \
  --format="value(id)")

# controle of backup bestaat
if [ -z "${BACKUP_ID}" ]; then
    echo "Geen succesvolle backup gevonden."
    exit 1
fi

echo "Laatste succesvolle backup gevonden: ${BACKUP_ID}"
echo ""

# bevestigen
echo "Waarschuwing: dit overschrijft de huidige database!"
echo "Instantie: ${INSTANCE_NAME}"
echo "Backup ID: ${BACKUP_ID}"
echo ""

read -p "Ben je zeker? (type 'y' om te bevestigen): " BEVESTIGING

if [[ "${BEVESTIGING,,}" != "y" ]]; then
    echo "Restore geannuleerd"
    exit 0
fi

# uitvoeren
echo ""
echo "Restore uitvoeren..."

gcloud sql backups restore "${BACKUP_ID}" \
  --restore-instance="${INSTANCE_NAME}" \
  --quiet

echo "Restore gedaan"
#!/bin/bash
# =============================================================================
# # Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts
# Functie: monitoring afzetten
# laatst aangepast door: Lauren Cools
# =============================================================================

set -euo pipefail

ENVIRONMENT="${1:-dev}"
PROJECT_ID="$(gcloud config get-value project)"

echo "  Monitoring teardown"
echo "  Omgeving : ${ENVIRONMENT}"
echo "  Project  : ${PROJECT_ID}"



# Helper functie: veilige delete loop

delete_resources () {
  local description="$1"
  local list_cmd="$2"
  local delete_cmd="$3"

  echo ""
  echo ">> ${description}..."

  local items
  items=$(eval "$list_cmd" || true)

  if [[ -z "$items" ]]; then
    echo "   Geen items gevonden"
    return
  fi

  while IFS= read -r item; do
    [[ -z "$item" ]] && continue
    eval "$delete_cmd \"$item\""
    echo "   Verwijderd: $item"
  done <<< "$items"
}


# Alert policies
delete_resources \
  "Alert policies verwijderen" \
  "gcloud alpha monitoring policies list --filter=\"displayName:${ENVIRONMENT}\" --format=\"value(name)\" --project=${PROJECT_ID}" \
  "gcloud alpha monitoring policies delete --quiet --project=${PROJECT_ID}"

# Uptime checks

delete_resources \
  "Uptime checks verwijderen" \
  "gcloud monitoring uptime list --filter=\"displayName:${ENVIRONMENT}\" --format=\"value(name)\" --project=${PROJECT_ID}" \
  "gcloud monitoring uptime delete --quiet --project=${PROJECT_ID}"


# Notification channels

delete_resources \
  "Notification channels verwijderen" \
  "gcloud beta monitoring channels list --filter=\"displayName:${ENVIRONMENT}\" --format=\"value(name)\" --project=${PROJECT_ID}" \
  "gcloud beta monitoring channels delete --quiet --project=${PROJECT_ID}"

echo ""

echo "  Monitoring volledig verwijderd voor ${ENVIRONMENT}"


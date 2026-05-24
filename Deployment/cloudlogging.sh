#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts
# Functie: cloud logging installeren op alle rider- VMs
# laatst aangepast door: Lauren Cools
# ===========================================

set -euo pipefail

while read -r VM ZONE; do
    echo "Installeer Ops Agent op: $VM (zone: $ZONE)"

    gcloud compute ssh "$VM" \
        --zone="$ZONE" \
        --command="
            curl -sSO https://dl.google.com/cloudagents/add-google-cloud-ops-agent-repo.sh
            sudo bash add-google-cloud-ops-agent-repo.sh --also-install
            sudo systemctl status google-cloud-ops-agent --no-pager
        " 2>/dev/null || echo "SSH mislukt voor $VM, verder gaan..."

    echo "Klaar: $VM"
done < <(
    gcloud compute instances list \
    --filter="name~'^rider-'" \
    --format="value(name.basename(),zone.basename())"
)

echo "Cloud Logging installatie voltooid."
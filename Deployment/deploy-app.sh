#!/bin/bash
# ==========================================
# Team 26 – The Club
# Functie: zero-downtime deploy vanuit CI/CD
# ==========================================
set -euo pipefail

IMAGE_URL=${1:-"eu.gcr.io/our-truth-489011-h1/ip-project:latest"}
TIMESTAMP=$(date +%Y%m%d%H%M%S)
NEW_TEMPLATE="rider-template-$TIMESTAMP"
MIG_NAME="rider-mig"
REGION="europe-west1"

log() { echo -e "\n$1\n"; }
fail() { echo "FOUT: $1"; exit 1; }

STARTUP_SCRIPT=$(cat <<EOF
#!/bin/bash
apt-get update -y
apt-get install -y docker.io
systemctl enable docker
systemctl start docker
gcloud auth configure-docker eu.gcr.io --quiet

docker pull ${IMAGE_URL}
docker stop rider_web 2>/dev/null || true
docker rm rider_web 2>/dev/null || true
docker run -d \
  --name rider_web \
  --restart always \
  --network host \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e ASPNETCORE_URLS=http://+:5000 \
  -e Prompts__RootPath=/app/Prompts \
  -e USE_SECRET_MANAGER=true \
  -e GOOGLE_CLOUD_PROJECT=our-truth-489011-h1 \
  ${IMAGE_URL}
EOF
)

log "1/5 Nieuwe instance template aanmaken met image: $IMAGE_URL"
gcloud compute instance-templates create "$NEW_TEMPLATE" \
  --machine-type=e2-micro \
  --image-family=debian-12 \
  --image-project=debian-cloud \
  --region=europe-west1 \
  --tags=http-server,https-server \
  --scopes=cloud-platform \
  --metadata=startup-script="$STARTUP_SCRIPT" || fail "template aanmaken mislukt"

log "2/5 Rolling update starten met nieuwe template"
gcloud compute instance-groups managed rolling-action start-update "$MIG_NAME" \
  --region="$REGION" \
  --version=template="$NEW_TEMPLATE" \
  --max-surge=3 \
  --max-unavailable=0 \
  --quiet || fail "rolling update mislukt"

gcloud compute instance-groups managed update "$MIG_NAME" \
  --region="$REGION" \
  --initial-delay=300 \
  --quiet

log "3/5 Wachten op stabiliteit"
TIMEOUT=1600
ELAPSED=0
while true; do
  STATUS=$(gcloud compute instance-groups managed describe "$MIG_NAME" \
    --region="$REGION" \
    --format="value(status.isStable)")

  if [ "$STATUS" = "True" ]; then
    echo "MIG is stabiel"
    break
  fi

  if [ "$ELAPSED" -ge "$TIMEOUT" ]; then
    fail "Timeout: MIG niet stabiel na ${TIMEOUT}s"
  fi

  echo "Wachten... ($ELAPSED/${TIMEOUT}s)"
  sleep 15
  ELAPSED=$((ELAPSED + 15))
done

log "4/5 Deploy succesvol"
echo "Alle instances gezond"
echo "Deploy succesvol (zero downtime)"

log "5/5 Database authorized networks updaten"
IPS=$(gcloud compute instances list \
  --filter="name~'^rider-'" \
  --format='value(networkInterfaces[0].accessConfigs[0].natIP)' \
  | paste -sd ',')

if [ -z "$IPS" ]; then
  fail "Geen rider- VMs gevonden"
fi

echo "IPs toevoegen aan Cloud SQL: $IPS"
gcloud sql instances patch rider-postgres16 \
  --authorized-networks="$IPS" \
  --quiet

echo "Database authorized networks bijgewerkt"
#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts
# Functie: instance template
# laatst aangepast:door Lauren Cools
# ==========================================
gcloud compute instance-templates create rider-template-v5 \
  --machine-type=e2-micro \
  --image-family=debian-12 \
  --image-project=debian-cloud \
  --region=europe-west1 \
  --tags=http-server,https-server \
  --scopes=cloud-platform \
  --metadata=startup-script='#!/bin/bash
apt-get update -y
apt-get install -y docker.io
systemctl enable docker
systemctl start docker
gcloud auth configure-docker eu.gcr.io --quiet
docker pull eu.gcr.io/our-truth-489011-h1/ip-project:latest
docker run -d \
  --name rider_web \
  --restart always \
  -p 5000:8080 \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e ASPNETCORE_URLS=http://+:8080 \
  -e Prompts__RootPath=/app/Prompts \
  -e USE_SECRET_MANAGER=true \
  eu.gcr.io/our-truth-489011-h1/ip-project:latest
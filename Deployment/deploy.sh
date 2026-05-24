#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts
# Functie: alles deployen
# laatst aangepast:door Lauren Cools
# ==========================================

set -euo pipefail

# functies
log () {
    echo ""
    echo "$1"
    echo ""
}

run() {
    echo "opstarten: $1"
    bash "$1"
    echo "klaar: $1"
}

wait_for() {
    echo "wacht $1 seconden"
    sleep "$1"
}

# --------------------------------------
# meerdere omgevingen
ENV=${1:-prod}

case $ENV in
  prod|dev|test) ;;
  *)
    echo "gebruik: bash deploy.sh [prod|dev|test]"
    exit 1
    ;;
esac

echo ""
echo "omgeving is: $ENV"
echo ""

echo "starten met deployen"

# --------------------------------------
# geoblocking
log "stap 1 van de 10: cloud armor + geoblocking opzetten"
run "./Cloudarmor+Geoblocking.sh"


# instance group
log "stap 2 van de 10: Instance group opzetten"
run "./instanceGroup.sh"
wait_for 60

# database
log "stap 3 van de 10: database opzetten "
run "./database-on.sh"
wait_for 30

# backup
log "stap 4 van de 10: auto backup opzetten "
run "./autoBackup.sh"

# loadbalancer
log "stap 5 van de 10: Load Balancer opzetten"
run "./loadBalancer.sh"
wait_for 20

# ssl
log "stap 6 van de 10: ssl certificaten opzetten"
run "./sslCertificaten.sh"
wait_for 60

# cloud logging
log "stap 7 van de 10: cloud logging gebruiken"
run "./cloudLogging.sh"

# monitoring
log "stap 8 van de 10: monitoring opzetten"
run "./setup-monitoring.sh"
# smtpServer
log "stap 9 van de 10: mail server opzetten"
run "./smtpServer.sh" install

# vm opstarten
log "stap 10 van de 10: vm opstarten"
run "VM-on.sh"


# --------------------------------------
echo ""
echo "deployment is gelukt"
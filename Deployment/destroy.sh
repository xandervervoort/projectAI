#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts
# Functie: alles afbreken
# laatst aangepast: door Lauren Cools
# ===========================================

set -euo pipefail

# functies
log () {
    echo ""
    echo "$1"
    echo ""
}

run() {
    echo "verwijderen: $1"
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
    echo "gebruik: bash destroy.sh [prod|dev|test]"
    exit 1
    ;;
esac

echo ""
echo "omgeving is: $ENV"
echo ""

echo "starten met verwijderen"

# --------------------------------------
# vm uitschakelen
log "stap 1 van de 12: vm uitschakelen"
run "./VM-off.sh"

# ssl verwijderen
log "stap 2 van de 12: ssl certificaten verwijderen"
run "./sslCertificaten.sh remove"
wait_for 10

# mail server verwijderen
log "stap 3 van de 12: mail server verwijderen"
run "./smtpServer.sh uninstall"

# docker stoppen
log "stap 4 van de 12: docker containers stoppen"
run "./docker-compose-run.sh down"

# template verwijderen
log "stap 5 van de 12: vm template verwijderen"
run "./riderTemplate.sh delete"

# load balancer verwijderen
log "stap 6 van de 12: load balancer verwijderen"
run "./loadBalancer.sh delete"
wait_for 10

# instance group verwijderen
log "stap 7 van de 12: instance group verwijderen"
run "./instanceGroup.sh delete"

# cloud logging stoppen
log "stap 8 van de 12: cloud logging uitschakelen"
run "./cloudLogging.sh stop"

# monitoring teardown
log "stap 9 van de 12: monitoring uitschakelen"
run "./teardown-monitoring.sh"

# cloud armor verwijderen
log "stap 10 van de 12: cloud armor + geoblocking verwijderen"
run "./Cloudarmor+Geoblocking.sh delete"

# backups stoppen
log "stap 11 van de 12: auto backup stoppen"
run "./autoBackup.sh stop"

# database stoppen
log "stap 12 van de 12: database stoppen"
run "./database-off.sh"

# --------------------------------------
echo ""
echo "alles is volledig verwijderd"
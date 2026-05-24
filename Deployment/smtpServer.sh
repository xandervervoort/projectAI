#!/bin/bash
# ===========================================
# Team 26 – The Club
# deployment team : Lauren Cools en Jens Geeraerts 
# Functie: Mail server aanmaken    
# laatst aangepast:door Lauren Cools  
# ===========================================

set -e


MAIL_HOSTNAME="mail.theclub.local"
MAIL_DOMAIN="theclub.local"
MAIL_USER="theclub"
MAIL_PASS="test123"

install_mailserver() {

    echo "Installeren..."
    apt update
    DEBIAN_FRONTEND=noninteractive apt install -y postfix dovecot-imapd dovecot-pop3d mailutils mutt

    echo "Postfix instellen..."
    postconf -e "myhostname = $MAIL_HOSTNAME"
    postconf -e "mydomain = $MAIL_DOMAIN"
    postconf -e "myorigin = /etc/mailname"
    postconf -e "inet_interfaces = all"
    postconf -e "mydestination = \$myhostname, localhost.\$mydomain, localhost, \$mydomain"
    postconf -e "home_mailbox = Maildir/"

    echo "$MAIL_DOMAIN" > /etc/mailname

    echo "User aanmaken..."
    id "$MAIL_USER" &>/dev/null || useradd -m -s /bin/bash "$MAIL_USER"
    echo "$MAIL_USER:$MAIL_PASS" | chpasswd

    echo " Maildir maken..."
    sudo -u "$MAIL_USER" maildirmake.dovecot /home/$MAIL_USER/Maildir

    echo "Dovecot instellen..."
    sed -i 's|^#mail_location =.*|mail_location = maildir:~/Maildir|' /etc/dovecot/conf.d/10-mail.conf

    systemctl restart postfix
    systemctl restart dovecot

    echo "➡ Testmail sturen..."
    echo "Test mail werkt" | mail -s "Test" $MAIL_USER@localhost

    sleep 2

    echo " FIX: new → cur (anders zie je niks in mutt)"
    sudo -u "$MAIL_USER" bash -c 'mv ~/Maildir/new/* ~/Maildir/cur/ 2>/dev/null || true'

    echo " Mutt config maken..."
    sudo -u "$MAIL_USER" bash -c 'cat > ~/.muttrc <<EOF
set mbox_type=Maildir
set folder="~/Maildir"
set spoolfile="~/Maildir"
set record="~/Maildir/sent"
set postponed="~/Maildir/drafts"
EOF'

    echo ""
    echo "===================================="
    echo " Klaar!"
    echo "===================================="
    echo ""
    echo "Test met:"
    echo "sudo -u $MAIL_USER mutt"
    echo ""
}

case "${1:-}" in
    install)
        install_mailserver
        ;;
    *)
        echo "Gebruik:"
        echo "sudo bash script.sh install"
        ;;
esac
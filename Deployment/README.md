# Deployment documentatie – Team 26: The Club

Dit document beschrijft onze architectuur en hoe je het systeem gebruikt.



## 1. Deployment architectuur

![foto architectuur](img.png)

Het volledige diagram staat in: [ip_architecture.drawio](./doc/ip_architecture.drawio)



## 2. Gebruik van het systeem

### Via Linux (lokale ontwikkeling)

Zorg dat je **Google Cloud SDK** en **Docker** hebt geïnstalleerd. Check dan of je correct bent ingelogd en het juiste project hebt ingesteld:

```bash
gcloud auth list
gcloud config set project our-truth-489011-h1
```

Ga naar de deployment map en maak de scripts uitvoerbaar:

```bash
cd Deployment/
chmod +x *.sh
```

Start de deployment met de gewenste omgeving als argument:

```bash
./deploy.sh [prod|dev|test]
```

Voorbeeld voor productie:

```bash
./deploy.sh prod
```

### Via GitLab (CI/CD)

Elke push naar de repository triggert automatisch de pipeline in `.gitlab-ci.yml`. Die doorloopt drie fases:

- **test** – unit- en integratietests uitvoeren
- **build** – Docker-image bouwen en pushen naar de Container Registry (`eu.gcr.io/our-truth-489011-h1/ip-project:latest`)
- **deploy** – upgrade uitvoeren op de actieve omgeving (handmatig te triggeren bij een push naar `main`)



## 3. Hoe het werkt (Architectuur)

Het systeem **is gebaseerd op een Infrastructure-as-Code (IaC) methodologie**. In plaats daarvan maakt de setup gebruik van modulaire shell scripts die rechtstreeks de `gcloud` CLI aanroepen om de resources stapsgewijs uit te rollen en te configureren.
1. **Containerisatie** – de applicatie draait als Docker-container op onze GCP VM's.
2. **Registry & naamgeving** – gebouwde images worden opgeslagen in de **Google Container Registry**. Het image-pad ziet er zo uit: `eu.gcr.io/our-truth-489011-h1/ip-project:latest`. We werken met de `latest` tag zodat de recentste versie altijd direct beschikbaar is.
3. **Schalen** – we draaien op een **Managed Instance Group** (`rider-mig`, regio `europe-west1`, template `rider-template-base`). Zodra de CPU boven de 70% gaat, komen er automatisch extra instances bij. Minimum is 2, maximum 5.
4. **Sessies & AI-limiet:**
    - Sessies worden centraal opgeslagen in de PostgreSQL-database (tabel `http_sessions`) via `Community.Microsoft.Extensions.Caching.PostgreSql`. Zo verliest een gebruiker z'n sessie niet bij horizontaal schalen.
    - De `AiRateLimitService` beperkt elke gebruiker tot **20 Gemini-aanroepen per 60 minuten**. Dit is aanpasbaar in `appsettings.json`.
5. **Scripts** – `deploy.sh` is de centrale controller en roept automatisch 10 subscripts aan.

### Veiligheid en wachtwoorden

Niets wordt hardcoded. Alle gevoelige gegevens staan versleuteld in de **GCP Secret Manager**. Zodra de applicatie opstart met `USE_SECRET_MANAGER=true`, haalt `SecretManagerServiceClient` automatisch de volgende secrets op:

- `db-connection-string` – de volledige PostgreSQL connection string
- `google-project-id` – het actieve GCP project-ID

### Netwerk, beveiliging en monitoring

- **WAF & geoblocking** – via **Cloud Armor** (`eu-only-policy`) is de applicatie enkel bereikbaar vanuit Europa (BE, NL, DE, FR, ...). Andere IP-adressen krijgen een `403 Forbidden`.
- **Load balancer & HTTPS** – een HTTPS Load Balancer dwingt veilig verkeer af via een automatisch vernieuwd Google Managed SSL-certificaat. HTTP wordt doorgestuurd naar HTTPS.
- **Monitoring** – `setup-monitoring.sh` activeert Google Cloud Monitoring en stuurt automatisch e-mailmeldingen bij problemen op vlak van CPU, uptime en beschikbaarheid.



## 4. Beschrijving per script

Alle scripts staan in de map `Deployment/`.

- **`deploy.sh [omgeving]`** – start de volledige deployment: Cloud Armor, MIG, database, auto-backup, load balancer, SSL, Cloud Ops Agent, monitoring, SMTP en VM aan.
- **`destroy.sh`** – verwijdert alle actieve resources (MIG, load balancer, SSL, firewall en database). *Let op: data gaat hierbij verloren.*
- **`upgrade-no-downtime.sh`** – rolling update zonder downtime. Vervangt het image in de Instance Template en rolt dit geleidelijk uit over `rider-mig` in `europe-west1`.
- **`database-on.sh` / `database-off.sh`** – zet de Cloud SQL instantie (`rider-postgres16`) aan of uit. Handig om kosten te besparen in dev/test.
- **`autoBackup.sh` / `restore.sh`** – dagelijkse backup om 02:00 (7 backups bewaard, PITR ingeschakeld). `restore.sh` zoekt de laatste geslaagde backup en herstelt die na bevestiging.
- **`cloudlogging.sh`** – installeert de Cloud Ops Agent op alle VM's die beginnen met `rider-` voor gecentraliseerde logverwerking.

### Database toegang & wachtwoorden

- **Wachtwoord opzoeken** – ga naar de **Secret Manager**, zoek `db-connection-string`, klik op de huidige versie en kies "Secret Value weergeven".
- **Queries uitvoeren via de browser** – ga naar **Cloud SQL**, open `rider-postgres16` en klik op **Cloud SQL Studio** in het linkermenu. Log in met de gegevens uit Secret Manager.
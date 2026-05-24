# The Club – Readme

## Groep 26

**Leden:**
- Inne De Bock
- Jens Geeraerts
- Lauren Cools
- Timothy Schoofs
- Xander Vervoort



## Lokaal opstarten met Docker

### Vereisten

Zorg dat je het volgende hebt geïnstalleerd:

- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [Google Cloud SDK](https://cloud.google.com/sdk/docs/install)
  Na het installeren van de Google Cloud SDK, log je in en stel je het juiste project in:

```bash
gcloud auth login
gcloud config set project our-truth-489011-h1
```

### Stappen

**1.naar juiste map gaan**
```bash
cd .\Deployment\ 
```

**2. Applicatie opstarten**

```bash
docker compose build --no-cache
docker compose up 
```

De eerste keer duurt dit even omdat alle images gebouwd worden. Daarna gaat het sneller.

**3. Applicatie openen**

Ga naar [http://localhost:8080](http://localhost:8080) in je browser.

Om de applicatie te stoppen:

```bash
docker compose down
```



## Inloggegevens

Admin: admin@theclub.com                  Admin123!

platformbeheerder:  admin@tree-company.com   Treecompany123!


## Veelvoorkomende problemen

**Poort is al in gebruik**
Een andere applicatie gebruikt al poort 8080. Pas de poort aan in `docker-compose.yml` of stop de andere applicatie.

**Database start niet op**
Soms start de database trager op dan de applicatie verwacht. Probeer:

```bash
docker compose down
docker compose up --build
```

**Wijzigingen worden niet opgepikt**
Stop de containers en start opnieuw op met de `--build` flag zodat het image opnieuw gebouwd wordt.
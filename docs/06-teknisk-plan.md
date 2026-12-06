# 06 Teknisk plan

Planen bygger på user stories i [04](04-user-stories.md) och antagandena i [02](02-kundfragor.md).

## Domänmodell

```mermaid
erDiagram
    ATERFORSALJARE ||--o{ ANVANDARE : "har chefer och tekniker"
    ATERFORSALJARE ||--o{ MOTOR : "ansvarar för"
    MOTOR ||--o{ SERVICERAD : "får"
    ATERFORSALJARE ||--o{ SERVICERAD : "tar emot"
    ANVANDARE ||--o{ SERVICERAD : "skickar (analytiker)"
    SERVICERAD ||--o{ TILLDELNING : "har"
    ANVANDARE ||--o{ TILLDELNING : "utför (tekniker)"
    SERVICERAD ||--o{ AVVISNING : "kan få"
    SERVICERAD ||--o| ATERRAPPORT : "får högst en"
    SERVICERAD ||--o| BEDOMNING : "får högst en"
    SERVICERAD ||--o{ HANDELSE : "loggas i"

    ATERFORSALJARE {
        int id PK
        string namn
        string ort
        string land
    }
    ANVANDARE {
        int id PK
        string namn
        string epost UK
        string losenordshash
        string roll "Analytiker, Chef, Tekniker"
        int aterforsaljare_id FK "tom för analytiker"
        bool aktiv
    }
    MOTOR {
        string serienummer PK
        string modell
        string anvandning "Marin, Industri"
        int drifttimmar
        string plats
        string kund
        int aterforsaljare_id FK
    }
    SERVICERAD {
        int id PK
        string motor_serienummer FK
        int aterforsaljare_id FK
        int analytiker_id FK
        string rubrik
        string beskrivning
        string rekommenderad_kontroll
        string bradska "Hog, Normal, Lag"
        date svarsdatum
        string status
        datetime skapad
    }
    TILLDELNING {
        int id PK
        int rad_id FK
        int tekniker_id FK
        int tilldelad_av FK
        datetime tilldelad
        bool aktiv
    }
    AVVISNING {
        int id PK
        int rad_id FK
        int aterforsaljare_id FK
        int avvisad_av FK
        string orsak
        datetime avvisad
    }
    ATERRAPPORT {
        int id PK
        int rad_id FK "unik"
        int tekniker_id FK
        date utford
        string fynd
        string atgard
        int drifttimmar
        string stamde "Ja, Delvis, Nej"
        datetime skickad
    }
    BEDOMNING {
        int id PK
        int rad_id FK "unik"
        int analytiker_id FK
        string utfall "Ratt, Delvis, Fel"
        string kommentar
        datetime bedomd
    }
    HANDELSE {
        int id PK
        int rad_id FK
        int anvandare_id FK
        string fran_status
        string till_status
        datetime tid
    }
```

### Rådets status

```mermaid
stateDiagram-v2
    [*] --> Skickat: analytikern skickar (UC-1)
    Skickat --> Tilldelat: chefen tilldelar (UC-2)
    Tilldelat --> Tilldelat: chefen byter tekniker
    Tilldelat --> Pagar: teknikern påbörjar (UC-3)
    Pagar --> Rapporterat: teknikern skickar återrapport
    Rapporterat --> Stangt: analytikern bedömer (UC-4)
    Skickat --> Avvisat: chefen avvisar (UC-5)
    Tilldelat --> Avvisat: chefen avvisar
    Avvisat --> Skickat: analytikern skickar om
    Avvisat --> Stangt: analytikern stänger
    Stangt --> [*]
```

Försenat är ingen egen status. Ett råd räknas som försenat när svarsdatumet har passerat och rådet inte har nått Rapporterat. Det räknas fram vid varje hämtning, så att statusen inte kan bli fel.

## Arkitektur

```mermaid
flowchart LR
    subgraph Klient[Webbläsare, dator och mobil]
        FE[React-app<br/>TypeScript, Vite]
    end
    subgraph Server[Container i molnet]
        API[ASP.NET Core Web API<br/>.NET 8]
        JOB[Bakgrundsjobb<br/>försenade råd, varje natt]
    end
    DB[(SQL Server)]
    MAIL[E-posttjänst]

    FE -- "HTTPS, JSON<br/>JWT i Authorization-header" --> API
    API -- "Entity Framework Core" --> DB
    JOB --> DB
    JOB -- "påminnelse till chefen" --> MAIL
```

| Del | Val | Varför |
|---|---|---|
| Frontend | React med TypeScript och Vite | En webbsida som fungerar både på dator och i mobil, så att teknikern inte behöver en egen app. Rollen styr vilka vyer som visas. |
| Backend | ASP.NET Core Web API | Inbyggt stöd för inloggning med JWT och rollbaserade policyer. All behörighetskontroll görs här, aldrig bara i frontend. |
| Databas | SQL Server via Entity Framework Core. Lokalt används SQL Server LocalDB. | Relationsdata med tydliga kopplingar mellan motor, återförsäljare och råd. Migreringar versionshanteras. Planen sa först PostgreSQL. Bytet gjordes i Del B eftersom SQL Server redan fanns i utvecklingsmiljön och fungerar direkt med .NET. |
| Bakgrundsjobb | Hosted service i API:t | Markerar inget i databasen men skickar påminnelse om försenade råd (US-2.6). |
| Drift | Docker-container, GitHub Actions för bygge och test | Samma miljö lokalt och i molnet. Varje pull request byggs och testas. |

### Säkerhet

- Lösenord sparas som hash med ASP.NET Core Identity. Inloggningen spärras en stund efter flera misslyckade försök.
- Varje anrop kontrollerar två saker: att rollen får göra handlingen (annars 403), och att datan hör till användaren (annars 404, så att det inte avslöjas att datan finns). Se missbruksberättelserna MB-1 till MB-4.
- Chefens och teknikerns återförsäljare hämtas alltid från token, aldrig från parametrar i anropet.
- Alla statusändringar loggas i Handelse med vem och när.
- All trafik går över HTTPS.

## API-endpoints

Alla endpoints utom inloggningen kräver en giltig token. Utan token är svaret 401.

| Metod | URL | Roll | Svar |
|---|---|---|---|
| POST | /api/auth/login | Alla | 200 med token och roll. 401 vid fel uppgifter |
| GET | /api/me | Alla | 200 med namn, roll och återförsäljare |
| GET | /api/engines/{serienummer} | Analytiker | 200 med motorn och ansvarig återförsäljare. 404 om motorn inte finns |
| GET | /api/engines/{serienummer}/advice | Analytiker, Tekniker | 200 med tidigare råd och återrapporter för motorn. Teknikern bara för motorer i egna uppdrag, annars 404 |
| GET | /api/dealers | Analytiker | 200 med återförsäljare, för att skicka om ett råd |
| GET | /api/advice | Alla | 200 med råd filtrerade på roll: alla för analytikern, egen återförsäljare för chefen, egna uppdrag för teknikern. Filter: status, återförsäljare, försenat |
| POST | /api/advice | Analytiker | 201 med rådet. 400 om fält saknas eller svarsdatumet har passerat |
| GET | /api/advice/{id} | Alla | 200 med rådet, motorn, återrapport och bedömning. 404 om rådet inte hör till användaren |
| PUT | /api/advice/{id} | Analytiker | 200. Ändrar rubrik, beskrivning, brådska och svarsdatum innan rådet är rapporterat. 403 för andra roller |
| PUT | /api/advice/{id}/assignment | Chef | 200 och status Tilldelat. 404 om rådet eller teknikern hör till en annan återförsäljare |
| POST | /api/advice/{id}/rejection | Chef | 200 och status Avvisat. 400 om orsaken saknas |
| POST | /api/advice/{id}/resend | Analytiker | 200 och status Skickat hos den nya återförsäljaren. 409 om rådet inte är avvisat |
| POST | /api/advice/{id}/start | Tekniker | 200 och status Pågår. 404 om rådet inte är tilldelat teknikern |
| POST | /api/advice/{id}/report | Tekniker | 201 och status Rapporterat. 400 om fält saknas. 403 om det redan finns en rapport |
| POST | /api/advice/{id}/assessment | Analytiker | 201 och status Stängt. 409 om rådet saknar återrapport. 403 för andra roller |
| GET | /api/stats | Analytiker | 200 med svarsgrad och träffsäkerhet för de senaste 90 dagarna |
| GET | /api/technicians | Chef | 200 med teknikerna hos chefens återförsäljare |
| POST | /api/technicians | Chef | 201. Kontot kopplas till chefens återförsäljare |
| PATCH | /api/technicians/{id} | Chef | 200. Aktiverar eller inaktiverar kontot. 404 om teknikern hör till en annan återförsäljare |

## Behörighetsmatris

Ja betyder att rollen får, med den begränsning som står. Nej ger svaret 403. Data som hör till någon annan ger 404.

| Handling eller data | Analytiker | Chef hos återförsäljare | Tekniker |
|---|---|---|---|
| Logga in och se sin egen profil | Ja | Ja | Ja |
| Söka motor och se motorns data | Ja, alla motorer | Ja, motorer i råd till egen återförsäljare | Ja, motorer i egna uppdrag |
| Se tidigare råd för en motor | Ja | Ja, råd till egen återförsäljare | Ja, för motorer i egna uppdrag |
| Lista råd | Ja, alla | Ja, egen återförsäljare | Ja, egna uppdrag |
| Läsa ett råd och motorns data | Ja, alla | Ja, egen återförsäljare | Ja, egna uppdrag |
| Skapa ett råd | Ja | Nej | Nej |
| Ändra ett råd | Ja, innan rådet är rapporterat | Nej | Nej |
| Tilldela eller byta tekniker | Nej | Ja, egna tekniker och egna råd | Nej |
| Avvisa ett råd | Nej | Ja, egna råd | Nej |
| Skicka om ett avvisat råd | Ja | Nej | Nej |
| Påbörja ett råd | Nej | Nej | Ja, egna uppdrag |
| Skicka återrapport | Nej | Nej | Ja, egna uppdrag, en gång |
| Läsa återrapport | Ja, alla | Ja, egen återförsäljare | Ja, egna uppdrag |
| Bedöma ett råd | Ja | Nej | Nej |
| Se statistik | Ja | Nej | Nej |
| Hantera teknikerkonton | Nej | Ja, egen återförsäljare | Nej |
| Få påminnelse om försenade råd | Nej | Ja, egen återförsäljare | Nej |

## Mätvärden

Kunden har inte svarat på F-9, så nuläget är inte känt. Under den första månaden mäts nuläget med systemet, och det blir baslinjen som målen jämförs med.

| Id | Mätvärde | Nuläge | Mål | Hur det mäts |
|---|---|---|---|---|
| MV-1 | Andel råd som får en återrapport senast på svarsdatumet | Okänt. Svar följs inte upp i dag, och casets text säger att analytikerna sällan får veta resultatet. Mäts den första månaden. | Minst 80 % sex månader efter start | Antal råd med en återrapport skickad senast på svarsdatumet, delat med antal råd vars svarsdatum har passerat. Räknas löpande för de senaste 90 dagarna från Servicerad och Aterrapport, och visas för analytikern (US-3.4). |
| MV-2 | Andel råd som analytikern har bedömt | Okänt. Det finns inget sätt att bedöma råd i dag, så i praktiken 0 %. | Minst 70 % av de rapporterade råden bedöms inom 14 dagar | Antal råd med en bedömning, delat med antal råd med en återrapport, för de senaste 90 dagarna. Räknas från Aterrapport och Bedomning. |

Andelen bedömda råd som var Rätt visas också (US-3.4). Den har inget mål, eftersom den ska visa hur träffsäkra råden är och inte styra hur analytikern bedömer.

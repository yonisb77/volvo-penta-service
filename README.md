# ⚙️ Serviceråd: Från analys till återrapport

[![CI](https://github.com/yonisb77/volvo-penta-service/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/yonisb77/volvo-penta-service/actions/workflows/ci.yml)
[![Driftsatt på Render](https://img.shields.io/badge/demo-servicerad.onrender.com-0b7285)](https://servicerad.onrender.com)

> **Ett system för sluten återkoppling mellan motoranalys och fältservice** — där analytiker skickar serviceråd till återförsäljare, verkstadschefer fördelar uppdrag till tekniker och utfallet av varje kontroll rapporteras tillbaka för att förbättra framtida felprognoser.

> [!IMPORTANT]
> **Ansvarsfriskrivning:** Detta är ett fiktivt utbildningsprojekt inspirerat av Volvo Penta och baserat på offentlig information. Företaget står inte bakom projektet, och samtliga personer, motorer och data i lösningen är påhittade.

---

### 🔗 Snabblänkar
* 🚀 **[Öppna appen (driftsatt på Render)](https://servicerad.onrender.com)**: första anropet kan ta upp till en minut, eftersom gratistjänsten somnar när ingen använder den
* 🖥️ **[Öppna klickbar prototyp (GitHub Pages)](https://yonisb77.github.io/volvo-penta-service/05-design/prototyp/)**
* 📋 **[Öppna GitHub Project (Planering & Board)](https://github.com/users/yonisb77/projects/3)**
* 📸 **[Se skärmdumpar av projektvyer](docs/board/README.md)**
* 🤖 **[Läs AI-loggen](docs/ai-logg.md)**
* 📊 **[Mätvärden MV-1 och MV-2](#-mätvärden-mv-1-och-mv-2)**
* 🔐 **[Säkerhet och curl-genomgång](docs/07-sakerhet.md)**
* 💭 **[Läs reflektionen](docs/reflektion.md)**

---

## 🖼️ Så ser det ut

<table>
  <tr>
    <td width="50%"><img src="docs/skarmdumpar/radslista.png" alt="Rådslistan för analytikern med svarsgrad och träffsäkerhet"><br><sub><b>S-2 Rådslista:</b> analytikern följer alla råd, svarsgrad (MV-1) och träffsäkerhet (MV-2).</sub></td>
    <td width="50%"><img src="docs/skarmdumpar/inkorg.png" alt="Inkorgen för chefen hos återförsäljaren"><br><sub><b>S-5 Inkorg:</b> chefen ser nya, tilldelade och rapporterade råd. Försenade visas först.</sub></td>
  </tr>
  <tr>
    <td width="50%"><img src="docs/skarmdumpar/bedomning.png" alt="Ett rapporterat råd med återrapport, bedömning och händelser"><br><sub><b>S-4 Rådsdetalj:</b> återrapporten, analytikerns bedömning och alla händelser.</sub></td>
    <td width="50%"><img src="docs/skarmdumpar/login.png" alt="Inloggningen med testkonton"><br><sub><b>S-1 Inloggning:</b> ett testkonto per roll.</sub></td>
  </tr>
</table>

<p align="center"><img src="docs/skarmdumpar/uppdrag-mobil.png" width="260" alt="Teknikerns uppdrag på mobilen"><br><sub><b>S-8 Uppdrag på mobilen:</b> teknikern har motordata och återrapporten i telefonen.</sub></p>

---

## 🎯 Bakgrund & Problemställning

Analytiker övervakar motordata och identifierar tidiga tecken på avvikelser innan ett driftstopp inträffar. När en risk upptäcks skickas ett **serviceråd** till den återförsäljare som ansvarar för motorn. 

**Problemet i dag:** Återkopplingen bryts efter att rådet skickats. Analytikern får sällan veta om rådet åtgärdades, vad teknikern faktiskt hittade vid kontrollen eller om analysen träffade rätt. Utan denna återrapport saknas underlag för att kalibrera och förbättra framtida prediktioner.

```mermaid
flowchart LR
    A[📊 Analytiker<br/>Upptäcker avvikelse & skickar råd] --> B[🏢 Chef hos återförsäljare<br/>Tar emot & tilldelar uppdrag]
    B --> C[🔧 Tekniker<br/>Utför kontroll & loggar utfall]
    C -.->|Återrapport & träffsäkerhet| A
```

---

## 👥 Användarroller

| Roll | Ansvar i systemet | Primärt fokus |
| :--- | :--- | :--- |
| **Analytiker** | Skapar och skickar serviceråd baserat på motordata samt följer upp inkomna återrapporter. | Träffsäkerhet, historik och analysunderlag |
| **Chef hos återförsäljare** | Tar emot inkommande serviceråd för sin anläggning och fördelar dem vidare till tillgängliga tekniker. | Resursplanering, statusöverblick och beläggning |
| **Tekniker** | Utför den fysiska kontrollen på motorn och dokumenterar fynd, åtgärder och utfall. | Snabb fältrapportering och tydliga instruktioner |

---

## 📚 Dokumentation (Del A)

> [!NOTE]
> **Status på kundfrågor:** Del A lämnades in utan kundsvar, enligt besked från läraren. Kunden svarade 2026-12-07. Svaren, antagandena jag hade innan och vad svaren ändrade står i `docs/02-kundfragor.md`.

| Dokument | Beskrivning | Nyckelinnehåll |
| :--- | :--- | :--- |
| **[01. Verksamheten](docs/01-foretaget.md)** | Företagsanalys & ramar | Företagsbeskrivning med källor, intressenter, personas, problemformulering och scope |
| **[02. Kundfrågor](docs/02-kundfragor.md)** | Frågor & svar | 10 numrerade kundfrågor (`F-1`–`F-10`), kundens svar och vad varje svar ändrade i lösningen |
| **[03. Use cases](docs/03-use-cases.md)** | Användningsfall & flöden | Use case-diagram, aktörer, förvillkor, huvudflöden, alternativa flöden och felflöden |
| **[04. User stories](docs/04-user-stories.md)** | Kravspecifikation & säkerhet | Epics, 18 prioriterade user stories (MoSCoW) med Givet/När/Så samt 4 missbruksberättelser |
| **[05. Design](docs/05-design/README.md)** | UX, wireframes & prototyp | Skisser, wireframes i gråskala för 9 vyer samt länk till klickbar HTML-prototyp |
| **[06. Teknisk plan](docs/06-teknisk-plan.md)** | Arkitektur & datamodell | Domänmodell, systemarkitektur, API-endpoints, behörighetsmatris och mätvärden |
| **[07. Säkerhet](docs/07-sakerhet.md)** | Skydd & begränsningar | Inloggning, behörighet, indata, headers, hemligheter och kända begränsningar, kopplat till MB-1–MB-4 och testerna |
| **[AI-logg](docs/ai-logg.md)** | Transparens kring AI-stöd | Redovisning av vad AI använts till och vad jag själv skrivit, granskat och ändrat |

---

## 🔗 Spårbarhet & ID-system

För att varje krav ska gå att följa hela vägen från kundantagande till färdig vy och testfall används ett enhetligt ID-system genom hela repot:

```mermaid
flowchart LR
    F["F-1<br/>Kundfråga"] --> UC["UC-1<br/>Use Case"]
    UC --> EP["EP-1<br/>Epic"]
    EP --> US["US-1.2 (K1, K2)<br/>User Story & Kriterier"]
    US --> S["S-1<br/>Skärm i prototyp"]
    US --> MV["MV-1<br/>Mätvärde"]
    MB["MB-1<br/>Missbruksberättelse"] -.->|Säkerhetskrav| US
```

| Prefix | Betydelse | Exempel & användning |
| :--- | :--- | :--- |
| **`F-x`** | Kundfråga / Antagande | `F-1` — Kopplar antaganden till påverkade krav |
| **`UC-x`** | Use Case | `UC-1` — Beskriver systemflöden och felfall |
| **`EP-x`** | Epic | `EP-1` — Övergripande funktionsområde i GitHub Project |
| **`US-x.y`** | User Story | `US-1.2` — Acceptanskriterier numreras **`K1`**, **`K2`** osv. inne i storyn |
| **`MB-x`** | Missbruksberättelse | `MB-1` — Säkerhetskrav och behörighetsnekande (`401`/`403`/`404`) |
| **`S-x`** | Skärm / Vy | `S-1` — Visas i hörnet av varje vy i wireframes och prototypen. I appen syns id:t efter `?skarm` i adressen |
| **`MV-x`** | Mätvärde | `MV-1` — KPI som mäter om lösningen skapar värde för kunden |

---

## 📊 Mätvärden (MV-1 och MV-2)

Båda mätvärdena från [06. Teknisk plan](docs/06-teknisk-plan.md) mäts i den driftsatta appen. `GET /api/stats` räknar dem från råden och återrapporterna i databasen, för de senaste 90 dagarna. Analytikern ser dem som nyckeltal överst i rådslistan (S-2, US-3.4), och `StatsTests` bevisar beräkningen.

| Id | Mätvärde | Nuläge hos kunden (F-9) | Mål | Uppmätt i demon 11 dec 2026 |
| :--- | :--- | :--- | :--- | :--- |
| **MV-1** | Svarsgrad: andel råd med återrapport senast på svarsdatumet | Ungefär 33 % | Minst 80 % efter sex månader | **100 %**: 2 av 2 råd vars svarsdatum har passerat fick en återrapport i tid |
| **MV-2** | Träffsäkerhet: andel rapporterade råd med Fel bekräftat, per typ | Okänt | Siffran finns för varje typ med minst tio rapporterade råd | **Kylsystem 100 %**: 2 av 2 rapporterade råd hade Fel bekräftat. Övriga typer har inga rapporterade råd än |

Demodatan är påhittad, så siffrorna visar att mätningen fungerar, inte vilken effekt lösningen har hos kunden. Med riktiga råd skulle MV-1 visa om andelen svar går från vart tredje råd mot målet, och MV-2 skulle ge kunden den siffra per typ som saknas i dag.

---

## 🔑 Testkonton

Alla konton och all data är påhittade. Lösenordet är `Demo123!` för alla. Knapparna under inloggningen fyller i ett konto per roll.

Demomiljön återställs varje gång servern startar. Datumen räknas då från samma dag, och det som besökare har lagt till eller ändrat försvinner.

| Roll | E-post | Återförsäljare | Bra att prova |
| :--- | :--- | :--- | :--- |
| Analytiker | `sara.lindqvist@exempel.se` | Volvo Penta | Skapa ett råd, läsa och bedöma återrapporter, skicka om avvisade råd, svarsgrad och träffsäkerhet |
| Chef | `jonas.berg@exempel.se` | Västkust Marin & Industri | Inkorgen, försenade råd, tilldela eller avvisa ett råd, lägga till och inaktivera tekniker |
| Chef | `maria.sund@exempel.se` | Norrkust Motor & Båt | Ser bara sin egen återförsäljares råd |
| Tekniker | `lina.ek@exempel.se` | Västkust Marin & Industri | Har ett uppdrag från början. Mina uppdrag och återrapport |
| Tekniker | `amir.haddad@exempel.se` | Västkust Marin & Industri | Har inga uppdrag förrän chefen tilldelar ett |
| Tekniker (inaktiv) | `peter.holm@exempel.se` | Västkust Marin & Industri | Kan inte logga in. Har skickat två äldre återrapporter |

---

## 💻 Kör lokalt (Del B)

Koden ligger i [`backend/`](backend) (ASP.NET Core Web API, .NET 10, SQL Server) och [`frontend/`](frontend) (React, TypeScript, Vite).

**Krav:** .NET 10 SDK, Node 24 och SQL Server LocalDB (följer med Visual Studio och SQL Server Express).

1. **Starta backend** i en terminal. Databasen skapas och fylls med påhittad testdata första gången.
   ```sh
   cd backend
   dotnet run --project src/ServiceRad.Api --launch-profile http
   ```
   API:t svarar på http://localhost:5080.
2. **Starta frontend** i en annan terminal.
   ```sh
   cd frontend
   npm install
   npm run dev
   ```
   Öppna http://localhost:5173. Knapparna under inloggningen fyller i ett testkonto per roll. Lösenordet är `Demo123!`.
3. **Kör testerna** med `dotnet test` i `backend/`. GitHub Actions kör samma tester och bygger frontend för varje pull request.

### Kvalitet

* **Tester:** integrationstester för varje byggd user story och alla fyra missbruksberättelser, plus ett röktest mot PostgreSQL i containern (se Driftsättning).
* **Säkerhet:** lösenord som hash, spärr efter fem felaktiga försök, tillfälligt lösenord som byts vid första inloggningen, behörighet kontrollerad i varje anrop och säkerhetsheaders (CSP, HSTS med flera). Den driftsatta appen är granskad med curl. Se [07. Säkerhet](docs/07-sakerhet.md), med vad som hittades och lagades.
* **Tillgänglighet:** alla skärmar kontrollerade med axe-core mot WCAG 2.1 AA, på dator och mobil.

### Kör med Docker

Hela lösningen går att köra som containrar: API:t, React-appen och PostgreSQL.

1. Kopiera `.env.example` till `.env` och byt värdena. `.env` checkas aldrig in.
2. Kör `docker compose up --build`.
3. Öppna http://localhost:8080.

### Driftsättning

Appen körs på **https://servicerad.onrender.com** som en Docker-container på [Render](https://render.com), med PostgreSQL hos [Neon](https://neon.tech). Inställningen `Database:Provider` väljer databas: SQL Server lokalt och PostgreSQL i produktionen. Båda har egna migreringar (`Data/Migrations` och `Data/PostgresMigrations`).

GitHub Actions bygger containern och startar den mot PostgreSQL för varje pull request. Där körs ett röktest ([`.github/scripts/smoke.py`](.github/scripts/smoke.py)) som går igenom hela kedjan med alla tre rollerna, eftersom integrationstesterna kör mot en databas i minnet som inte översätter frågorna till SQL. När allt är grönt på `main` startar GitHub Actions en deploy på Render (CD). Hemligheterna (adressen till databasen, JWT-nyckeln och deploy hooken) finns bara på Render och i GitHub, aldrig i repot.

Ny migrering, för båda databaserna:

```sh
cd backend
dotnet ef migrations add <Namn> --context AppDbContext --project src/ServiceRad.Api --output-dir Data/Migrations
Database__Provider=Postgres ConnectionStrings__Default="Host=x" dotnet ef migrations add <Namn> --context PostgresDbContext --project src/ServiceRad.Api --output-dir Data/PostgresMigrations
```

---

## 🔄 Projektstyrning & Arbetssätt

* **GitHub Project:** Planering, prioritering (`MoSCoW`), estimering (`XS`–`XL`) och iterationer hanteras i [GitHub Project](https://github.com/users/yonisb77/projects/3) med vyer för *Board*, *Per epic*, *Must* och *Roadmap*. Skärmdumpar av samtliga vyer sparas vid varje inlämning i [docs/board](docs/board/README.md).
* **Branch- & PR-flöde:** Varje uppgift och user story motsvarar en issue. Allt arbete sker på en separat branch och mergas in i `main` via en pull request som automatiskt stänger sin kopplade issue (`Closes #<nr>`).

# 🤖 AI-logg — Del A

> [!NOTE]
> **Kort översikt:** Jag har själv gjort kundanalysen, formulerat kundfrågorna och antagandena, bestämt struktur/ID-system och källgranskat allt underlag. AI har använts som bollplank och verktyg för uppsättning via GitHub API, faktagranskning, utkast till specifikationer samt kodning av den klickbara HTML-prototypen.

| Område | Mitt fokus | AI:s roll |
| :--- | :--- | :--- |
| **GitHub & struktur** | Upplägg, ID-system (`F`, `S`, `EP`, `MV`, `K1`), vyer & automatiseringar | Skapa mappar, etiketter, issues (#1–#7) & mallar via API |
| **Företag & kundfrågor** | Kundanalys, 10 frågor, antaganden (`F-1`–`F-10`) & källkontroll | Söka fram källor, språkgranska & faktagranska meningar |
| **Krav & teknisk plan** | Ramar, spårbarhet, scope & granskning av samtliga utkast | Utkast till use cases, stories (#19–#44), diagram & matris |
| **Design & prototyp** | Val av vyer, flöde, wireframes i gråskala & board-skärmdumpar | Flödesskiss & statisk HTML-prototyp (GitHub Pages) |

---

## 🛠️ GitHub och projektstruktur
Jag bestämde upplägg utifrån uppgiften, skapade min egen ID-struktur (`F`, `S`, `EP`, `MV` samt `K1`/`K2` för acceptanskriterier), namngav mina epics och skrev avsnittet om arbetssätt i `README.md`. Gruppering, sortering, datumfält i Roadmap och automatiseringar ställde jag in manuellt i GitHub Project.

AI användes för att sätta upp mappar, etiketter, milestones, uppgifts-issues (`#1`–`#7`) och mallar via GitHub API, samt uppdatera filer och issues med mina ID:n. Jag kortade ner AI:s utkast till `README.md` och anpassade missbruksmallen för `401`/`403`/`404`.

## 🏢 Företaget, kundanalys och kundfrågor (`docs/01`–`docs/02`)
Kundanalysen (intressenter, roller/personas, problemformulering och scope), mina tio kundfrågor och mina antaganden (`F-1`–`F-10`) skrev jag själv utifrån caset.

AI hjälpte till att leta fram källor om Volvo Penta, språkgranska texten och dubbelkolla påståenden mot källorna. Efter att ha läst källorna själv bytte jag ut en tidningsartikel mot Volvo Pentas eget pressmeddelande, rättade källhänvisningen för Uptime Center och skrev om tre meningar där AI dragit för stora slutsatser (bl.a. gällde huvudkontoret hela koncernen, och det saknades stöd för "färre" partner).

## 📋 Use cases, user stories och teknisk plan (`docs/03`–`docs/04`, `docs/06`)
Jag satte ramarna utifrån caset och mina antaganden, kontrollerade att allt hängde ihop spårbart och såg till att Must-stories räcker för att lösa huvudproblemet på en vecka.

AI tog fram utkast till sex use cases med Mermaid-diagram, fyra epics, 18 user stories och fyra missbruksberättelser med tillhörande issues (`#19`–`#44`), samt utkast till domänmodell, API-endpoints och behörighetsmatris. Jag gick igenom alla utkast och godkände dem efter att ha kontrollerat att de höll sig inom scope och följde min ID-struktur.

## 🎨 Design och prototyp (`docs/05-design/`)
Jag bestämde vilka vyer och flöden som behövdes utifrån mina use cases och roller. Jag tog också skärmdumpar i gråskala av prototypen till wireframes, samt skärmdumpar av vyerna i GitHub Project till `docs/board/`.

AI tog fram flödesskissen och kodade en enkel, statisk HTML-prototyp med påhittad testdata på GitHub Pages så att flödena gick att klicka igenom utan Figma. Varför HTML ersätter Figma står i [05-design](05-design/README.md#klickbar-prototyp). Jag granskade flödet och texterna i prototypen så att alla nio skärmar (`S-1`–`S-9`) stämde med mina user stories och roller.

---

# 🤖 AI-logg — Del B

## 🧱 Grund för backend, frontend och databas (#54)
Jag bestämde att databasen blir SQL Server i stället för PostgreSQL, eftersom SQL Server redan fanns på min dator, och att grunden ska följa den tekniska planen i `docs/06`.

AI satte upp projekten i `backend/` och `frontend/`, databasmodellen för återförsäljare, användare och motorer med samma påhittade testdata som i prototypen, inloggningen med JWT och de tre rollerna (US-4.1), tester för inloggningen och GitHub Actions. AI uppdaterade också `docs/06` och README med hur man startar allt.

## 💬 Kundens svar förs in (#59)
Kunden svarade på mina tio frågor 2026-12-07, efter inlämningen av Del A. Jag jämförde svaren med mina antaganden och bestämde vad som skulle ändras: statusen Pågår och mejlet om försenade råd tas bort, återrapporten får kundens tre utfall och tidsåtgång, och rådet får en typ så att träffsäkerheten kan mätas per typ.

AI hjälpte till att hitta alla ställen i dokumenten, prototypen och issues som påverkades, skrev om texterna och tog nya wireframes från prototypen. Jag granskade att varje ändring går att spåra till ett svar i `docs/02`.

## ⬆️ Uppgradering till .NET 10 (#61)
Del B kräver .NET 10. AI uppgraderade backend, tester och GitHub Actions från .NET 8, och lagade testerna som slutade fungera efter uppgraderingen. Jag granskade och mergade pull requesten när GitHub Actions var grönt.

## 📝 US-1.1 Skapa ett råd för en motor (#23)
AI byggde sökningen på serienummer, endpoint för att skapa ett råd, databastabellen med migrering, skärmen S-3 och tester för alla fyra acceptanskriterier och för att bara analytikern får skapa råd. Jag testade flödet i webbläsaren och kontrollerade det mot kriterierna i issue #23 innan jag mergade.

## 🧩 Resten av user stories (#64–#81)
Jag bestämde arbetssättet: en issue, en branch och en pull request per user story, och att varje pull request mergas när GitHub Actions är grönt.

AI byggde US-1.2 till US-1.5, US-2.1 till US-2.6, US-3.1 till US-3.4 och US-4.2. För varje story ingick endpoints, regler för validering och status, databasmigreringar, skärmen i frontend och integrationstester för acceptanskriterierna och missbruksberättelserna MB-1 till MB-4. AI kopplade varje pull request till sin issue och flyttade kortet på tavlan.

## 🚀 Driftsättning (#74, #75)
Läraren krävde att appen ska gå att nå på en publik adress och att README säger att den är driftsatt. Jag valde gratistjänster: Render för appen och Neon för PostgreSQL. Jag skapade databasen och lade in adressen till den och deploy hooken själv på Render och i GitHub, så att inga hemligheter passerade AI:n eller repot.

AI skrev Dockerfile, `docker-compose.yml`, `render.yaml`, stödet för både SQL Server och PostgreSQL med egna migreringar, steget i GitHub Actions som startar deploy när `main` är grön, och avsnittet om driftsättning och testkonton i README.

## 🐞 Fel som hittades efter driftsättningen (#85, #88, #89, #91, #93)
Teknikerlistan gav 500 i produktionen men inte i testerna, eftersom testerna kör mot en databas i minnet som inte översätter frågorna till SQL. AI hittade orsaken, lagade frågan och lade till ett röktest som startar containern mot PostgreSQL i GitHub Actions, så att samma typ av fel stoppas före deploy. AI lagade också demodatan, tabellerna på mobil och färgen för statusen Stängt, och tog bort överflödiga filer och varningar.

## 🎨 Utseende och användbarhet (#95–#113)
Jag bestämde att appen skulle se ut och kännas som en färdig produkt, utan Volvo Pentas logotyp eller färger och med texten om att projektet är fiktivt kvar. Jag valde vilka förbättringar som skulle göras och vilka som skulle hoppas över eftersom de inte behövdes för uppgiften.

AI tog fram ett designsystem och byggde om appskalet, inloggningen, datum på svenska, laddningsskelett, tidslinjen för händelser, bekräftelsedialog, meddelanden efter åtgärder, filterknappar och mobilvyn. AI kontrollerade alla skärmar med axe-core mot WCAG 2.1 AA, tog skärmdumpar i webbläsaren på dator och mobil efter varje ändring och lade in skärmdumpar i README.

## 🔐 Säkerhet (#101, #107, #109)
Jag bestämde att en ny tekniker ska byta det tillfälliga lösenordet vid första inloggningen. AI byggde spärren i servern, sidan för att byta lösenord och testerna. AI lade också till säkerhetsheaders och HSTS. Jag avstod från en spärr per IP-adress, eftersom den bakom Cloudflare och Render kan spärra många användare samtidigt.

AI skrev ett utkast till [07. Säkerhet](07-sakerhet.md) utifrån koden och testerna.

## 🧪 Demomiljön (#115)
Jag bestämde att demon inte ska visa något försenat råd, och att kylvätskerådet i stället ska ha en återrapport. AI upptäckte samtidigt att datumen i demodatan blev inaktuella med tiden, och lade till att demomiljön återställs varje gång servern startar. Testerna för försenade råd skapar nu sitt eget råd.

## 💭 Reflektionen
Jag skrev reflektionen själv. AI kontrollerade att påståendena stämmer med koden och med docs/02, och föreslog fyra meningar med motiveringar (mobilvyn, Docker, sessionStorage och ordningen i nästa version) som jag valde att lägga till.

## 🙋 Det jag gjorde själv i Del B
- Bestämde arbetssätt, ordning på storyn och vad som var med eller utanför scope.
- Valde och satte upp tjänsterna för driftsättning och hemligheterna.
- Gick igenom appen och bestämde vad som skulle ändras, till exempel det försenade rådet i demon.
- Skrev reflektionen.


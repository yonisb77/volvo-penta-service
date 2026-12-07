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

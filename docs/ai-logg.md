# AI-logg

Kort sammanfattning av hur jag använde AI som hjälpmedel under Del A, och vad jag själv styrde, granskade och ändrade.

## Uppsättning av GitHub & projektstruktur
- **Jag gjorde:** Bestämde upplägg utifrån uppgiftens krav, införde min egen ID-struktur (`F`, `S`, `EP`, `MV` samt `K1`/`K2` för acceptanskriterier), namngav mina epics, skrev sammanfattningen av arbetssättet i `README.md` och ställde in gruppering, sortering, datumfält i Roadmap och automatiseringar manuellt i GitHub Project.
- **AI användes till:** Att skapa mappstruktur, etiketter, milestones, uppgifts-issues (#1–#7) och mallar (PR-mall och issue-mallar) via GitHub API, samt uppdatera befintliga filer och issues med mina egna ID:n.
- **Vad jag ändrade:** Kortade ner AI:s första utkast till `README.md` till ett mer rakt format och anpassade missbruksmallen för 401/403/404.

## Företaget, kundanalys och kundfrågor (`docs/01-foretaget.md`, `docs/02-kundfragor.md`)
- **Jag gjorde:** Analyserade caset och Volvo Penta, definierade intressenter, användarroller/personas, problemformulering och scope, samt formulerade mina tio kundfrågor och egna antaganden (`F-1`–`F-10`).
- **AI användes till:** Att söka fram och sammanfatta källor om Volvo Penta, språkgranska mina texter och faktagranska påståenden mot källunderlaget.
- **Vad jag ändrade:** Läste alla källor själv, bytte en tidningsartikel mot Volvo Pentas eget pressmeddelande, rättade källhänvisningen för Uptime Center och skrev om tre meningar där AI dragit för stora slutsatser (bl.a. gällde huvudkontoret hela koncernen och det saknades stöd för "färre" partner).

## Use cases, user stories och teknisk plan (`docs/03-use-cases.md`, `docs/04-user-stories.md`, `docs/06-teknisk-plan.md`)
- **Jag gjorde:** Satte ramarna utifrån caset och mina antaganden, verifierade spårbarheten mellan use cases, stories, behörighetsmatris och mätvärden, samt kontrollerade att Must-stories räcker för att lösa huvudproblemet på en vecka.
- **AI användes till:** Att ta fram utkast till sex use cases med Mermaid-diagram, fyra epics, 18 user stories och fyra missbruksberättelser med motsvarande GitHub-issues (#19–#44), samt utkast till domänmodell, API-endpoints och behörighetsmatris.
- **Vad jag granskade:** Gick igenom och godkände samtliga utkast efter att ha kontrollerat att de höll sig inom casets scope, stämde överens med mina antaganden och följde min ID-struktur fullt ut.

## Design och prototyp (`docs/05-design/`)
- **Jag gjorde:** Ritade en handritad skiss av huvudflödet och bestämde vilka vyer som behövdes utifrån mina use cases och roller, tog skärmdumpar i gråskala av prototypen till wireframes samt tog skärmdumpar av vyerna i GitHub Project till `docs/board/`.
- **AI användes till:** Att skapa den digitala flödesskissen och koda en enkel, statisk HTML-prototyp med påhittad testdata (publicerad via GitHub Pages) så att huvudflödena gick att klicka igenom utan Figma.
- **Vad jag granskade:** Gick igenom flödet och texterna i prototypen så att samtliga nio skärmar (`S-1`–`S-9`) matchade mina user stories och roller.

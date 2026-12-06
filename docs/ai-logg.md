# AI-logg

Vad jag använde AI till, och vad jag ändrade.

## Uppsättning av repot

- **AI gjorde:** skapade repot, mappstrukturen med tomma rubriker, etiketterna, de två milestones och GitHub Project med fälten Status, Priority, Size, Typ, Role och Iteration. Fältet heter "Typ" eftersom GitHub reserverar namnet "Type".
- **AI gjorde också:** de fyra vyerna i GitHub Project (Board, Per epic, Must med filtret `priority:Must`, och Roadmap), med namn, layout och synliga fält.
- **Jag gjorde:** gruppering och sortering per epic, datumfältet i Roadmap och automatiseringarna. De går inte att ställa in via GitHubs API.
- **AI gjorde också:** sju uppgifts-issues för Del A (#1–#7), en per dokument plus inlämningen, med checklistor från instruktionen och fälten ifyllda i GitHub Project.
- **AI gjorde också:** strukturen i README och issue-mallar för epic, user story, missbruksberättelse och task. Jag bad om en kortare och mer professionell README med egen form, och AI skrev om den. Beskrivningen av bakgrund och användare bygger på casets text.
- **Vid uppsättningen skrev AI inget innehåll** i analysen, kundfrågorna, use cases eller user stories.

## Företaget (docs/01)

- **AI gjorde:** hjälpte till att hitta och sammanfatta källor om Volvo Penta. Städade sedan min text: tog bort råd som inte hörde till dokumentet, numrerade källorna och samlade dem i en lista.
- **Jag gjorde:** läste källorna, kontrollerade påståendena och rättade källhänvisningen för Uptime Center till rätt artikel. Kontrollerade i PDF:en om Active Monitoring att återförsäljaren ska ge återkoppling på reparationsarbetet.
- **AI kontrollerade också:** varje mening mot källorna, och hittade Volvo Pentas eget pressmeddelande om återförsäljarnätet. Jag bytte en tidningsartikel mot pressmeddelandet, eftersom originalet är en bättre källa.
- **Resultatet av kontrollen:** Tre meningar sa mer än källan: huvudkontoret gällde koncernen och inte Volvo Penta, källorna säger inte att återförsäljarnätet fått "färre" partner, och "färre oplanerade stopp" står i [4] och [6], inte i [5]. Jag rättade dem.

## Arbetsflöde och mallar (#8)

- **AI gjorde:** PR-mallen, en beskrivning av arbetsflödet och id-systemet, id på kundfrågorna i docs/02, och en tydligare missbruksmall där nekande kan vara 401, 403 eller 404.
- **Jag gjorde:** bestämde vilka delar som behövdes och granskade resultatet.

## Egna id och egen struktur (#15)

- **Jag bestämde:** egna förkortningar för kundfrågor (F), skärmar (S), epics (EP) och mätvärden (MV), acceptanskriterier numrerade K1, K2 inom varje story, arbetssättet som ett kort avsnitt i README, och egna namn på epics.
- **AI gjorde:** ändringarna i filerna och i issues.

## Innehållet i Del A (#1–#7)

Kunden svarade inte på frågorna, och läraren sa att Del A ska lämnas in utan svaren. Jag bad då AI att göra resten av Del A.

- **AI gjorde:** intressenter, personas, problemet i en mening och scope i docs/01. Antaganden i stället för kundsvar i docs/02, med vad varje antagande påverkar. Sex use cases med diagram i docs/03. Fyra epics, 18 user stories och fyra missbruksberättelser i docs/04, och en issue för varje (#19–#44) med fälten ifyllda i GitHub Project och som sub-issue till sin epic. Domänmodell, statusflöde, arkitektur, API, behörighetsmatris och två mätvärden i docs/06.
- **AI gjorde också:** den klickbara prototypen som en HTML-sida med påhittad data, wireframes för nio skärmar som skärmdumpar av prototypen i gråskala, och en skiss av flödet mellan skärmarna i docs/05.
- **Antagandena** bygger på casets text och källorna i docs/01. De är markerade med kundfrågans id (F-1 till F-10), så att de går att stämma av med kunden före Del B.
- **Prototypen är inte gjord i Figma**, som uppgiften föreslår, utan som en HTML-sida som publiceras med GitHub Pages.
- **Jag gjorde:** skärmdumparna av vyerna i GitHub Project i docs/board, och granskningen av texterna innan inlämningen.

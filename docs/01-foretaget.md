# 01 Företaget

## Volvo Penta med egna ord

### Om företaget

Volvo Penta är ett av Volvokoncernens varumärken. Koncernens huvudkontor ligger i Göteborg. Koncernen gör bland annat kraftlösningar för marina och industriella tillämpningar. [1]

Volvo Penta vill att kunderna ska ha en långsiktig servicepartner som förstår deras bransch, inte bara en motorleverantör. De har därför förfinat sitt återförsäljarnät, med fokus på starkare och mer specialiserade partner. [2] [3]

### Om uppkopplade motorer

Volvo Pentas Uptime Center kan övervaka uppkopplade motorer på distans och med diagnostik upptäcka fel, risker och till exempel låga vätskenivåer. [4]

Fördelarna de själva lyfter fram är bland annat att fel upptäcks tidigt, att oplanerade stopp hålls till ett minimum och att drifttiden blir så lång som möjligt. [4] [6] Med uppkopplingen går det också att planera underhållet och förlänga motorns livslängd. [5]

I Volvo Pentas egen beskrivning av tjänsten Active Monitoring står det att återförsäljaren också ska ge återkoppling på reparationsarbetet. [6]

## Källor

1. Volvokoncernen, About us: https://www.volvogroup.com/en-en/about-us.html
2. Volvo Penta, Volvo Penta strengthens dealer and OEM partnerships (pressmeddelande, mars 2025): https://volvopenta.com/about-us/news-page/2025/mar/volvo-penta-strengthens-dealer-and-oem-partnerships
3. Power Progress, Volvo Penta strengthens dealer and OEM partnerships: https://www.powerprogress.com/news/volvo-penta-strengthens-dealer-oem-partnerships/8055064.article
4. Volvo Penta, How connected engines benefit port operations (2022): https://volvopenta.com/about-us/news-page/2022/may/how-connected-engines-benefit-port-operations
5. Volvo Penta, Connectivity: https://volvopenta.com/industrial/services-and-solutions/performance-and-uptime/connectivity
6. Volvo Penta, Maximize your uptime through Active Monitoring (PDF): https://www.volvopenta.com/-/media/volvopenta/industrial/connectivity/volvo-penta-maximize-your-uptime-through-active-monitoring.pdf

## Intressenter

| Intressent | Vad de vill | Påverkan på systemet |
|---|---|---|
| Analytiker på Volvo Penta | Få veta om råden följs och om de var rätt, för att bli bättre på att förutse fel | Hög. Skickar råden och är den som mest behöver återrapporten |
| Chef hos återförsäljare | Ha koll på vilka råd som kommit in och vem som gör vad, utan extra administration | Hög. Fördelar arbetet och ansvarar för att svaren kommer |
| Tekniker hos återförsäljare | Ha motorns uppgifter och rådet på ett ställe och kunna rapportera snabbt | Hög. Gör kontrollen och skriver återrapporten |
| Motorägare (till exempel hamnar, rederier och industrikunder) | Färre oplanerade stopp och längre drifttid | Indirekt. Använder inte systemet, men det är deras motorer och deras drifttid det gäller |
| Volvo Pentas ledning för eftermarknad och service | Att Active Monitoring håller vad det lovar och att återförsäljarnätet levererar | Medel. Beslutar om systemet och följer mätvärdena |
| Produktutveckling och kvalitet på Volvo Penta | Data om vilka fel som faktiskt uppstår | Låg. Kan få nytta av återrapporterna senare |
| IT och säkerhet på Volvo Penta | Att kund- och motordata skyddas och att bara rätt personer ser rätt data | Medel. Ställer krav på inloggning, behörigheter och drift |

## Personas

Personerna är påhittade.

### Analytiker

**Sara Lindqvist, 38 år, analytiker på Uptime Center i Göteborg**

Sara följer data från några hundra uppkopplade motorer i hamnar och industrier. När hon ser till exempel en temperatur som stiger eller en vätskenivå som sjunker skickar hon ett serviceråd till återförsäljaren. I dag går råden ut via mejl och telefon. Hon vet sällan om någon har gjort kontrollen, och om hon får svar står det oftast bara "åtgärdat".

- **Mål:** veta vad teknikern hittade, så att hon kan se om hennes bedömning var rätt.
- **Frustration:** måste jaga svar och kan inte visa hur träffsäkra råden är.
- **Teknikvana:** hög. Arbetar vid dator med flera skärmar.

### Chef hos återförsäljare

**Jonas Berg, 51 år, servicechef på den påhittade återförsäljaren Västkust Marin & Industri i Uddevalla**

Jonas leder sju tekniker som servar både båtmotorer och industrimotorer. Råden från Volvo Penta kommer till hans mejl blandat med allt annat. Han skickar dem vidare till en tekniker, men har ingen samlad bild av vad som är gjort.

- **Mål:** se direkt vilka råd som väntar och vem som har dem, och kunna visa Volvo Penta att verkstaden levererar.
- **Frustration:** råd som blir liggande när en tekniker är sjuk eller borta, och råd som gäller motorer som de inte ens ansvarar för.
- **Teknikvana:** medel. Använder dator på kontoret och mobilen ute i verkstaden.

### Tekniker

**Amir Haddad, 29 år, servicetekniker hos samma återförsäljare**

Amir är ute hos kunder större delen av dagen. Han får uppdrag från Jonas muntligt eller via sms och behöver ofta ringa in för att få serienummer, drifttimmar eller vad analytikern faktiskt såg. Att skriva rapporter är det han tycker minst om i jobbet.

- **Mål:** ha allt om motorn och rådet i mobilen och kunna rapportera på några minuter.
- **Frustration:** dubbelarbete och formulär med fält som inte rör honom.
- **Teknikvana:** medel. Använder mest mobilen, ofta med smutsiga händer och dålig täckning.

## Problemet i en mening

Analytikerna skickar serviceråd till återförsäljarna men får sällan veta om rådet följdes och vad teknikern hittade, så de kan inte se om råden var rätt och kan inte bli bättre på att förutse fel.

## Scope

Gränserna nedan bygger på casets text och kundens svar i [02](02-kundfragor.md). Svaren kom 2026-12-07. Följdfrågan om vad som inte ska vara med fick inget svar, så listan Inte med är fortfarande ett antagande.

### Med

- Analytikern skickar ett råd om en motor till den återförsäljare som ansvarar för den, med brådska och svarsdatum.
- Chefen hos återförsäljaren ser nya råd, tilldelar dem till tekniker och kan avvisa råd som hamnat fel.
- Teknikern ser motorns uppgifter och rådet, och skickar en återrapport med utfall, vad som gjordes och hur lång tid det tog.
- Analytikern följer varje råds status, läser återrapporten, bedömer om rådet var rätt och ser träffsäkerheten per typ av råd.
- Försenade råd markeras tydligt för analytikern och chefen.
- Tidigare råd och svar för samma motor syns när ett råd skapas eller öppnas.
- Inloggning med tre roller, där varje roll bara ser sin egen data. Chefen hanterar konton för sina tekniker.

### Inte med

- Automatisk hämtning av data från uppkopplade motorer. Motorer och återförsäljare läggs in som grunddata.
- Att systemet själv upptäcker fel. Det är analytikern som bedömer motordata och skriver rådet.
- Bokning av verkstadstid, reservdelar, fakturor och garantiärenden.
- Inloggning för motorägare.
- Foton och bilagor i återrapporten (US-3.5, Won't i den här versionen).
- Inloggning via Volvos befintliga konton (single sign-on).
- Andra språk än svenska.
- En egen mobilapp. Webbsidan ska fungera i mobilen.

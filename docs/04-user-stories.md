# 04 User stories

Prioritet enligt MoSCoW: Must, Should, Could, Won't. Must är det som behövs för att kedjan från råd till återrapport ska fungera (F-8). Kunden bekräftade i svaret på F-8 att det viktigaste är att få tillbaka utfallet (se [02](02-kundfragor.md)).

Varje story, epic och missbruksberättelse är en issue i [GitHub Project](https://github.com/users/yonisb77/projects/3). Storyn är en sub-issue till sin epic, och acceptanskriterierna är en checklista i issuen.

## Översikt

| Epic | Must | Should | Could | Won't |
|---|---|---|---|---|
| EP-1 Skicka råd | US-1.1, US-1.2, US-1.4 | US-1.3, US-1.5 | – | – |
| EP-2 Fördela och utföra | US-2.1, US-2.2, US-2.4, US-2.5 | US-2.3, US-2.6 | – | – |
| EP-3 Återrapport och lärande | US-3.1, US-3.2 | US-3.3 | US-3.4 | US-3.5 |
| EP-4 Konton och åtkomst | US-4.1 | US-4.2 | – | – |

## EP-1 Skicka råd

Analytikern kan skicka ett serviceråd om en motor till rätt återförsäljare och följa vad som händer med det.

Use cases: UC-1, UC-5. Issue: [#19](https://github.com/yonisb77/volvo-penta-service/issues/19).

### US-1.1 Skapa ett råd för en motor

**Prioritet:** Must · **Storlek:** M · **Use case:** UC-1 · **Skärm:** S-3 · **Kundfråga:** F-2, F-3, F-9 · **Issue:** [#23](https://github.com/yonisb77/volvo-penta-service/issues/23)

Som analytiker vill jag skapa ett serviceråd för en motor genom att söka på serienumret, så att rådet går till den återförsäljare som ansvarar för motorn.

- **K1** Givet att jag är inloggad som analytiker, när jag söker på ett serienummer som finns, så visas motorns modell, drifttimmar och ansvarig återförsäljare.
- **K2** Givet att motorn är vald, när jag väljer typ av råd, fyller i rubrik, beskrivning och rekommenderad kontroll och skickar, så får rådet status Skickat och syns i återförsäljarens inkorg.
- **K3** Givet att ett obligatoriskt fält saknas, när jag skickar, så sparas inget och fältet markeras.
- **K4** Givet ett serienummer som inte finns, när jag söker, så visas "Ingen motor hittades" och rådet går inte att skicka.

### US-1.2 Brådska och svarsdatum

**Prioritet:** Must · **Storlek:** S · **Use case:** UC-1 · **Skärm:** S-3 · **Kundfråga:** F-6 · **Issue:** [#24](https://github.com/yonisb77/volvo-penta-service/issues/24)

Som analytiker vill jag ange hur bråttom ett råd är och när svaret senast ska komma, så att återförsäljaren vet vad som ska göras först.

- **K1** Givet att jag skapar ett råd, när jag väljer brådska Hög, Normal eller Låg, så föreslås ett svarsdatum (2, 10 eller 30 dagar fram) som jag kan ändra.
- **K2** Givet ett svarsdatum som redan har passerat, när jag skickar, så nekas det med ett felmeddelande.

### US-1.3 Tidigare råd för samma motor

**Prioritet:** Should · **Storlek:** S · **Use case:** UC-1 · **Skärm:** S-3 · **Kundfråga:** F-10 · **Issue:** [#25](https://github.com/yonisb77/volvo-penta-service/issues/25)

Som analytiker vill jag se tidigare råd och återrapporter för motorn när jag skapar eller öppnar ett råd, så att jag inte skickar samma råd igen utan att veta vad som hittades förra gången.

- **K1** Givet att motorn har tidigare råd, när jag väljer motorn eller öppnar ett råd för den, så visas de med datum, status och utfall.
- **K2** Givet att motorn saknar tidigare råd, när jag väljer den, så visas "Inga tidigare råd".

### US-1.4 Lista över skickade råd

**Prioritet:** Must · **Storlek:** M · **Use case:** UC-4 · **Skärm:** S-2 · **Kundfråga:** F-4 · **Issue:** [#26](https://github.com/yonisb77/volvo-penta-service/issues/26)

Som analytiker vill jag se alla råd jag har skickat och var de står, så att jag vet vilka som väntar på svar.

- **K1** Givet att jag har skickat råd, när jag öppnar rådslistan, så visas varje råd med motor, typ av råd, återförsäljare, brådska, svarsdatum och status.
- **K2** Givet rådslistan, när jag filtrerar på status eller återförsäljare, så visas bara de råd som matchar.
- **K3** Givet ett råd vars svarsdatum har passerat utan återrapport, när listan visas, så är rådet markerat Försenat.

### US-1.5 Skicka om ett avvisat råd

**Prioritet:** Should · **Storlek:** S · **Use case:** UC-5 · **Skärm:** S-4 · **Kundfråga:** F-3 · **Issue:** [#27](https://github.com/yonisb77/volvo-penta-service/issues/27)

Som analytiker vill jag skicka om ett råd som en återförsäljare har avvisat, så att det når den som faktiskt ansvarar för motorn.

- **K1** Givet att en chef har avvisat ett råd, när jag öppnar rådet, så ser jag orsaken till att det avvisades.
- **K2** Givet ett avvisat råd, när jag väljer en annan återförsäljare och skickar om, så får rådet status Skickat hos den nya återförsäljaren och den första ser det inte längre.

## EP-2 Fördela och utföra

Chefen hos återförsäljaren fördelar råden till tekniker, och teknikern har det som behövs för att göra kontrollen.

Use cases: UC-2, UC-3, UC-5. Issue: [#20](https://github.com/yonisb77/volvo-penta-service/issues/20).

### US-2.1 Inkorg för nya råd

**Prioritet:** Must · **Storlek:** M · **Use case:** UC-2 · **Skärm:** S-5 · **Kundfråga:** F-1 · **Issue:** [#28](https://github.com/yonisb77/volvo-penta-service/issues/28)

Som chef hos en återförsäljare vill jag se nya råd för våra motorer på ett ställe, så att inget råd blir liggande.

- **K1** Givet att jag är chef, när jag öppnar inkorgen, så ser jag råden till min återförsäljare som inte är tilldelade, sorterade på svarsdatum.
- **K2** Givet ett råd till en annan återförsäljare, när jag öppnar inkorgen, så syns det inte.

### US-2.2 Tilldela ett råd till en tekniker

**Prioritet:** Must · **Storlek:** S · **Use case:** UC-2 · **Skärm:** S-6 · **Kundfråga:** F-1 · **Issue:** [#29](https://github.com/yonisb77/volvo-penta-service/issues/29)

Som chef hos en återförsäljare vill jag tilldela ett råd till en av mina tekniker, så att det är tydligt vem som gör kontrollen.

- **K1** Givet ett otilldelat råd, när jag väljer en tekniker och sparar, så får rådet status Tilldelat och syns i teknikerns lista.
- **K2** Givet listan med tekniker, när jag tilldelar, så kan jag bara välja aktiva tekniker hos min egen återförsäljare.
- **K3** Givet ett tilldelat råd, när jag väljer en annan tekniker, så flyttas rådet och den första teknikern ser det inte längre.

### US-2.3 Avvisa ett råd som hamnat fel

**Prioritet:** Should · **Storlek:** S · **Use case:** UC-5 · **Skärm:** S-6 · **Kundfråga:** F-3 · **Issue:** [#30](https://github.com/yonisb77/volvo-penta-service/issues/30)

Som chef hos en återförsäljare vill jag avvisa ett råd för en motor som vi inte ansvarar för, så att analytikern kan skicka det rätt.

- **K1** Givet ett råd i inkorgen, när jag avvisar det och skriver en orsak, så får rådet status Avvisat och analytikern ser orsaken.
- **K2** Givet att orsaken är tom, när jag avvisar, så nekas det.

### US-2.4 Mina uppdrag

**Prioritet:** Must · **Storlek:** S · **Use case:** UC-3 · **Skärm:** S-7 · **Kundfråga:** F-1 · **Issue:** [#31](https://github.com/yonisb77/volvo-penta-service/issues/31)

Som tekniker vill jag se de råd som är tilldelade mig, så att jag vet vilka kontroller jag ska göra.

- **K1** Givet att jag är tekniker, när jag öppnar Mina uppdrag, så ser jag bara råd som är tilldelade mig.
- **K2** Givet ett råd vars svarsdatum har passerat, när listan visas, så är rådet markerat Försenat.

### US-2.5 Motordata och rådet på ett ställe

**Prioritet:** Must · **Storlek:** S · **Use case:** UC-3 · **Skärm:** S-8 · **Kundfråga:** F-2, F-10 · **Issue:** [#32](https://github.com/yonisb77/volvo-penta-service/issues/32)

Som tekniker vill jag se motorns uppgifter och analytikerns råd när jag öppnar ett uppdrag, så att jag kan göra kontrollen utan att leta i andra system.

- **K1** Givet ett råd som är tilldelat mig, när jag öppnar det, så ser jag serienummer, modell, drifttimmar, plats, analytikerns beskrivning och rekommenderad kontroll.
- **K2** Givet att motorn har tidigare råd, när jag öppnar ett råd som är tilldelat mig, så ser jag de tidigare råden med datum och utfall.

### US-2.6 Försenade råd syns först

**Prioritet:** Should · **Storlek:** S · **Use case:** UC-2 · **Skärm:** S-5 · **Kundfråga:** F-6 · **Issue:** [#33](https://github.com/yonisb77/volvo-penta-service/issues/33)

Som chef hos en återförsäljare vill jag se vilka råd som har passerat svarsdatum, så att jag kan ta tag i dem innan analytikern behöver fråga.

- **K1** Givet råd hos min återförsäljare vars svarsdatum har passerat, när jag öppnar inkorgen, så visas de först och markerade Försenat.
- **K2** Givet att det finns försenade råd hos min återförsäljare, när jag öppnar inkorgen, så visas hur många de är överst på sidan.

## EP-3 Återrapport och lärande

Teknikern rapporterar vad kontrollen visade, och analytikern bedömer om rådet var rätt.

Use cases: UC-3, UC-4. Issue: [#21](https://github.com/yonisb77/volvo-penta-service/issues/21).

### US-3.1 Skicka återrapport

**Prioritet:** Must · **Storlek:** M · **Use case:** UC-3 · **Skärm:** S-8 · **Kundfråga:** F-5 · **Issue:** [#34](https://github.com/yonisb77/volvo-penta-service/issues/34)

Som tekniker vill jag rapportera utfallet av kontrollen, så att analytikern får veta vad som hände med rådet.

- **K1** Givet ett råd med status Tilldelat, när jag väljer utfall (Fel bekräftat, Inget fel hittat eller Kunde inte utföra), fyller i vad jag gjorde och hur lång tid det tog och skickar, så får rådet status Rapporterat.
- **K2** Givet att ett obligatoriskt fält saknas, när jag skickar, så sparas inget och fältet markeras.
- **K3** Givet en skickad återrapport, när jag öppnar rådet igen, så kan jag läsa rapporten men inte ändra den.

### US-3.2 Läsa återrapporten

**Prioritet:** Must · **Storlek:** S · **Use case:** UC-4 · **Skärm:** S-4 · **Kundfråga:** F-5 · **Issue:** [#35](https://github.com/yonisb77/volvo-penta-service/issues/35)

Som analytiker vill jag läsa teknikerns återrapport, så att jag vet vad som hittades och vad som gjordes.

- **K1** Givet ett rapporterat råd, när jag öppnar det, så ser jag utfallet, vad som gjordes, tidsåtgången, vem som skrev rapporten och när.
- **K2** Givet att en tekniker skickar en återrapport, när jag öppnar rådslistan, så har rådet status Rapporterat.

### US-3.3 Bedöma om rådet var rätt

**Prioritet:** Should · **Storlek:** S · **Use case:** UC-4 · **Skärm:** S-4 · **Kundfråga:** F-5 · **Issue:** [#36](https://github.com/yonisb77/volvo-penta-service/issues/36)

Som analytiker vill jag bedöma om rådet var rätt utifrån återrapporten, så att vi kan räkna ut hur träffsäkra råden är.

- **K1** Givet ett rapporterat råd, när jag bedömer det som Rätt, Delvis rätt eller Fel och skriver en kommentar, så får rådet status Stängt.
- **K2** Givet ett råd som inte har någon återrapport, när jag försöker bedöma det, så går det inte.

### US-3.4 Svarsgrad och träffsäkerhet

**Prioritet:** Could · **Storlek:** M · **Use case:** UC-4 · **Skärm:** S-2 · **Kundfråga:** F-9 · **Issue:** [#37](https://github.com/yonisb77/volvo-penta-service/issues/37)

Som analytiker vill jag se hur stor andel av råden som får svar i tid och hur träffsäkra råden är per typ av råd, så att jag kan visa om arbetssättet fungerar.

- **K1** Givet råd från de senaste 90 dagarna, när jag öppnar rådslistan, så visas andelen som fick återrapport inom svarsdatum och, för varje typ av råd, andelen rapporterade råd med utfallet Fel bekräftat.

### US-3.5 Foton i återrapporten

**Prioritet:** Won't · **Storlek:** M · **Use case:** UC-3 · **Skärm:** S-8 · **Kundfråga:** F-8 · **Issue:** [#38](https://github.com/yonisb77/volvo-penta-service/issues/38)

Som tekniker vill jag bifoga foton i återrapporten, så att analytikern ser det jag såg.

- **K1** Givet en återrapport, när jag bifogar ett foto, så sparas det med rapporten och analytikern kan öppna det.

## EP-4 Konton och åtkomst

Varje användare loggar in och ser bara de råd och den motordata som hör till rollen och återförsäljaren.

Use cases: UC-6. Issue: [#22](https://github.com/yonisb77/volvo-penta-service/issues/22).

### US-4.1 Logga in och se bara min data

**Prioritet:** Must · **Storlek:** M · **Use case:** UC-6 · **Skärm:** S-1 · **Kundfråga:** F-1 · **Issue:** [#39](https://github.com/yonisb77/volvo-penta-service/issues/39)

Som användare vill jag logga in och bara se det som hör till min roll och min återförsäljare, så att kunddata inte sprids.

- **K1** Givet ett giltigt konto, när jag loggar in, så kommer jag till startsidan för min roll.
- **K2** Givet fel e-post eller lösenord, när jag loggar in, så visas "Fel e-post eller lösenord" utan att det framgår vilket som var fel.
- **K3** Givet att jag inte är inloggad, när jag öppnar en sida i systemet, så skickas jag till inloggningen.

### US-4.2 Chefen hanterar teknikernas konton

**Prioritet:** Should · **Storlek:** S · **Use case:** UC-6 · **Skärm:** S-9 · **Kundfråga:** F-1 · **Issue:** [#40](https://github.com/yonisb77/volvo-penta-service/issues/40)

Som chef hos en återförsäljare vill jag lägga till och inaktivera konton för mina tekniker, så att bara de som arbetar hos oss kan se våra råd.

- **K1** Givet att jag är chef, när jag lägger till en tekniker med namn och e-post, så får teknikern ett konto kopplat till min återförsäljare.
- **K2** Givet en tekniker som har slutat, när jag inaktiverar kontot, så kan teknikern inte logga in och kan inte väljas vid tilldelning.

## Missbruksberättelser

Det som ska nekas. 401 betyder inte inloggad, 403 att rollen inte får, och 404 att datan tillhör någon annan; då ska svaret inte avslöja att den finns. Alla har etiketten `security` och är sub-issues till EP-4.

### MB-1 Tekniker öppnar en kollegas uppdrag

**Use case:** UC-3 · **Rad i behörighetsmatrisen:** Läsa ett råd och motorns data · **Issue:** [#41](https://github.com/yonisb77/volvo-penta-service/issues/41)

Som tekniker vill jag öppna ett råd som är tilldelat någon annan genom att ändra id:t i adressen, så att jag ser vad andra arbetar med.

- **K1** Givet att jag är inloggad som tekniker, när jag hämtar ett råd som är tilldelat en annan tekniker (GET /api/advice/{id}), så nekas det: svaret är 404 och visar ingen data.
- **K2** Givet att jag är inloggad som tekniker, när jag hämtar ett råd hos en annan återförsäljare, så nekas det: svaret är 404 och visar ingen data.

### MB-2 Chef ser en annan återförsäljares råd

**Use case:** UC-2 · **Rad i behörighetsmatrisen:** Läsa ett råd och motorns data · **Issue:** [#42](https://github.com/yonisb77/volvo-penta-service/issues/42)

Som chef hos en återförsäljare vill jag se råd och motordata hos en annan återförsäljare, så att jag kan ta över deras kunder.

- **K1** Givet att jag är chef hos återförsäljare A, när jag hämtar ett råd som tillhör återförsäljare B, så nekas det: svaret är 404 och visar ingen data.
- **K2** Givet att jag är chef hos återförsäljare A, när jag hämtar rådslistan med ett filter på återförsäljare B (GET /api/advice?dealerId=B), så innehåller svaret bara råd till A.
- **K3** Givet att jag är chef, när jag försöker tilldela ett råd till en tekniker hos en annan återförsäljare, så nekas det: svaret är 404 och ingenting ändras.

### MB-3 Tekniker ändrar rådet eller bedömningen

**Use case:** UC-4 · **Rad i behörighetsmatrisen:** Ändra ett råd; Bedöma ett råd · **Issue:** [#43](https://github.com/yonisb77/volvo-penta-service/issues/43)

Som tekniker vill jag ändra analytikerns råd eller själv sätta bedömningen Rätt, så att mitt arbete ser bättre ut.

- **K1** Givet att jag är inloggad som tekniker, när jag ändrar ett råd (PUT /api/advice/{id}), så nekas det: svaret är 403 och ingenting ändras.
- **K2** Givet att jag är inloggad som tekniker, när jag skickar en bedömning (POST /api/advice/{id}/assessment), så nekas det: svaret är 403 och ingen bedömning sparas.

### MB-4 Ändra en återrapport i efterhand

**Use case:** UC-3 · **Rad i behörighetsmatrisen:** Skicka återrapport · **Issue:** [#44](https://github.com/yonisb77/volvo-penta-service/issues/44)

Som tekniker vill jag ändra en återrapport efter att den är skickad, så att ett fel jag missade inte syns.

- **K1** Givet ett råd med en skickad återrapport, när jag skickar en ny rapport för samma råd (POST /api/advice/{id}/report), så nekas det: svaret är 403 och den första rapporten är oförändrad.
- **K2** Givet att jag inte är inloggad, när jag anropar något API utom inloggningen, så nekas det: svaret är 401 och visar ingen data.

## Spårbarhet

| Story | Use case | Vy i prototypen | Kundfråga | Issue |
|---|---|---|---|---|
| US-1.1 Skapa ett råd för en motor | UC-1 | S-3 Nytt råd | F-2, F-3, F-9 | [#23](https://github.com/yonisb77/volvo-penta-service/issues/23) |
| US-1.2 Brådska och svarsdatum | UC-1 | S-3 Nytt råd | F-6 | [#24](https://github.com/yonisb77/volvo-penta-service/issues/24) |
| US-1.3 Tidigare råd för samma motor | UC-1 | S-3 Nytt råd | F-10 | [#25](https://github.com/yonisb77/volvo-penta-service/issues/25) |
| US-1.4 Lista över skickade råd | UC-4 | S-2 Rådslista | F-4 | [#26](https://github.com/yonisb77/volvo-penta-service/issues/26) |
| US-1.5 Skicka om ett avvisat råd | UC-5 | S-4 Rådsdetalj och bedömning | F-3 | [#27](https://github.com/yonisb77/volvo-penta-service/issues/27) |
| US-2.1 Inkorg för nya råd | UC-2 | S-5 Inkorg | F-1 | [#28](https://github.com/yonisb77/volvo-penta-service/issues/28) |
| US-2.2 Tilldela ett råd till en tekniker | UC-2 | S-6 Fördela råd | F-1 | [#29](https://github.com/yonisb77/volvo-penta-service/issues/29) |
| US-2.3 Avvisa ett råd som hamnat fel | UC-5 | S-6 Fördela råd | F-3 | [#30](https://github.com/yonisb77/volvo-penta-service/issues/30) |
| US-2.4 Mina uppdrag | UC-3 | S-7 Mina uppdrag | F-1 | [#31](https://github.com/yonisb77/volvo-penta-service/issues/31) |
| US-2.5 Motordata och rådet på ett ställe | UC-3 | S-8 Uppdrag och återrapport | F-2, F-10 | [#32](https://github.com/yonisb77/volvo-penta-service/issues/32) |
| US-2.6 Försenade råd syns först | UC-2 | S-5 Inkorg | F-6 | [#33](https://github.com/yonisb77/volvo-penta-service/issues/33) |
| US-3.1 Skicka återrapport | UC-3 | S-8 Uppdrag och återrapport | F-5 | [#34](https://github.com/yonisb77/volvo-penta-service/issues/34) |
| US-3.2 Läsa återrapporten | UC-4 | S-4 Rådsdetalj och bedömning | F-5 | [#35](https://github.com/yonisb77/volvo-penta-service/issues/35) |
| US-3.3 Bedöma om rådet var rätt | UC-4 | S-4 Rådsdetalj och bedömning | F-5 | [#36](https://github.com/yonisb77/volvo-penta-service/issues/36) |
| US-3.4 Svarsgrad och träffsäkerhet | UC-4 | S-2 Rådslista | F-9 | [#37](https://github.com/yonisb77/volvo-penta-service/issues/37) |
| US-3.5 Foton i återrapporten | UC-3 | S-8 Uppdrag och återrapport | F-8 | [#38](https://github.com/yonisb77/volvo-penta-service/issues/38) |
| US-4.1 Logga in och se bara min data | UC-6 | S-1 Inloggning | F-1 | [#39](https://github.com/yonisb77/volvo-penta-service/issues/39) |
| US-4.2 Chefen hanterar teknikernas konton | UC-6 | S-9 Tekniker | F-1 | [#40](https://github.com/yonisb77/volvo-penta-service/issues/40) |
| MB-1 Tekniker öppnar en kollegas uppdrag | UC-3 | – | F-1, F-7 | [#41](https://github.com/yonisb77/volvo-penta-service/issues/41) |
| MB-2 Chef ser en annan återförsäljares råd | UC-2 | – | F-1, F-7 | [#42](https://github.com/yonisb77/volvo-penta-service/issues/42) |
| MB-3 Tekniker ändrar rådet eller bedömningen | UC-4 | – | F-1, F-7 | [#43](https://github.com/yonisb77/volvo-penta-service/issues/43) |
| MB-4 Ändra en återrapport i efterhand | UC-3 | – | F-1, F-7 | [#44](https://github.com/yonisb77/volvo-penta-service/issues/44) |

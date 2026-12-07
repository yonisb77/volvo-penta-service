# 03 Use cases

Där ett flöde bygger på kundens svar står kundfrågans id. Svaren och vad de ändrade finns i [02](02-kundfragor.md).

## Aktörer

| Aktör | Beskrivning |
|---|---|
| Analytiker | Arbetar på Volvo Pentas Uptime Center, skickar råd och följer upp dem |
| Chef hos återförsäljare | Tar emot råd till sin återförsäljare och fördelar dem till tekniker |
| Tekniker | Gör kontrollen på motorn och skriver återrapporten |
| Systemet (klocka) | Markerar råd som försenade när svarsdatumet har passerat utan återrapport |

## Use case-diagram

```mermaid
flowchart LR
    A([Analytiker])
    C([Chef hos återförsäljare])
    T([Tekniker])
    K([Systemet, klocka])

    subgraph S[Serviceråd]
        UC1[UC-1 Skicka serviceråd]
        UC2[UC-2 Fördela råd till tekniker]
        UC3[UC-3 Utföra kontroll och rapportera]
        UC4[UC-4 Följa upp och bedöma råd]
        UC5[UC-5 Hantera råd som hamnat fel]
        UC6[UC-6 Logga in och hantera konton]
    end

    A --- UC1
    A --- UC4
    A --- UC5
    C --- UC2
    C --- UC5
    T --- UC3
    A --- UC6
    C --- UC6
    T --- UC6
    K --- UC2
    K --- UC4
```

Alla use cases utom UC-6 kräver att användaren är inloggad (UC-6).

## UC-1 Skicka serviceråd

- **Aktör:** Analytiker
- **Mål:** att rätt återförsäljare får veta vad som behöver kontrolleras på en motor, och hur bråttom det är.
- **Förvillkor:** Analytikern är inloggad. Motorn finns i systemet och är kopplad till en återförsäljare (F-3).
- **Huvudflöde:**
  1. Analytikern väljer Nytt råd.
  2. Analytikern söker på motorns serienummer.
  3. Systemet visar motorns modell, drifttimmar, plats och ansvarig återförsäljare, och tidigare råd för motorn (F-10).
  4. Analytikern väljer typ av råd och skriver rubrik, vad som setts i motordata och vilken kontroll som rekommenderas (F-9).
  5. Analytikern väljer brådska. Systemet föreslår ett svarsdatum utifrån brådskan (F-6).
  6. Analytikern skickar rådet.
  7. Systemet sparar rådet med status Skickat och visar det i återförsäljarens inkorg.
- **Alternativa flöden:**
  - 3a. Motorn har tidigare råd med återrapporter. Analytikern läser dem och kan avbryta om det nya rådet redan är åtgärdat.
  - 5a. Analytikern ändrar det föreslagna svarsdatumet till ett annat datum.
  - 6a. Analytikern avbryter. Inget sparas.
- **Felflöden:**
  - 2a. Serienumret finns inte. Systemet visar "Ingen motor hittades" och rådet går inte att skicka.
  - 2b. Motorn saknar ansvarig återförsäljare. Systemet visar det och rådet går inte att skicka förrän kopplingen finns.
  - 6b. Ett obligatoriskt fält saknas eller svarsdatumet har redan passerat. Systemet markerar fältet och sparar inget.
- **Slutvillkor:** Rådet har status Skickat och syns för chefen hos rätt återförsäljare.
- **User stories:** US-1.1, US-1.2, US-1.3

## UC-2 Fördela råd till tekniker

- **Aktör:** Chef hos återförsäljare. Systemet (klocka) i alternativt flöde 1b.
- **Mål:** att varje råd har en tekniker som ansvarar för kontrollen.
- **Förvillkor:** Chefen är inloggad. Det finns råd till chefens återförsäljare med status Skickat.
- **Huvudflöde:**
  1. Chefen öppnar inkorgen.
  2. Systemet visar otilldelade råd till chefens återförsäljare, sorterade på svarsdatum.
  3. Chefen öppnar ett råd och läser det.
  4. Chefen väljer en tekniker bland återförsäljarens aktiva tekniker.
  5. Systemet sparar tilldelningen, ger rådet status Tilldelat och visar det i teknikerns lista.
- **Alternativa flöden:**
  - 1a. Det finns inga nya råd. Systemet visar "Inga nya råd".
  - 1b. Ett råd har passerat svarsdatum utan återrapport. Systemet visar det först och tydligt markerat Försenat (F-6).
  - 4a. Rådet är redan tilldelat. Chefen väljer en annan tekniker. Systemet flyttar rådet, och den första teknikern ser det inte längre.
  - 3a. Rådet gäller en motor som återförsäljaren inte ansvarar för. Fortsätter i UC-5.
- **Felflöden:**
  - 4b. Det finns inga aktiva tekniker. Systemet visar det och hänvisar till kontohanteringen (UC-6).
  - 5a. Någon annan har redan ändrat rådet (till exempel en annan chef hos samma återförsäljare). Systemet visar rådets nya läge och sparar inte.
- **Slutvillkor:** Rådet har status Tilldelat och en ansvarig tekniker.
- **User stories:** US-2.1, US-2.2, US-2.6

## UC-3 Utföra kontroll och rapportera

- **Aktör:** Tekniker
- **Mål:** att analytikern får veta vad kontrollen visade.
- **Förvillkor:** Teknikern är inloggad. Rådet är tilldelat teknikern.
- **Huvudflöde:**
  1. Teknikern öppnar Mina uppdrag.
  2. Systemet visar råden som är tilldelade teknikern.
  3. Teknikern öppnar ett råd.
  4. Systemet visar motorns uppgifter, analytikerns beskrivning, rekommenderad kontroll och tidigare råd för motorn (F-2, F-10).
  5. Teknikern gör kontrollen på plats.
  6. Teknikern väljer utfall (Fel bekräftat, Inget fel hittat eller Kunde inte utföra) och fyller i vad som gjordes och hur lång tid det tog (F-5).
  7. Teknikern skickar återrapporten.
  8. Systemet sparar rapporten, låser den och ger rådet status Rapporterat (F-4).
- **Alternativa flöden:**
  - 5a. Teknikern kan inte göra kontrollen (till exempel för att motorn inte är tillgänglig). Teknikern väljer utfallet Kunde inte utföra och skriver varför (F-7).
  - 6a. Teknikern hittade inget fel. Teknikern väljer utfallet Inget fel hittat och skriver vad som kontrollerades.
- **Felflöden:**
  - 3a. Rådet har flyttats till en annan tekniker. Systemet visar att rådet inte finns (404) och tar bort det ur listan.
  - 7a. Ett obligatoriskt fält saknas. Systemet markerar fältet och sparar inget.
  - 7b. Uppkopplingen bryts när teknikern skickar. Systemet visar att rapporten inte är skickad och behåller det som är ifyllt så att teknikern kan försöka igen.
  - 7c. Det finns redan en återrapport. Systemet nekar och visar den befintliga rapporten.
- **Slutvillkor:** Rådet har status Rapporterat och en låst återrapport.
- **User stories:** US-2.4, US-2.5, US-3.1

## UC-4 Följa upp och bedöma råd

- **Aktör:** Analytiker. Systemet (klocka) i alternativt flöde 2a.
- **Mål:** att analytikern vet vad som hände med varje råd och om rådet var rätt.
- **Förvillkor:** Analytikern är inloggad och har skickat minst ett råd.
- **Huvudflöde:**
  1. Analytikern öppnar rådslistan.
  2. Systemet visar råden med motor, typ av råd, återförsäljare, brådska, svarsdatum och status (F-4).
  3. Analytikern filtrerar på status Rapporterat.
  4. Analytikern öppnar ett råd och läser återrapporten och tidigare råd för motorn (F-10).
  5. Analytikern bedömer rådet som Rätt, Delvis rätt eller Fel och skriver en kommentar (F-5).
  6. Systemet sparar bedömningen och ger rådet status Stängt.
- **Alternativa flöden:**
  - 2a. Ett råd har passerat svarsdatum utan återrapport. Systemet markerar det tydligt Försenat (F-6).
  - 2b. Analytikern ser svarsgrad och träffsäkerhet per typ av råd för de senaste 90 dagarna (F-9).
  - 4b. Utfallet är Kunde inte utföra. Rådet räknas inte som åtgärdat. Analytikern bedömer det och kan skicka ett nytt råd för motorn (F-7).
  - 4a. Rådet har inte fått någon återrapport än. Analytikern ser status och vem som har rådet, men kan inte bedöma.
- **Felflöden:**
  - 5a. Kommentaren saknas när bedömningen är Delvis rätt eller Fel. Systemet markerar fältet och sparar inget.
  - 5b. Rådet saknar återrapport. Systemet nekar bedömningen.
- **Slutvillkor:** Rådet har status Stängt och en bedömning.
- **User stories:** US-1.4, US-3.2, US-3.3, US-3.4

## UC-5 Hantera råd som hamnat fel

- **Aktör:** Chef hos återförsäljare och analytiker
- **Mål:** att ett råd som gått till fel återförsäljare kommer till rätt (F-3).
- **Förvillkor:** Ett råd har status Skickat eller Tilldelat hos chefens återförsäljare.
- **Huvudflöde:**
  1. Chefen öppnar rådet och ser att motorn inte hör till återförsäljaren.
  2. Chefen väljer Avvisa och skriver en orsak, till exempel att motorn har sålts till en kund i en annan region.
  3. Systemet ger rådet status Avvisat. Rådet försvinner från återförsäljarens inkorg och från teknikerns lista.
  4. Analytikern ser rådet som Avvisat i rådslistan och läser orsaken.
  5. Analytikern väljer en annan återförsäljare och skickar om rådet.
  6. Systemet ger rådet status Skickat hos den nya återförsäljaren. Avvisningen sparas i rådets historik.
- **Alternativa flöden:**
  - 5a. Analytikern stänger rådet i stället, till exempel för att motorn inte längre används.
- **Felflöden:**
  - 2a. Orsaken är tom. Systemet nekar avvisningen.
  - 5b. Analytikern väljer samma återförsäljare som avvisade rådet. Systemet varnar och kräver en bekräftelse.
- **Slutvillkor:** Rådet ligger hos rätt återförsäljare, och historiken visar avvisningen.
- **User stories:** US-1.5, US-2.3

## UC-6 Logga in och hantera konton

- **Aktör:** Alla roller. Chef hos återförsäljare för kontohanteringen.
- **Mål:** att varje användare kommer åt sin egen data och ingen annans.
- **Förvillkor:** Användaren har ett konto. Volvo Pentas administratör har skapat konton för analytiker och chefer (antagande, se följdfrågorna i [02](02-kundfragor.md)).
- **Huvudflöde:**
  1. Användaren anger e-post och lösenord.
  2. Systemet kontrollerar uppgifterna och vilken roll och återförsäljare kontot har.
  3. Systemet visar startsidan för rollen: rådslistan för analytikern, inkorgen för chefen och Mina uppdrag för teknikern.
- **Alternativa flöden:**
  - 3a. Chefen öppnar Tekniker, lägger till en tekniker med namn och e-post, och systemet skapar ett konto kopplat till chefens återförsäljare.
  - 3b. Chefen inaktiverar en tekniker som slutat. Systemet hindrar inloggning, och råd som teknikern hade går tillbaka till inkorgen som otilldelade.
  - 3c. Användaren loggar ut, eller blir utloggad efter en tids inaktivitet.
- **Felflöden:**
  - 2a. Fel e-post eller lösenord. Systemet visar "Fel e-post eller lösenord" utan att säga vilket.
  - 2b. Kontot är inaktiverat. Systemet visar samma meddelande som i 2a.
  - 2c. För många misslyckade försök. Systemet spärrar inloggningen en stund.
- **Slutvillkor:** Användaren är inloggad och ser bara data för sin roll och återförsäljare.
- **User stories:** US-4.1, US-4.2

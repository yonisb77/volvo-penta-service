# 02 Kundfrågor

Frågorna ställdes på Learnpoint 2026-12-01. Kunden har inte svarat, och enligt läraren ska Del A lämnas in utan kundens svar. Varje fråga har därför ett antagande i stället för ett svar. Antagandena bygger på casets text, på Volvo Pentas egen beskrivning av tjänsten (se [01](01-foretaget.md)) och på hur liknande serviceflöden brukar fungera. De ska stämmas av med kunden innan bygget i Del B.

## Frågorna och antagandena

| Id | Fråga | Kundens svar | Antagande | Vad antagandet påverkar |
|---|---|---|---|---|
| F-1 | Vilka råd ska en tekniker, en återförsäljarchef och en analytiker ha tillgång till, och vem får ändra i dem? | Inget svar | Analytikern ser alla råd. Chefen ser bara råd till sin egen återförsäljare. Teknikern ser bara råd som är tilldelade just den teknikern. Bara analytikern får ändra rådets innehåll. Chefen ändrar bara vem som har rådet, och teknikern skriver bara återrapporten. | Behörighetsmatrisen i [06](06-teknisk-plan.md), US-2.1, US-2.2, US-2.4, US-4.1 och MB-1 till MB-3 |
| F-2 | Vilka uppgifter om motorn behöver teknikern ha för att kunna göra kontrollen? | Inget svar | Serienummer, modell, användning (marin eller industri), drifttimmar, plats och kundens namn, plus analytikerns beskrivning av vad som setts och vilken kontroll som rekommenderas. | Motorn i domänmodellen, US-1.1 och US-2.5, skärm S-8 |
| F-3 | Hur avgörs vilken återförsäljare som har ansvar för en motor, och vad händer om ett råd hamnar fel? | Inget svar | Varje motor är kopplad till en ansvarig återförsäljare i grunddata, och rådet går dit automatiskt. Om kopplingen är fel avvisar chefen rådet med en orsak, och analytikern skickar om det till rätt återförsäljare. | UC-5, US-1.5 och US-2.3, statusen Avvisat |
| F-4 | Hur vill analytikern kunna följa ett råd efter att det är skickat, och vem håller det uppdaterat? | Inget svar | Analytikern följer rådet i en lista med status. Statusen uppdateras av systemet när chefen tilldelar, när teknikern påbörjar och när återrapporten skickas, så att ingen behöver uppdatera den för hand. | Statusflödet i [06](06-teknisk-plan.md), US-1.4, skärm S-2 |
| F-5 | Vad behöver analytikern få veta i återrapporten, och vem avgör om rådet var rätt? | Inget svar | Datum för kontrollen, vad teknikern hittade, vilken åtgärd som gjordes, drifttimmar vid kontrollen och teknikerns svar på om rådet stämde (Ja, Delvis, Nej). Det är analytikern som gör den slutliga bedömningen (Rätt, Delvis rätt, Fel), eftersom det är analytikerns förmåga att förutse fel som ska förbättras. | Återrapport och Bedömning i domänmodellen, US-3.1 och US-3.3, skärmar S-4 och S-8 |
| F-6 | Hur länge kan ett råd vara obesvarat innan ni behöver reagera, och vad ska hända då? | Inget svar | Svarstiden beror på brådskan: 2 dagar för Hög, 10 dagar för Normal och 30 dagar för Låg. Analytikern kan ändra datumet. När svarsdatumet passerat markeras rådet Försenat och chefen får ett mejl. | US-1.2 och US-2.6, mätvärde MV-1 |
| F-7 | Vad skulle skada Volvo Penta mest om det gick fel med serviceråden eller återrapporterna? | Inget svar | Två saker: att en återförsäljare ser en annan återförsäljares kunder och motorer, och att ett brådskande råd tappas bort så att en motor stannar. | Missbruksberättelserna MB-1 till MB-4, att försenade råd visas först (US-2.6) |
| F-8 | Vilken del av flödet, från råd till svar, är mest bråttom att få på plats? | Inget svar | Hela kedjan i sin enklaste form: skicka råd, tilldela, rapportera och läsa svaret. Utan återrapporten löser systemet inte problemet. Statistik och foton kan vänta. | MoSCoW-prioriteringen i [04](04-user-stories.md): kedjan är Must, US-3.4 är Could och US-3.5 är Won't |
| F-9 | Vilken siffra skulle visa att systemet hjälper er, och var ligger den siffran idag? | Inget svar | Andelen råd som får en återrapport inom svarstiden. Nuläget är okänt eftersom svaren inte följs upp i dag, och casets text säger att analytikerna sällan får veta resultatet. | Mätvärdena MV-1 och MV-2 i [06](06-teknisk-plan.md), US-3.4 |
| F-10 | När samma motor får ett nytt råd, ska analytikern och teknikern kunna se tidigare råd och svar för den motorn? | Inget svar | Ja. Analytikern ser historiken när ett nytt råd skapas. Teknikern ser historiken för motorn i ett råd som teknikern har fått tilldelat. | US-1.3, skärm S-3, endpointen för motorns historik i [06](06-teknisk-plan.md) |

## Följdfrågor till frågestunden

Följdfrågorna var planerade till frågestunden fredag 4 december. De fick inte heller något svar, så även här gäller antaganden.

| Fråga | Svar | Antagande | Vad antagandet påverkar |
|---|---|---|---|
| Hur fördelar chefen råden i dag, och ska en tekniker kunna ta ett råd själv? | Inget svar | Bara chefen fördelar. Teknikern kan inte ta ett råd själv, så att chefen alltid vet vem som har vad. Chefen kan flytta ett råd till en annan tekniker. | UC-2, US-2.2 |
| Vem skapar konton för analytiker, chefer och tekniker? | Inget svar | Volvo Penta skapar konton för analytiker och chefer. Chefen skapar och inaktiverar konton för sina egna tekniker. | UC-6, US-4.2, skärm S-9 |
| Vad ska uttryckligen inte vara med i första versionen? | Inget svar | Automatisk hämtning av motordata, bokning och fakturering, inloggning för motorägare, foton och single sign-on. | Scope i [01](01-foretaget.md), US-3.5 som Won't |

## Antaganden som gäller hela lösningen

- Motorer och återförsäljare finns som grunddata i systemet. Kopplingen till Volvo Pentas riktiga system för uppkopplade motorer görs inte nu.
- Ett råd gäller en motor och går till en återförsäljare. Varje råd har högst en ansvarig tekniker åt gången.
- Det är bara en återrapport per råd. Om teknikern behöver komma tillbaka skickar analytikern ett nytt råd, och historiken visar det första.
- Gränssnittet är på svenska och ska fungera både på dator och i mobilen.

## Att stämma av med kunden

När kunden kan svara går jag igenom antagandena i tabellen ovan i ordning, börjar med F-1, F-3 och F-5 eftersom de påverkar behörigheterna och datamodellen mest, och uppdaterar kolumnen Kundens svar och de dokument som påverkas.

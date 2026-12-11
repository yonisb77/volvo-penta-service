# Reflektion – Serviceråd

## Designbeslut

Jag valde att kontrollera behörigheten i backend, så att en chef inte kommer åt en annan återförsäljares råd via API:t (MB-2). Ett råd man inte får se ger 404 i stället för 403, eftersom då inte ens avslöjas att rådet finns. Varje roll har en egen vy, och teknikerns vy är byggd för mobilen, eftersom teknikern står vid motorn och inte vid en dator. Försenade råd visas först i chefens inkorg (F-6). En ny tekniker måste byta sitt tillfälliga lösenord, eftersom chefen har sett det. Appen driftsätts i Docker på Render efter ett röktest mot PostgreSQL. Jag valde Docker eftersom samma Dockerfile används i CI och på Render, så det som testas byggs på samma sätt som det som driftsätts.

## Vad kundsvaren ändrade

Teknikerns Ja/Delvis/Nej togs bort, eftersom analytikern avgör om rådet var rätt (F-5). "Kunde inte utföra" skiljs från "Inget fel hittat" (F-7). Mejlet till chefen ersattes av att försenade råd syns i listorna (F-6). Råden fick en typ, så att träffsäkerheten kan följas per typ (F-9). Statusen Pågår togs bort (F-4). Avvisningen (F-3) och motordatan (F-2) hade jag gissat rätt i Del A.

## Avvägningar

Testerna körs mot en databas i minnet eftersom det går snabbt. Därför missades ett 500-fel som bara syntes i PostgreSQL, och jag lade till röktestet i CI. Token sparas i sessionStorage. Det är enklare men skyddar sämre mot XSS. Jag valde det ändå eftersom token försvinner när fliken stängs, och en cookie hade krävt skydd mot CSRF. Inloggningsspärren gäller per konto, eftersom många delar IP-adress bakom Cloudflare. Gratisdriften gör att första anropet kan ta en minut. Foton (US-3.5) valde jag bort för att hinna klart med Must-storyna.

## Nästa version

Foton i återrapporten, aviseringar om försenade råd, fler mätvärden, SSO med Volvo Pentas konton och ett offlineläge för tekniker. Aviseringarna kommer först, eftersom kundens största oro var att ett råd försvinner utan att någon gör något (F-7).

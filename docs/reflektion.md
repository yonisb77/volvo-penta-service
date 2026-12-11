# Reflektion – Serviceråd

## Viktigaste designbeslut och varför
* **Rollbaserad styrning och strikta affärsregler:** Flödet mellan Volvo Penta, återförsäljare och tekniker styrs i backend. Regelklasserna (`AdviceRules`, `AssessmentRules`, `ReportRules`) validerar indata, `AdviceService` stoppar ogiltiga statusövergångar med 409 och rollpolicies avgör vem som får göra vad. Det säkerställer dataintegritet oavsett klient.
* **Rollanpassade vyer:** Gränssnittet är uppdelat efter arbetsmoment (*Inkorg*, *Fördela råd*, *Mina uppdrag*, *Återrapport*) så att tekniker i fält slipper administrativt brus på mobilen medan serviceansvariga får tydlig överblick.
* **Två databaser (SQL Server + PostgreSQL):** SQL Server LocalDB används lokalt och PostgreSQL för drift i produktion. Integrationstesterna kör mot en databas i minnet, och ett röktest mot PostgreSQL i CI fångar det som databasen i minnet inte upptäcker.
* **Inbyggd säkerhet från start:** JWT-autentisering, tvingande lösenordsbyte vid tillfälliga lösenord (`PasswordGate`) samt strikta HTTP-säkerhetsrubriker skyddar känslig motor- och kunddata.

## Vad kundsvaren ändrade
* **Utfall i stället för teknikerns bedömning (F-5, F-7):** Återrapporten fick tre utfall: Fel bekräftat, Inget fel hittat och Kunde inte utföra. Teknikerns eget Ja/Delvis/Nej togs bort, eftersom det är analytikern som avgör om rådet var rätt. Kunde inte utföra skiljs från Inget fel hittat, så att ett fel inte ser åtgärdat ut när kontrollen aldrig gjordes.
* **Försenade råd syns tydligt (F-6):** Mejlet till chefen togs bort, eftersom kunden bara vill att det syns. Försenat visas i stället i analytikerns rådslista och först i chefens inkorg. Svarsdatum efter brådska står kvar.
* **Typ av råd och träffsäkerhet (F-9):** Råden fick en typ, till exempel Kylsystem, så att träffsäkerheten kan följas per typ (MV-2).
* **Enklare statusflöde (F-4):** Statusen Pågår och knappen Påbörja togs bort. Rådet går direkt från Tilldelat till Rapporterat.
* **Motorhistorik (F-10):** Tidigare råd för samma motor visas nu också när analytikern öppnar ett råd, inte bara när ett nytt råd skapas.

## Avvägningar
* **Egen JWT-auth framför extern IdP:** ASP.NET Core Identity med JWT gav full kontroll över roller och enkel testdata-seedning utan externa beroenden, på bekostnad av SSO-integration.
* **Skräddarsydd CSS framför tunga UI-ramverk:** Höll nere laddtiderna och gav exakt visuell kontroll och mobilanpassning, men krävde mer egen komponentkod.
* **Två migreringsmappar (SQL Server och PostgreSQL):** Krävde extra underhåll vid modelländringar, men gjorde att appen går att köra lokalt med LocalDB och i produktion med PostgreSQL.
* **REST-anrop framför realtidsnotiser:** Prioriterade ett stabilt och vältestat kärnflöde framför WebSockets/e-postaviseringar inom tidsramen.

## Nästa version
* **Automatiska aviseringar:** E-post och in-app-notiser vid nya råd, brådskande tilldelningar och avvisade ärenden.
* **Bilagor och foton:** Möjlighet för tekniker att ladda upp bilder från reparationen (US-3.5) och för Volvo Penta att bifoga PDF-manualer.
* **Visuell statistikvy:** Bygga vidare på `StatsEndpoints` med grafer över ledtider per återförsäljare och vanliga fel per motormodell.
* **Offline-stöd (PWA) & ERP-integration:** Lokal cachning för tekniker i hamnar med dålig täckning samt automatisk hämtning av motordata och SSO.

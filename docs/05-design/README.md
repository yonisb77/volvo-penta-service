# 05 Design

Designen bygger på user stories i [04](../04-user-stories.md). Varje skärm har ett id (S-1 till S-9) som står i hörnet av prototypen, så att det går att följa en story till en skärm.

## Skisser

Skissen är flödesdiagrammet nedan. Det gjordes före wireframes och prototyp, för att bestämma vilka skärmar som behövs och hur rollerna hänger ihop.

Första skissen var flödet mellan rollerna och vilka skärmar varje roll behöver. Teknikern är oftast ute hos kunder, så teknikerns skärmar är skissade för mobilen först. Analytikern och chefen arbetar mest vid dator.

```mermaid
flowchart LR
    S1[S-1 Inloggning]
    subgraph Analytiker
        S2[S-2 Rådslista]
        S3[S-3 Nytt råd]
        S4[S-4 Rådsdetalj och bedömning]
    end
    subgraph Chef[Chef hos återförsäljare]
        S5[S-5 Inkorg]
        S6[S-6 Fördela råd]
        S9[S-9 Tekniker]
    end
    subgraph Tekniker
        S7[S-7 Mina uppdrag]
        S8[S-8 Uppdrag och återrapport]
    end
    S1 --> S2 & S5 & S7
    S2 --> S3 -- skickar --> S4
    S2 --> S4
    S5 --> S6
    S5 --> S9
    S7 --> S8
    S3 -. rådet hamnar i .-> S5
    S6 -. tilldelat .-> S7
    S8 -. återrapport .-> S4
    S6 -. avvisat .-> S4
```

Beslut från skisserna:

- En startsida per roll, så att varje roll direkt ser det den ska göra: rådslistan, inkorgen eller Mina uppdrag.
- Status och Försenat visas likadant på alla skärmar, så att alla tre roller talar om samma sak.
- Tidigare råd för motorn visas där de behövs: när analytikern skriver eller öppnar ett råd och när teknikern gör kontrollen (F-10).
- Återrapporten har få fält och stora knappar för de tre utfallen Fel bekräftat, Inget fel hittat och Kunde inte utföra, så att den går att fylla i på mobilen (F-5).

## Wireframes

Nio vyer. Wireframes är tagna från prototypen i ett gråskaleläge (lägg till `?wf` i adressen).

| Skärm | Roll | Stories | Wireframe |
|---|---|---|---|
| S-1 Inloggning | Alla | US-4.1 | [S-1](wireframes/S-1-inloggning.png) |
| S-2 Rådslista | Analytiker | US-1.4, US-3.4 | [S-2](wireframes/S-2-radslista.png) |
| S-3 Nytt råd | Analytiker | US-1.1, US-1.2, US-1.3 | [S-3](wireframes/S-3-nytt-rad.png) |
| S-4 Rådsdetalj och bedömning | Analytiker | US-1.5, US-3.2, US-3.3 | [S-4](wireframes/S-4-radsdetalj.png) |
| S-5 Inkorg | Chef | US-2.1, US-2.6 | [S-5](wireframes/S-5-inkorg.png) |
| S-6 Fördela råd | Chef | US-2.2, US-2.3 | [S-6](wireframes/S-6-fordela-rad.png) |
| S-7 Mina uppdrag | Tekniker | US-2.4 | [S-7](wireframes/S-7-mina-uppdrag.png) |
| S-8 Uppdrag och återrapport | Tekniker | US-2.5, US-3.1 | [S-8](wireframes/S-8-aterrapport.png) |
| S-9 Tekniker | Chef | US-4.2 | [S-9](wireframes/S-9-tekniker.png) |

### S-2 Rådslista

![S-2 Rådslista](wireframes/S-2-radslista.png)

### S-3 Nytt råd

![S-3 Nytt råd](wireframes/S-3-nytt-rad.png)

### S-4 Rådsdetalj och bedömning

![S-4 Rådsdetalj](wireframes/S-4-radsdetalj.png)

### S-5 Inkorg

![S-5 Inkorg](wireframes/S-5-inkorg.png)

### S-6 Fördela råd

![S-6 Fördela råd](wireframes/S-6-fordela-rad.png)

### S-7 Mina uppdrag och S-8 Uppdrag och återrapport (mobil)

<img src="wireframes/S-7-mina-uppdrag.png" alt="S-7 Mina uppdrag" width="300"> <img src="wireframes/S-8-aterrapport.png" alt="S-8 Uppdrag och återrapport" width="300">

### S-9 Tekniker

![S-9 Tekniker](wireframes/S-9-tekniker.png)

### S-1 Inloggning

![S-1 Inloggning](wireframes/S-1-inloggning.png)

## Klickbar prototyp

Länk: https://yonisb77.github.io/volvo-penta-service/05-design/prototyp/

Prototypen är en HTML-sida med påhittad data: [prototyp/index.html](prototyp/index.html). Den går också att öppna direkt i webbläsaren från en klon av repot. Inget sparas, och allt återställs när sidan laddas om.

Prototypen är gjord i HTML i stället för Figma. Den går att klicka igenom på riktigt i mobilen, vilket behövs för teknikerns vyer. Varje roll loggar in och ser bara sin egen data, så att behörigheterna och MB-1 går att visa. Samma sida ger också wireframes i gråskala via `?wf`. På inloggningssidan finns en knapp per roll som fyller i e-post och lösenord.

Huvudflöde per roll:
- **Analytiker** (Sara Lindqvist): Logga in → S-2 Rådslista → Nytt råd → S-3, sök `D13-2041187`, fyll i och skicka → S-4 rådet med status Skickat. Gå sedan tillbaka till rådslistan och öppna *Ojämn varvtalsreglering vid provkörning* → läs återrapporten och bedöm rådet → status Stängt. Öppna *Vibrationer i drivlinan* för att se ett avvisat råd och skicka om det.
- **Chef hos återförsäljare** (Jonas Berg): Logga in → S-5 Inkorg → öppna *Sjunkande oljetryck vid tomgång* → S-6 välj Amir Haddad och tilldela → rådet flyttas till Hos tekniker. Prova också Avvisa med en orsak, och S-9 Tekniker för att lägga till eller inaktivera en tekniker.
- **Tekniker** (Amir Haddad): Logga in → S-7 Mina uppdrag → öppna *Hög avgastemperatur på cylinder 3* → S-8 fyll i återrapporten och skicka → rådet får status Rapporterat och rapporten är låst. Öppna *Stigande kylvätsketemperatur under last* för att se Påbörja och tidigare råd för motorn.

Varje roll ser bara sin egen data. Om en tekniker ändrar adressen till ett råd som tillhör någon annan, till exempel `#/uppdrag/103`, visas "Rådet finns inte" (MB-1).

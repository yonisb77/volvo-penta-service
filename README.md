# Serviceråd: från analys till återrapport

Ett system där analytiker skickar serviceråd om motorer till återförsäljare, där råden fördelas till tekniker, och där resultatet av varje kontroll rapporteras tillbaka.

> Fiktivt case inspirerat av Volvo Penta och byggt på offentlig information. Företaget står inte bakom projektet. Alla personer och all data är påhittade.

## Bakgrund

Analytiker följer motordata och ser när något är på väg att gå fel. De skickar då ett serviceråd till den återförsäljare som ansvarar för motorn. I dag får de sällan veta om rådet följdes, vad teknikern hittade eller om rådet var rätt. Utan den återkopplingen går det inte att bli bättre på att förutse fel.

## Användare

| Roll | Arbete i systemet |
|---|---|
| Analytiker | Skickar serviceråd och följer upp resultatet |
| Chef hos återförsäljare | Tar emot råd och fördelar dem till tekniker |
| Tekniker | Utför kontrollen och rapporterar vad som hittades |

## Dokumentation

| Dokument | Innehåll |
|---|---|
| [Verksamheten](docs/01-foretaget.md) | Företaget, intressenter, personas, problemet och avgränsning |
| [Kundfrågor](docs/02-kundfragor.md) | Frågor till kunden, svaren och hur de påverkade lösningen |
| [Use cases](docs/03-use-cases.md) | Aktörer, flöden, alternativa flöden och felflöden |
| [User stories](docs/04-user-stories.md) | Krav med acceptanskriterier, prioritering och missbruksberättelser |
| [Design](docs/05-design/README.md) | Skisser, wireframes och klickbar prototyp |
| [Teknisk plan](docs/06-teknisk-plan.md) | Domänmodell, arkitektur, API, behörigheter och mätvärden |
| [AI-logg](docs/ai-logg.md) | Vad AI har använts till och vad jag har ändrat |

**Klickbar prototyp:** https://yonisb77.github.io/volvo-penta-service/05-design/prototyp/

Kunden har inte svarat på frågorna, och enligt läraren lämnas Del A in utan svaren. Lösningen bygger därför på antaganden, som står i [Kundfrågor](docs/02-kundfragor.md).

## Projektstyrning

Arbetet planeras och följs upp i [GitHub Project](https://github.com/users/yonisb77/projects/3). Skärmdumpar av projektets vyer finns i [docs/board](docs/board/README.md).

## Arbetssätt

Varje del av arbetet är en issue i Project. Arbetet görs på en egen branch och kommer in i `main` genom en pull request som stänger sin issue.

## Id i dokumenten

Varje krav får ett id, så att det går att följa från kundens svar till skärmen i prototypen:

- **F-1** kundfråga
- **UC-1** use case
- **EP-1** epic
- **US-1.2** user story; dess acceptanskriterier numreras **K1, K2** inom storyn
- **MB-1** missbruksberättelse
- **S-1** skärm i wireframes och prototyp; id:t står i hörnet av varje skärm i prototypen
- **MV-1** mätvärde

## AI-stöd

Hur AI har använts i arbetet beskrivs i [AI-loggen](docs/ai-logg.md).

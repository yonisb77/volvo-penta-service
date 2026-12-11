# 07. Säkerhet

Hur Serviceråd skyddar inloggning, data och drift, vilka hot lösningen har tagits fram mot och vilka begränsningar som finns kvar. Missbruksberättelserna MB-1 till MB-4 står i [04. User stories](04-user-stories.md). Behörighetsmatrisen och API:t står i [06. Teknisk plan](06-teknisk-plan.md).

## Översikt

| Område | Skydd | Var det finns | Test |
| :--- | :--- | :--- | :--- |
| Lösenord | Sparas som hash med ASP.NET Core Identity. Minst 8 tecken. | `Program.cs` | `AuthTests` |
| Gissning av lösenord | Kontot spärras i 5 minuter efter 5 felaktiga försök (UC-6 2c). | `Program.cs`, `AuthEndpoints` | `AuthTests` |
| Vilka konton som finns | Samma felmeddelande vid fel e-post, fel lösenord, inaktivt och spärrat konto. | `AuthEndpoints.LoginFailedMessage` | `AuthTests` |
| Inloggning | JWT som gäller i 8 timmar. Signerad med en nyckel på minst 32 tecken. | `TokenService`, `Program.cs` | `AuthTests` |
| Inaktiverat konto | Token slutar gälla direkt, inte först när den löper ut (US-4.2 K2). | `OnTokenValidated` i `Program.cs` | `TechnicianAccountTests` |
| Tillfälligt lösenord | En ny tekniker måste byta det innan något annat anrop tillåts. | `PasswordGate`, `AuthEndpoints` | `PasswordChangeTests` |
| Roller | Varje endpoint kräver inloggning och rätt roll, annars 401 eller 403. | `Policies`, endpoints | `MB-3`, `MB-4` |
| Egen data | Chefen och teknikern ser bara sin återförsäljares och sina egna råd, annars 404. | `AdviceService.Visible()` | `MB-1`, `MB-2` |
| Indata | Alla fält valideras i backend: obligatoriska fält, längd, giltiga värden och datum. | `AdviceRules`, `ReportRules`, `AssessmentRules` | `*RulesTests` |
| SQL-injektion | Alla frågor går via Entity Framework med parametrar. Ingen rå SQL. | Hela backend | – |
| XSS | React escapar all text. Ingen `dangerouslySetInnerHTML`. CSP tillåter bara egna skript. | Frontend, `SecurityHeaders` | `SecurityHeadersTests` |
| Transport | HTTPS på Render. HSTS. | `Program.cs` | `SecurityHeadersTests` |
| Webbläsaren | Säkerhetsheaders på alla svar. API-svar sparas inte i cache. | `SecurityHeaders` | `SecurityHeadersTests` |
| Hemligheter | Finns bara på Render och i GitHub Secrets, aldrig i repot. | `render.yaml`, `ci.yml` | – |
| Spårbarhet | Varje statusändring sparas som en händelse med vem och när. | `AdviceEvent` | `AssignmentTests`, `ReportTests` med flera |

## Inloggning och konton

**Lösenord.** ASP.NET Core Identity sparar lösenord som hash med salt, aldrig i klartext. Ett lösenord måste ha minst 8 tecken.

**Spärr efter felaktiga försök.** Efter 5 felaktiga försök spärras kontot i 5 minuter (UC-6 felflöde 2c). Inloggningen svarar med samma text, *Fel e-post eller lösenord*, oavsett om e-posten saknas, lösenordet är fel eller kontot är inaktivt eller spärrat. Den som gissar kan alltså inte ta reda på vilka konton som finns.

**Token.** Efter inloggningen får klienten en JWT som gäller i 8 timmar, en arbetsdag. Den innehåller användarens id, roll och återförsäljare. Återförsäljaren läses alltid från token och aldrig från parametrar i anropet, så en chef kan inte byta återförsäljare genom att ändra i anropet. Token sparas i `sessionStorage`, så den försvinner när fliken stängs. När token har gått ut får användaren 401, loggas ut och ser ett meddelande om varför.

**Inaktiverade konton.** Vid varje anrop kontrollerar servern i databasen att kontot fortfarande är aktivt. En tekniker som chefen inaktiverar förlorar därför åtkomsten direkt, även om token fortfarande hade gällt i flera timmar (US-4.2 K2).

**Tillfälligt lösenord.** När chefen lägger till en tekniker skapar servern ett slumpat lösenord med en kryptografisk slumpgenerator (`RandomNumberGenerator`). Lösenordet visas en gång för chefen, som lämnar över det. Teknikern måste byta det vid första inloggningen. Fram till dess svarar alla API-anrop utom `/api/me` och bytet med 403. Det är servern som spärrar, inte bara sidan, så spärren går inte att kringgå med egna anrop. Bytet kräver det tillfälliga lösenordet. Konton utan tillfälligt lösenord kan inte bytas den vägen, så ingen kan låsa ute andra från demokontona.

## Behörighet

Varje anrop kontrolleras i två steg:

1. **Roll.** Endpointen kräver rätt roll. Fel roll ger 403. Utan inloggning blir det 401 (MB-4 K2).
2. **Ägarskap.** Datan måste höra till användaren. En chef ser bara råd till sin egen återförsäljare, och en tekniker bara råd som är tilldelade honom eller henne. Annars blir svaret 404, inte 403, så att det inte avslöjas att rådet finns (MB-1, MB-2).

Filtret för ägarskap ligger på ett ställe, `AdviceService.Visible()`, och används av alla frågor mot råd. Då kan en ny endpoint inte glömma kontrollen.

| Missbruksberättelse | Skydd | Svar |
| :--- | :--- | :--- |
| MB-1 Tekniker öppnar en kollegas uppdrag | Ägarskap per tekniker | 404 |
| MB-2 Chef ser en annan återförsäljares råd | Ägarskap per återförsäljare, även i filter och vid tilldelning | 404 eller tom lista |
| MB-3 Tekniker ändrar rådet eller bedömningen | Rollen Analytiker krävs | 403 |
| MB-4 Ändra en återrapport i efterhand | En rapport kan bara skickas en gång. Utan inloggning 401. | 403, 401 |

Alla fyra har integrationstester som anropar API:t med fel användare. De kontrollerar svaret och, när anropet försöker ändra något, att ingenting sparades.

## Indata

Backend validerar allt som skickas in, oberoende av vad frontend redan har kontrollerat:

- obligatoriska fält
- högsta längd: rubrik 200 tecken, fritext 4 000 tecken
- att värden som typ, brådska och utfall är giltiga
- att svarsdatum inte har passerat
- att tidsåtgången är mellan 0 och 100 timmar

Fel ger 400 med ett meddelande per fält. Statusändringar följer reglerna i use casen, till exempel att ett råd bara kan rapporteras när det är tilldelat.

Alla databasfrågor går via Entity Framework Core med parametrar, så SQL-injektion är inte möjlig. React escapar all text som visas, och appen använder aldrig `dangerouslySetInnerHTML`.

## Webbläsare och transport

Alla svar från servern har säkerhetsheaders:

| Header | Värde | Skyddar mot |
| :--- | :--- | :--- |
| `Content-Security-Policy` | Bara egna skript, stilar och anrop. `frame-ancestors 'none'`. | XSS och att sidan visas i en ram på en annan sida |
| `Strict-Transport-Security` | Utanför utvecklingsläget | Att webbläsaren går över till HTTP |
| `X-Frame-Options` | `DENY` | Clickjacking i äldre webbläsare |
| `X-Content-Type-Options` | `nosniff` | Att en fil tolkas som något annat än den är |
| `Referrer-Policy` | `strict-origin-when-cross-origin` | Att adresser med id läcker till andra sidor |
| `Permissions-Policy` | Kamera, mikrofon och plats avstängda | Att sidan får åtkomst den inte behöver |
| `Cache-Control` | `no-store` på API:t | Att uppgifter ligger kvar i webbläsarens cache |

Render tar emot HTTPS och skickar vidare anropet till appen. Appen läser protokollet från `X-Forwarded-Proto`, så att HSTS skickas. Frontend och API ligger på samma adress, så det behövs ingen CORS.

## Hemligheter och drift

- **Nyckeln för JWT** slumpas fram av Render. Appen startar inte om nyckeln saknas eller är kortare än 32 tecken.
- **Adressen till databasen** finns bara som miljövariabel på Render.
- **Deploy hooken** finns bara i GitHub Secrets.
- **Lokalt:** `.env` checkas aldrig in, och `.env.example` visar bara vilka variabler som behövs.
- **CI och deploy:** GitHub Actions kör alla tester och ett röktest mot PostgreSQL för varje pull request. Deploy sker bara när allt är grönt på `main`.

## Genomgång av den driftsatta appen med curl

Den driftsatta appen på https://servicerad.onrender.com granskades med curl den 11 december 2026, med samma metod som i vecka 3: skicka anrop utan token, med fel roll och med fel återförsäljare, och läs statuskod, headers och felsvar. Anrop som skulle ha ändrat demodata gjordes bara när de skulle nekas.

```sh
B=https://servicerad.onrender.com
curl -sI $B/                                   # headers på sidan
curl -s -o /dev/null -w "%{http_code}" $B/api/advice                      # utan token
TOKEN=$(curl -s -X POST $B/api/auth/login -H "Content-Type: application/json" \
  -d '{"email":"maria.sund@exempel.se","password":"Demo123!"}' | jq -r .token)
curl -s -o /dev/null -w "%{http_code}" $B/api/advice/79 -H "Authorization: Bearer $TOKEN"   # annan återförsäljares råd
```

### Resultat

| Kontroll | Anrop | Förväntat | Svar |
| :--- | :--- | :--- | :--- |
| HTTP till HTTPS | `GET http://…/` | Omdirigering | 301 till `https://` |
| Säkerhetsheaders | `HEAD /` | CSP, HSTS, `nosniff`, `DENY` | Alla finns |
| Cache för API | `HEAD /api/health` | `no-store` | `no-store` |
| Utan token | `GET /api/advice` | 401 | 401 |
| Falsk token | `GET /api/advice` med `Bearer abc.def.ghi` | 401 | 401 |
| MB-1 | Amir hämtar Linas uppdrag | 404 | 404 |
| MB-2 | Maria (Norrkust) hämtar ett råd till Västkust | 404 | 404 |
| MB-2 | Maria tilldelar ett råd till Västkust | 404 | 404 |
| MB-3 | Lina ändrar rådet | 403 | 403 |
| MB-3 | Lina bedömer rådet | 403 | 403 |
| Fel roll | Lina hämtar statistiken eller teknikerlistan | 403 | 403 |
| Fel roll | Jonas skapar ett råd | 403 | 403 |
| Indata | Råd med titel på 300 tecken | 400 | 400, inget sparas |
| SQL-injektion | Serienummer `x'` och `D13-2041187'--` | 404 | 404, *Ingen motor hittades* |
| Felsvar | Trasig JSON till inloggningen | 400 utan detaljer | 400, ingen stacktrace |
| Vilka konton som finns | Fel lösenord, okänd e-post och inaktivt konto (Peter) | Samma svar | Samma svar: *Fel e-post eller lösenord* |
| CORS | Anrop med `Origin: https://evil.example` | Ingen CORS-header | Ingen `Access-Control-*` |

MB-4 (ändra en återrapport i efterhand) prövades inte live, eftersom det enda kontot som har skickat återrapporter är inaktivt och ett nytt försök skulle ändra demodatan. MB-4 bevisas av `ReportTests`.

Försök som liknar SQL-injektion med `OR 1=1` eller `DROP TABLE` stoppas redan av Cloudflare framför Render, med 403. Appen skyddar sig ändå själv, eftersom Entity Framework skickar värdena som parametrar.

### Det som hittades och lagades

| Fynd | Risk | Lagat |
| :--- | :--- | :--- |
| Svaren saknade säkerhetsheaders (CSP, `X-Frame-Options`, `nosniff`), och API-svar kunde sparas i webbläsarens cache. | Clickjacking, skript från andra källor och data kvar i cachen efter utloggning. | `SecurityHeaders.cs` sätter headers och cache på alla svar (#107). |
| HSTS skickades inte live, fast det fungerade lokalt. Render avslutar HTTPS i sin proxy, så appen trodde att anropen kom över HTTP. | Webbläsaren kunde göra första anropet över okrypterad HTTP. | `UseForwardedHeaders` läser `X-Forwarded-Proto` från proxyn (#109). |
| En ny tekniker kunde fortsätta använda det tillfälliga lösenordet som chefen hade sett. | Chefen kunde logga in som teknikern. | Det tillfälliga lösenordet måste bytas innan något annat anrop tillåts (#101). |

## Begränsningar

- **Testkontona är publika.** Lösenordet `Demo123!` står i README, eftersom det är en demo. Demomiljön återställs vid varje start, så ändringar från besökare försvinner. I en riktig drift skulle varje användare ha ett eget lösenord och testkontona tas bort.
- **Token i `sessionStorage`** kan läsas av skript på sidan om det någon gång skulle finnas en XSS-sårbarhet. CSP och React minskar risken. Ett alternativ är en cookie med `HttpOnly`, men då behövs skydd mot CSRF.
- **Ingen utloggning på servern.** En token gäller tills den löper ut, utom när kontot inaktiveras. Att logga ut tar bort token i webbläsaren.
- **Ingen spärr per IP.** Spärren gäller per konto. En spärr per IP skulle, bakom Cloudflare och Render, kunna spärra många användare som delar samma adress.
- **Läsningar loggas inte.** Statusändringar sparas med vem och när, men inte vem som har läst ett råd.
- **Chefen ser det tillfälliga lösenordet.** Det är därför det måste bytas vid första inloggningen.

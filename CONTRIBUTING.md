# Arbetsflöde

Varje del av arbetet går samma väg, från issue till `main`.

1. **Issue.** Arbetet finns som en issue i [GitHub Project](https://github.com/users/yonisb77/projects/3), med alla fält ifyllda.
2. **Branch.** En branch per issue: `<typ>/<issue>-<kort-namn>`, till exempel `docs/1-foretaget`.
3. **Commits.** Små commits med prefixen `docs:`, `chore:`, `feat:`, `fix:` eller `test:`.
4. **Pull request.** PR:en följer mallen och stänger sin issue med `Closes #<nummer>`.
5. **Merge.** När PR:en mergas flyttas issuen till Done i Project.

## Id

Id:na används i dokumenten, i issues och i PR:er, så att varje krav går att följa från kundens svar till vyn i prototypen.

| Id | Avser |
|---|---|
| KF-n | Kundfråga |
| UC-n | Use case |
| E-n | Epic |
| US-e.n | User story |
| AK-e.n.k | Acceptanskriterium |
| MB-n | Missbruksberättelse |
| V-n | Vy i design och prototyp |
| M-n | Mätvärde |

## AI

AI får strukturera, granska och ställa motfrågor. Analysen av kunden, kundfrågorna, personas, use cases och user stories skrivs av mig. Varje tillfälle AI används loggas i [AI-loggen](docs/ai-logg.md).

# Matching Game

4 × 4 ruudustikuga paaride leidmise mäng.

## Funktsioonid
- 16 peidetud sümbolit ehk 8 paari.
- Iga mängu alguses segatakse sümbolite asukohad juhuslikult.
- Kahe erineva sümboli valimisel peidetakse need 750 ms järel uuesti.
- Õige paar jääb nähtavale.
- Kõigi paaride leidmisel kuvatakse võiduteade.

## Käivitamine
Vajalik on Windows ja .NET 10 SDK koos Windows Desktop Runtime'iga. Ava Visual Studios fail MatchingGame.csproj ning käivita F5-ga. Windowsi terminalis: dotnet run --project MatchingGame.csproj.

Sümbolite kuvamiseks kasutatakse Windowsi Webdings-fonti, nagu Microsofti õppematerjalis.

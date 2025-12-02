
# DemoCompanionApp

Dit is een mobiele applicatie gebouwd met .NET MAUI, ondersteund door een ASP.NET Core API en een SQLite database.
De app is ontwikkeld voor het plannen en uitgeven van ritten aan voertuigen, met gebruikersrollen voor admin en sales.

## Inhoudsopgave

- Benodigdheden
- Installatie
- Configuratie
- Applicatie draaien
- Gebruik van de app
- Belangrijke onderdelen
- Veelvoorkomende problemen

## Benodigdheden

- .NET 9 SDK
- Visual Studio 2022 of hoger (met workloads: .NET MAUI, ASP.NET, Android)
- Android emulator of fysiek Android device
- SQLite viewer zoals DB Browser for SQLite
- Github om de code binnen te halen

## Installatie

1. Clone het project
```bash
git clone https://github.com/aminatad1allo/DemoCompanionApp.git
cd DemoCompanionApp
```

2. Open de solution
- Open `DemoCompanion.sln` in Visual Studio.

## Configuratie

### appsettings.json
In het project staat een `appsettings.json` waarin je de base URL van de API moet instellen:

```json
{
  "ApiUrl": "https://<jouw-api-url>/"
}
```
Pas deze URL aan naar jouw webhost

##  Applicatie draaien

### Start de API
- Stel `DemoCompanion.Api` in als **Startup Project** in Visual Studio.
- Start de applicatie (via Run of F5).
- De API migreert automatisch de database bij het opstarten.

### Start de mobiele app
- Stel `DemoCompanion.App` in als **Startup Project**.
- Kies een emulator of verbonden Android device.
- Start de app via Run of Debug.

---

### Multi-startup projecten configureren
Je kunt Visual Studio ook instellen om **API en mobiele app tegelijk te starten**:

1. Klik met rechts op de Solution > **Properties** > **Startup Project**.
2. Selecteer **Multiple startup projects**.
3. Stel het als volgt in:
   - `DemoCompanion.Api`:  
     - **Action**: Start  
     - **Debug target**: Project
   - `DemoCompanion.App`:  
     - **Action**: Start  
     - **Debug target**: Android Emulator (of device)
4. Geef dit profiel bijvoorbeeld de naam `Api + App`.
5. Klik op **OK**.

Vanaf nu kun je dit profiel gebruiken om beide projecten tegelijk te starten.  
De API draait dan op HTTPS en de app start automatisch op je Android emulator of device.

---

##  Werken met branches
- **Push ontwikkelwerk altijd naar de `develop` branch.**
- Voer geen directe commits of pushes uit naar `master` (of `main`).
- Zodra `develop` stabiel is, kan deze via een pull request worden gemerged naar `master`.

## Gebruik van de app

- Admin kan gebruikers aanmaken en accounts activeren.
- Sales kan voertuigen beheren, ritten inplannen en uitgeven.
- Bij het swipen van een rit naar rechts wordt deze uitgegeven, mits het voertuig online is.
- De app controleert iedere 60 seconden automatisch de status van ritten en voertuigen.

## Business rules voor ritten uitgeven, terughalen en bijwerken

### Rit uitgeven
Een rit kan alleen worden uitgegeven (verstuurd naar een voertuig) als de ritstatus:
- `Gepland` is, of
- `Geweigerd` is.

> **Let op:**  
> Als de rit bijvoorbeeld al `Uitgegeven`, opnieuw `Geweigerd` (nadat hij al eens is uitgegeven) of `Bevestigd` is, kan hij niet opnieuw uitgegeven worden.

---

### Rit terughalen
Een rit kan alleen worden teruggehaald (teruggetrokken uit de boordcomputer) als de ritstatus:
- `Uitgegeven`, of
- `Bevestigd` is.

> **Let op:**  
> Is de rit eenmaal `Gestart` of `Gestopt`, dan kan deze niet meer worden teruggehaald.

---

### Rit bijwerken (muteren)
Een rit kan alleen worden gewijzigd zolang deze de status:
- `Gepland` of
- `Geweigerd` heeft.

> **Let op:**  
> Zodra de rit is uitgegeven of verder in het proces zit (`Uitgegeven`, `Bevestigd`, `Gestart`, `Gestopt`), kan deze niet meer worden aangepast.

---

### Overzicht in tabelvorm

| Status     | Uitgeven mogelijk | Terughalen mogelijk | Bijwerken mogelijk |
|------------|-------------------|---------------------|--------------------|
| Gepland    | Y                 | N                   | Y                  |
| Geweigerd  | Y                 | N                   | Y                  |
| Uitgegeven | N                 | Y                   | N                  |
| Bevestigd  | N                 | Y                   | N                  |
| Gestart    | N                 | N                   | N                  |
| Gestopt    | N                 | N                   | N                  |


## Architectuur en projectstructuur

Deze oplossing is opgedeeld in meerdere projecten om een duidelijke scheiding van verantwoordelijkheden te realiseren. Hierdoor blijft de codebase overzichtelijk, herbruikbaar en goed testbaar.

### Core
- Bevat alle **interfaces van de services** (bijvoorbeeld `ITripService`, `IVehicleService`, `INavigationService`).
- Bevat ook de **ViewModels** voor MVVM (bijvoorbeeld `TripsViewModel`, `VehicleViewModel`, `AuthViewModel`).
- Deze laag bevat dus de businesslogica vanuit het oogpunt van de app (bijvoorbeeld validaties en hoe data verwerkt wordt), maar geen concrete implementaties die platform-specifiek zijn.

### App
- Bevat de **implementaties van de services**, bijvoorbeeld hoe HTTP-requests worden uitgevoerd (`AuthService`, `VehicleService`), hoe dialogs worden getoond of hoe navigatie werkt.
- Hier zitten ook alle **pagina’s (Pages)** en de **Shell** voor de navigatiestructuur.
- Daarnaast wordt hier **dependency injection** ingericht via `AddPages`, `AddServices` en `AddViewModels`.
- Dit project brengt de Core (ViewModels & interfaces) en de concrete implementaties samen.

### Models
- Bevat uitsluitend **modelklassen en DTO’s** die gebruikt worden om data uit te wisselen tussen lagen en/of over de API.

### Tests
- Bevat **unit tests** die gericht zijn op het testen van de businesslogica en ViewModels in isolatie.
- (Voor nu alleen unittests, geen integratietests.)

### Api
- Dit is de backend API gebouwd in ASP.NET Core.
- Bevat:
  - **Persistence laag**: Entity Framework Core voor SQLite met dummy data.
  - **Businesslogica van de API**: bijvoorbeeld in de Services en Controllers.
  - **Repository-laag**: zorgt voor de interactie met de database.

---

## Waarom deze opzet?
Deze structuur volgt het principe van **separatie van concerns**:
- De businesslogica van de app (validaties, ViewModels, etc.) zit in Core en is daardoor makkelijk unit-testbaar.
- De concrete implementaties (bijvoorbeeld hoe precies een HTTP-call naar de API gaat of hoe navigatie werkt) zitten in App en zijn vervangbaar.
- Modellen staan centraal gedeeld zodat de contracten overal hetzelfde zijn.
- De backend (Api) is volledig gescheiden en kan daardoor onafhankelijk worden ontwikkeld en gedeployed.

Dit maakt het project niet alleen overzichtelijk, maar ook goed onderhoudbaar en uitbreidbaar.



## Veelvoorkomende problemen

| Probleem | Oplossing |
|----------|-----------|
| SSL fout tijdens debug | In debug is SSL-validatie uitgeschakeld. Voor productie verwijder `ServerCertificateCustomValidationCallback` in `HttpClientConfigurator`. |
| Geen verbinding met API | Controleer of `appsettings.json` het juiste `ApiUrl` bevat en de API actief is. |
| JWT kan niet gelezen worden | Controleer de server secret en geldigheid van het token. |
| SQLite foutmeldingen | Verwijder de lokale database en laat migraties opnieuw uitvoeren.|

## Extra tips

- UI ontwerp is gemaakt in Figma, gebaseerd op de huisstijl van het bedrijf.
- Gebruik Insomnia / Postman of Swagger om API endpoints handmatig te testen.
- Logging in de app gaat via `LogService` (Debug.WriteLine output).

© 2025 - Inata Solutions

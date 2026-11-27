# Programmeerimine 2

**Õpilane:** Johannes Nurme  
**Rühm:** TA-25A  
**Ainetöö teema:** Ürituste korraldamine

ASP.NET Core Web API seminaride ja ürituste haldamiseks. Lahendus kasutab Entity Framework Core'i, SQL Server LocalDB-d, MediatR-i, DTO-sid, valideerimist ning JWT autentimist.

## Käivitamine

1. Ava `KooliProjekt.sln` Visual Studios.
2. Määra `KooliProjekt.WebAPI` käivitusprojektiks.
3. Käivita rakendus. Arenduskeskkonnas rakendatakse migratsioonid ja algandmed automaatselt.
4. Ava Swaggeri leht aadressilt `http://localhost:5086/swagger` (port võib sõltuda Visual Studio käivitusseadest).

## Swaggeri autentimine

1. Käivita `POST /api/Authentication/authenticate` ühe alloleva kasutajaga.
2. Kopeeri vastusest `value.token`.
3. Vajuta Swaggeris **Authorize** ja kleebi token väljale kujul `Bearer <token>`.
4. Admini päringud töötavad administraatoriga; tavakasutaja saab admini päringule `403 Forbidden`.

| Roll | E-post | Parool |
|---|---|---|
| Admin | `admin@kooliprojekt.ee` | `Admin123!` |
| Tavakasutaja | `user@kooliprojekt.ee` | `User123!` |

Need on ainult arenduskeskkonna näidiskontod.

## Kasutajale mõeldud API

Public API toimingud vajavad sisselogimist. Need võimaldavad vaadata avalikke tulevasi üritusi, hallata enda profiili, registreeruda üritusele, tühistada enda registreeringut ning vaadata enda registreeringuid, arveid ja makseid.

| Meetod | Tee | Tegevus |
|---|---|---|
| GET | `/api/Public/events` | Vaata tulevaid üritusi ja vabade kohtade arvu |
| GET | `/api/Public/events/{id}` | Vaata ürituse üksikasju |
| GET, PUT | `/api/Public/me` | Vaata või muuda enda profiili |
| GET | `/api/Public/me/registrations` | Vaata enda registreeringute ajalugu |
| POST | `/api/Public/me/registrations/{eventId}` | Registreeru üritusele |
| DELETE | `/api/Public/me/registrations/{registrationId}` | Tühista enda registreering |
| GET | `/api/Public/me/invoices` | Vaata enda arveid |
| GET | `/api/Public/me/payments` | Vaata enda makseid |

Admini funktsioonid on piiratud admini rolliga. Admini loendipäringud kasutavad lehekülgjaotust ja DTO-sid; vastused ei sisalda parooliräsi.

## Projekti materjalid

- `Ürituste_korraldamine.drawio` – muudetav klassiskeem.
- `Ürituste_korraldamine.png` – klassiskeemi pilt.
- `Klasside_kirjeldus.md` – klasside atribuudid, reeglid ja seosed.
- `InvoiceModel.docx` – tunnis kasutatud arve modelleerimise näide.

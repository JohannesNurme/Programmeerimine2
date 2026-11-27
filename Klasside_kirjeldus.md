# Ürituste korraldamise rakenduse klassid

**Õpilane:** Johannes Nurme  
**Rühm:** TA-25A  
**Teema:** Ürituste korraldamine

Rakendus haldab seminare ja muid üritusi, klientide registreeringuid, üritusega seotud faile ning arvete ja maksete ajalugu. Tabelite vahelised seosed on esitatud failis `Ürituste_korraldamine.drawio`.

## Andmeklassid

### Event

| Omadus | Tüüp | Reeglid ja tähendus |
|---|---|---|
| Id | int | Primaarvõti. |
| Name | string | Kohustuslik, kuni 200 märki. Ürituse nimi. |
| StartTime | DateTime | Kohustuslik toimumisaeg. |
| Description | string? | Valikuline kirjeldus, kuni 2000 märki. |
| Capacity | int | Kohtade arv, 1 kuni 1 000 000. |
| Price | decimal | Osalemistasu, 0 kuni 100 000 000. Null tähendab tasuta üritust. |
| Schedule | string? | Valikuline kava, kuni 100 märki. |
| Summary | string? | Üritusejärgne kokkuvõte, kuni 2000 märki. |
| Registrations | ICollection<Registration> | Üritusega seotud registreeringud. |
| EventFiles | ICollection<EventFile> | Üritusega seotud failid. |

### Customer

| Omadus | Tüüp | Reeglid ja tähendus |
|---|---|---|
| Id | int | Primaarvõti. |
| FirstName | string | Kohustuslik, kuni 100 märki. |
| LastName | string | Kohustuslik, kuni 100 märki. |
| Email | string | Kohustuslik, e-posti aadress, kuni 254 märki. Seob profiili sisselogitud kasutajaga. |
| Phone | string? | Valikuline telefoninumber, kuni 30 märki. |
| Registrations | ICollection<Registration> | Kliendi registreeringute ajalugu. |

### Registration

| Omadus | Tüüp | Reeglid ja tähendus |
|---|---|---|
| Id | int | Primaarvõti. |
| RegisteredAt | DateTime | Registreerimise aeg. |
| Status | RegistrationStatus | Pending, Confirmed või Cancelled. Tühistatud kirje säilitatakse ajaloos. |
| EventId | int | Kohustuslik võõrvõti üritusele. |
| CustomerId | int | Kohustuslik võõrvõti kliendile. |
| Invoice | Invoice? | Registreeringuga seotud arve, kui arve on väljastatud. |

### SystemUser

| Omadus | Tüüp | Reeglid ja tähendus |
|---|---|---|
| Id | int | Primaarvõti. |
| FirstName | string | Kohustuslik, kuni 100 märki. |
| LastName | string | Kohustuslik, kuni 100 märki. |
| Email | string | Kohustuslik, e-posti aadress, kuni 254 märki; kasutatakse sisselogimisel. |
| PasswordHash | string | Kohustuslik räsitud parool, kuni 512 märki. Toorparooli ei tagastata DTO-des. |
| IsAdmin | bool | Määrab, kas kasutaja saab admini API-t kasutada. |
| Invoices | ICollection<Invoice> | Kasutajale väljastatud arvete loend. |
| Payments | ICollection<Payment> | Kasutaja maksete loend. |

### Invoice

| Omadus | Tüüp | Reeglid ja tähendus |
|---|---|---|
| Id | int | Primaarvõti. |
| InvoiceNumber | string | Kohustuslik arve number, kuni 50 märki. |
| IssueDate | DateTime | Kohustuslik väljastamise kuupäev. |
| DueDate | DateTime | Kohustuslik maksetähtaeg. |
| Amount | decimal | 0 kuni 100 000 000. |
| Status | InvoiceStatus | Draft, Sent, Paid, Overdue või Cancelled. |
| SystemUserId | int | Kohustuslik arve saaja kasutaja võõrvõti. |
| RegistrationId | int | Kohustuslik seos registreeringuga. |
| Payment | Payment? | Arvega seotud makse, kui see on tehtud. |

### Payment

| Omadus | Tüüp | Reeglid ja tähendus |
|---|---|---|
| Id | int | Primaarvõti. |
| PaymentDate | DateTime | Kohustuslik makse aeg. |
| Amount | decimal | 0 kuni 100 000 000. |
| Status | PaymentStatus | Pending, Completed, Failed või Refunded. |
| PaymentMethod | string | Kohustuslik makseviis, kuni 50 märki. |
| SystemUserId | int | Kohustuslik maksja kasutaja võõrvõti. |
| InvoiceId | int | Kohustuslik arve võõrvõti. |

### EventFile

| Omadus | Tüüp | Reeglid ja tähendus |
|---|---|---|
| Id | int | Primaarvõti. |
| FileName | string | Kohustuslik faili nimi, kuni 255 märki. |
| FilePath | string | Kohustuslik serveri failitee, kuni 1000 märki. |
| UploadedAt | DateTime | Üleslaadimise aeg. |
| EventId | int | Kohustuslik seos üritusega. |

## Enum-tüübid

| Enum | Väärtused |
|---|---|
| RegistrationStatus | Pending, Confirmed, Cancelled |
| InvoiceStatus | Draft, Sent, Paid, Overdue, Cancelled |
| PaymentStatus | Pending, Completed, Failed, Refunded |

## Seosed

- Ühel üritusel võib olla mitu registreeringut; iga registreering kuulub ühele üritusele.
- Ühel kliendil võib olla mitu registreeringut; iga registreering kuulub ühele kliendile.
- Ühel üritusel võib olla mitu faili; iga fail kuulub ühele üritusele.
- Üks registreering võib olla seotud ühe arvega.
- Ühele kasutajale saab väljastada mitu arvet ja kasutaja võib teha mitu makset.
- Iga makse kuulub ühele arvele; arvel võib olla makse.

## Andmekaitse API-s

Admini loendid ja detailpäringud tagastavad DTO-sid, mitte EF Core'i mudeleid. Kasutajate DTO-d ei sisalda `PasswordHash` välja. Public API päringud piiravad profiili, registreeringud, arved ja maksed sisselogitud kasutajaga seotud andmetega.

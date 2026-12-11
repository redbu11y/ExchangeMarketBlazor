# ExchangeMarket.Web

Blazor web app (.NET 10) frontend for exchgangeMarket API fra del 1. Appen har ingen egen database da alt går igjennom APIet.

## Run

1. Start `ExchangeMarket.Api` ([Localhost](https://localhost:7124))
2. Start `ExchangeMarket.Web` igjennom https profilen.
3. Åpne `https://localhost:7266`

## Brukere 
Brukerinnlogging er seedet til følgende.

| Brukernavn     | Passord      | Navn        | Rolle     |
| -------------- | ------------ | ----------- | --------- |
| admin@brukt.no | Admin123!    | Admin       | AdminRole |
| ola@brukt.no   | Bruker123!   | Ola Bruker  | UserRole  |
| kari@brukt.no  | Bruker1234!  | Kari Bruker | UserRole  |
| per@brukt.no   | Bruker12345! | Per Bruker  | UserRole  |

Tilbakestilling av data gjørest igjennom API dra del 1 ved å bygge databasen på nytt.

## Render modes

| Side                                                 | Modus                   |
| ---------------------------------------------------- | ----------------------- |
| Søk, oppføringsdetaljer, logg inn/registrer          | Static  SSR             |
| Tilbudsskjema, favorittknapp                         | Interactive Server      |
| Mine oppføringer, Mine tilbud, Kategoriadministrator | Interactive Server      |
| Selg/rediger oppføring                               | Interactive Auto        |
| Markedsstatistikk                                    | Interactive WebAssembly |
Se dokumentasjon for begreunnelser og design, samt problemer. 

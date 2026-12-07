# Week 5 - Spelregels

Mijn spel heet Quiz Challenge.

## Bewegen

- De speler begint op level 1.
- De speler kan steeds één level verder gaan.
- Er zijn in totaal 10 levels.
- De API bepaalt het nieuwe level en de ruimte.

## Ruimtes

- Level 1, 2, 4, 5, 7 en 8: normale ruimte.
- Level 3, 6 en 9: rustplaats.
- Level 10: uitgang.

## Gezondheid

- De speler begint met 100 gezondheid.
- Bij een rustplaats wordt de gezondheid hersteld tot 100.
- De gezondheid mag niet hoger worden dan de maximale waarde.

## Einde van het spel

- Bij level 10 bereikt de speler de uitgang.
- De game is dan afgelopen en gewonnen.
- Een afgelopen game kan nog bekeken worden.
- Een afgelopen game mag niet meer bewegen.

## Fouten

- Een onbekend game-ID geeft een foutmelding.
- Een beëindigde game mag geen nieuwe acties uitvoeren.

## Database

- Na iedere beweging worden het level, de ruimte
  en de nieuwe toestand opgeslagen in MySQL.

## Seeding

- Ik gebruik deze week nog geen vijanden.
- Daarom zijn er nog geen vaste vijandgegevens nodig.
- De toestand van iedere speler wordt apart opgeslagen.

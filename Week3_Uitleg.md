# Week 3 – Verdeling van taken

Bij mijn Quiz Challenge-game heeft elk onderdeel een eigen taak.

- **Console:** Vraagt de spelernaam, toont de quizvragen en leest de antwoorden.
- **Controller:** Ontvangt de verzoeken van de console en stuurt een antwoord terug.
- **GameService:** Controleert de spelernaam en maakt een nieuw spel.

## Toekomstige functies

- **Spel starten:** De speler vult een naam in. De API controleert de naam en start een nieuw spel.
- **Vraag beantwoorden:** De console stuurt het gekozen antwoord naar de API. De service controleert of het antwoord goed is.
- **Score bijwerken:** De service geeft punten bij een goed antwoord en haalt een leven weg bij een fout antwoord.

Ik gebruik voorlopig één GameService, omdat mijn game niet zo ingewikkeld is. Later kan ik de functies verdelen over meerdere services.

Bij mijn quiz zijn er geen bewegingen of gevechten. Daarom gebruik ik vragen beantwoorden en punten verdienen als spelacties.

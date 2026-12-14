
namespace RPG_Console;

// DTO's voor communicatie met de API

public record StatusDto(string Message);

public record SpelInfoDto(
    string Titel,
    string Omschrijving,
    int AantalVragen
);

public record QuizVraagDto(
    int Id,
    string Vraag,
    string[] Antwoorden,
    int JuistAntwoord
);

// Nieuw spel starten
public record StartGameRequestDto(string PlayerName);

// Gegevens terugkrijgen vanuit de API
public record GameResponseDto(
    int Id,
    string CurrentLocation,
    string Message,
    string PlayerName,
    int Score,
    int Lives,
    int CurrentQuestion,
    bool JokerUsed,

    // Week 5: level, ruimte en gezondheid
    int CurrentLevel,
    string CurrentRoomType,
    int Health,
    int MaxHealth,
    bool IsFinished,
    bool IsWon
);

// Week 4: quizvoortgang versturen
public record UpdateGameRequestDto(
    int Score,
    int Lives,
    int CurrentQuestion,
    bool JokerUsed
);

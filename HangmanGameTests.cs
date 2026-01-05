/// <summary>
/// Diese Testklasse soll das Anwenden von TDD üben. Informiere dich ggf. vor Beginn kurz im Internet über die Grundidee von TDD!
/// Ablauf:
///   * Hol diese Testklasse in ein xUnit-Testprojekt. Sie dürfte nicht kompilieren, da es die Klasse "HangmanGame" noch nicht gibt.
///   * Implementiere eine Klasse HangmanGame mit einem Konstruktor, der das Lösungswort als Parameter entgegen nimmt, sowie
///     einer "Current"-Property, die erstmal nur einen leeren String ausgibt.
///     Der Test sollte kompilieren, aber fehlschlagen (rot werden).
///   * Implementiere die Current-Property so, dass sie das maskierte Lösungswort (Bindestriche) ausgibt.
///     Der Test sollte grün werden.
///   * Nun nimmst du dir jeweils die nächste Testmethode vor: Einkommentieren, sie wird vermutlich nicht kompilieren.
///     Du implementierst die vorgegebene Signatur und das gewünschte Verhalten, bis alle Tests wieder grün sind.
///
/// Abschlussaufgabe:
/// Räume deine Implementation zum Schluss auf und verbessere sie (lesbar machen, auf Fehler prüfen).
/// Wenn alle Tests grün bleiben, weißt du, dass alle geforderten Anforderungen erfüllt bleiben!
/// Schreibe weitere eigene Tests:
///   - Was passiert, wenn man Zeichen rät, die keine Buchstaben sind? (z.B. ein Fragezeichen).
///   - Was passiert, wenn man einen Buchstaben einmal in Kleinschreibung und einmal in Großschreibung rät? Soll das so sein?
///   - Was passiert, wenn ich nach einem Sieg weiter rate? Soll das so sein?
///   - ...
///
/// Solltest du in deiner Implementation durch Ausprobieren einen Fehler finden: Fixe ihn **NICHT** direkt!
/// Schreibe einen Test, der deinen Fehlerfall darstellt - er sollte rot werden. Fixe danach den Fehler.
/// </summary>
public class HangmanGameTests
{
    [Fact]
    public void HangmanGame_NewGame()
    {
        var game = new HangmanGame("Zebrastreifen");
        var current = game.Current;

        Assert.Equal("-------------", current);
    }

    //[Fact]
    //public void HangmanGame_GuessCharacter()
    //{
    //    var game = new HangmanGame("Zebrastreifen");
    //    game.Guess('a');

    //    Assert.Equal("----a--------", game.Current);
    //}

    //[Fact]
    //public void HangmanGame_CountWrongGuesses()
    //{
    //    var game = new HangmanGame("Zebrastreifen");
    //    game.Guess('x');
    //    game.Guess('y');
    //    game.Guess('z');

    //    Assert.Equal(2, game.WrongGuesses);
    //}

    //[Fact]
    //public void HangmanGame_IsSolved()
    //{
    //    var game = new HangmanGame("Zebrastreifen");
    //    game.Guess('z');
    //    game.Guess('e');
    //    game.Guess('b');
    //    game.Guess('r');
    //    game.Guess('a');
    //    game.Guess('s');
    //    game.Guess('t');
    //    game.Guess('i');
    //    game.Guess('f');
    //    Assert.False(game.IsSolved);

    //    game.Guess('n');
    //    Assert.True(game.IsSolved);
    //}

    ///// <summary>
    ///// IsLost sollte true ausgeben, wenn mehr als fünf Fehlversuche vorliegen
    ///// </summary>
    //[Fact]
    //public void HangmanGame_IsLost()
    //{
    //    var game = new HangmanGame("Zebrastreifen");
    //    game.Guess('x');
    //    game.Guess('y');
    //    game.Guess('g');
    //    game.Guess('p');
    //    game.Guess('u');
    //    Assert.False(game.IsLost);

    //    game.Guess('k');
    //    Assert.True(game.IsLost);
    //}

    ///// <summary>
    ///// Guess sollte einen Fehler verursachen, wenn ich bei verlorenem Spiel weiterrate
    ///// </summary>
    //[Fact]
    //public void HangmanGame_Guess_AlreadyLost()
    //{
    //    var game = new HangmanGame("Zebrastreifen");
    //    game.Guess('x');
    //    game.Guess('y');
    //    game.Guess('g');
    //    game.Guess('p');
    //    game.Guess('u');
    //    game.Guess('k');
        
    //    Assert.True(game.IsLost);

    //    Assert.Throws<Exception>(() => { game.Guess('z'); });
    //}
}

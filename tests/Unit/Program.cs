int checks = 0;
void Check(bool condition, string message)
{
    checks++;
    if (!condition) throw new Exception(message);
}

for (int correctMask = 1; correctMask < 8; correctMask++)
{
    for (int selectedMask = 0; selectedMask < 8; selectedMask++)
    {
        List<Option> answers = new List<Option>();
        for (int i = 0; i < 3; i++)
            answers.Add(new Option(i, "Odpoveď", "", (correctMask >> i) & 1, (selectedMask & (1 << i)) != 0));
        int expected = correctMask == selectedMask ? 1 : (correctMask & selectedMask) != 0 ? 0 : -1;
        Check(AnswerEvaluator.Evaluate(answers, 1, "") == expected, "Vyhodnotenie výberu");
        ActualQuestion copy = new ActualQuestion(1, 1, 1, "Test", "", answers);
        Check(Enumerable.Range(0, 3).All(i => !copy.GetQuestionResponseOptionAt(i).Selected), "Nový pokus bez starého výberu");
        copy.GetQuestionResponseOptionAt(0).AnswerText = "Zmena";
        Check(answers[0].AnswerText == "Odpoveď", "Oddelenie možností medzi pokusmi");
    }
}

List<Option> textAnswers = new List<Option> { new Option(1, "Správne", "", 1), new Option(2, "Nesprávne", "", 0) };
Check(AnswerEvaluator.Evaluate(textAnswers, 2, "  SPRÁVNE ") == 1, "Text bez ohľadu na veľkosť písmen");
Check(AnswerEvaluator.Evaluate(textAnswers, 2, "Nesprávne") == -1, "Nesprávny text");
Check(AnswerEvaluator.Evaluate(textAnswers, 2, null) == -1, "Prázdny text");
Check(AnswerEvaluator.Evaluate(new List<Option>(), 1, "") == 0, "Prázdne možnosti");
GameProgress progress = new GameProgress();
Check(progress.CanEnter(1) && !progress.CanEnter(2), "Počiatočné odomknutie");
progress.Set(2, 4, 6);
progress.Set(1, 1, 3);
Check(!progress.CanEnter(2), "Nepárny počet otázok vyžaduje aspoň polovicu");
progress.Set(1, 2, 3);
Check(progress.CanEnter(2) && progress.CanEnter(3), "Skóre podľa ID hry");
Check(progress.TotalPoints == 6, "Súčet bodov");
Check(!progress.CanEnter(4) && !progress.CanEnter(5), "Nedokončené hry sú zamknuté");
progress.Clear();
Check(progress.TotalPoints == 0 && !progress.CanEnter(2), "Vymazanie postupu");
bool rejected = false;
try { progress.Set(0, 1, 2); } catch (ArgumentOutOfRangeException) { rejected = true; }
Check(rejected, "Neplatné ID hry");
string route = ApiRoutes.Build("http://localhost:3000/", "rpc/test", "meno", "a&b #?", "text", "číslo");
Check(route.Contains("a%26b%20%23%3F") && route.Contains("%C4%8D"), "Kódovanie parametrov URL");
rejected = false;
try { ApiRoutes.Build("file:///tmp/", "test"); } catch (ArgumentException) { rejected = true; }
Check(rejected, "Povolené iba HTTP API");
Player player = new Player();
DemoData.SetPlayer(player);
for (int game = 1; game <= 3; game++)
{
    DemoData.SetQuestions(player.Test, game);
    Check(player.Test.otazky.Count == 3, "Otázky sa nehromadia");
    Check(player.Test.otazky.Select(question => question.Otazka_id).Distinct().Count() == 3, "Jedinečné otázky");
    Check(player.Test.otazky.All(question => question.odpovede.Count == 3), "Ukážkové možnosti");
    Check(player.Test.LearningTextList.Count == 3, "Materiály zostávajú načítané");
}
Console.WriteLine($"PASS: {checks} kontrol");

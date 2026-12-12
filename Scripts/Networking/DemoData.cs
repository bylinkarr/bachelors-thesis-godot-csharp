using System.Collections.Generic;

public static class DemoData
{
    public static void SetPlayer(Player player)
    {
        player.UserName = "demo";
        player.PlayerName = "Ukážkový";
        player.PlayerSecondName = "hráč";
        player.Admin = 0;
        player.Test.Test_id = 1;
        player.Test.TestName = "Základy programovania";
        player.Test.LearningTextList = new List<Material>
        {
            new Material { Id = 1, Tema = "Premenné", UcebnyText = "Premenná uchováva hodnotu. Typ int predstavuje celé číslo, string text a bool logickú hodnotu." },
            new Material { Id = 2, Tema = "Podmienky", UcebnyText = "Podmienka if vyberá vetvu programu. Hodnoty true a false predstavujú pravdu a nepravdu." },
            new Material { Id = 3, Tema = "Cykly", UcebnyText = "Cyklus opakuje príkazy. Pole ukladá viac hodnôt rovnakého typu a jeho prvý index je 0." }
        };
    }

    public static void SetQuestions(Test test, int game)
    {
        test.clearAll();
        string[] texts = { "Ktorý typ predstavuje celé číslo?", "Ktorá hodnota znamená pravdu?", "Aký je prvý index poľa?" };
        string[][] answers = { new[] { "int", "string", "bool" }, new[] { "true", "false", "null" }, new[] { "0", "1", "2" } };
        for (int i = 0; i < texts.Length; i++)
        {
            Otazky question = new Otazky(game * 100 + i, texts[i], 1, 1);
            for (int j = 0; j < answers[i].Length; j++)
                question.odpovede.Add(new Option(i * 3 + j, answers[i][j], "", j == 0 ? 1 : 0));
            test.otazky.Add(question);
        }
    }
}

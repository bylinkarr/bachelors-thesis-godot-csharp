using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class ApiRunner : Node
{
    private Main main;
    private Requests requests;
    private string failure;
    private int scoresLoaded;
    private int checks;
    private int materialStatus = -1;

    public override async void _Ready()
    {
        try
        {
            if (System.Environment.GetEnvironmentVariable("LEARNING_QUEST_API_TEST") != "1")
                throw new InvalidOperationException("Pre test so zápisom do skúšobnej DB nastav LEARNING_QUEST_API_TEST=1.");
            await Frames(3);
            main = GetNode<Main>("/root/Main");
            main.CurrentScene = null;
            requests = GetNode<Requests>("/root/Requests");
            Check(!requests.DemoEnabled, "Predvolený režim používa server");
            requests.Connect(nameof(Requests.RequestFailed), this, nameof(OnFailure));
            requests.Connect(nameof(Requests.GetScore), this, nameof(OnScore));
            requests.Connect(nameof(Requests.MaterialAdd), this, nameof(OnMaterial));
            requests.Request(Requests.TypesApi.TypeGetUser, new List<string> { "student", "student" });
            await Until(() => main.User.UserName == "student");
            Check(main.User.Admin == 0, "Prihlásenie cez databázu");
            requests.Request(Requests.TypesApi.TypeGetTest, new List<string> { main.User.UserName });
            await Until(() => main.User.Test.Test_id > 0);
            requests.Request(Requests.TypesApi.TypeGetAllMaterialsTest, new List<string> { main.User.Test.Test_id.ToString() });
            await Until(() => requests.Materials.Count == 3);
            main.User.Test.LearningTextList = requests.Materials;
            Check(requests.Materials.Count == 3, "Učebné materiály z DB");
            Material material = requests.Materials[0];
            requests.Post(Requests.TypesApi.TypePostMaterial, new List<string> { material.Id.ToString() },
                JSON.Print(new Godot.Collections.Dictionary { { "ucebny_text", material.UcebnyText } }));
            await Until(() => materialStatus >= 0);
            Check(materialStatus == 1, "Potvrdenie úpravy materiálu");
            materialStatus = -1;
            requests.Post(Requests.TypesApi.TypePostMaterialToTest, new List<string>(),
                JSON.Print(new Godot.Collections.Dictionary
                {
                    { "param1", material.Id }, { "param2", main.User.Test.Test_id },
                    { "param4", material.UcebnyText }, { "param5", material.Tema }
                }));
            await Until(() => materialStatus >= 0);
            Check(materialStatus == 2, "Odmietnutie duplicitného priradenia materiálu");

            for (int game = 1; game <= 3; game++)
            {
                main.Player.ActualGame = (MainCharacter.TypeGame)game;
                main.GotoScene("res://Scenes/game" + game + ".tscn");
                await Until(() => main.CurrentScene != null && main.CurrentScene.Filename.EndsWith("game" + game + ".tscn"));
                Check(main.User.Test.otazky.Count == 3, "Otázky cez HTTP");
                for (int question = 0; question < 3; question++)
                {
                    Check(main.NextQuestion(), "Ďalšia otázka");
                    for (int i = 0; i < main.CurrentQuestion.SizeOfquestionResponseOptions(); i++)
                    {
                        Option option = main.CurrentQuestion.GetQuestionResponseOptionAt(i);
                        option.Selected = option.IsCorrect == 1;
                    }
                    main.GivePoints();
                    main.GivePoints();
                }
                main.Player.ActualGame = MainCharacter.TypeGame.Game0;
                main.GotoScene("res://Scenes/main.tscn");
                await Until(() => scoresLoaded == game);
                Check(main.Progress.Get(game).Current == 3, "Body načítané späť z DB");
                Check(main.Points == main.Progress.TotalPoints && main.Points >= game * 3, "Celkové body po načítaní z DB");
            }
            main.Progress.Clear();
            requests.Request(Requests.TypesApi.TypeGetPoints, new List<string> { main.User.UserName, main.User.Test.Test_id.ToString() });
            await Until(() => scoresLoaded == 4);
            Check(main.Progress.TotalPoints == 9, "Trvalé uloženie bodov");
            GD.Print("PASS: " + checks + " kontrol lokálneho API a DB");
            GetTree().Quit();
        }
        catch (Exception error)
        {
            GD.PushError(error.ToString());
            GetTree().Quit(1);
        }
    }

    private void OnFailure(string message) { failure = message; }
    private void OnScore() { scoresLoaded++; }
    private void OnMaterial(int status) { materialStatus = status; }

    private async Task Until(Func<bool> ready)
    {
        DateTime deadline = DateTime.UtcNow.AddSeconds(15);
        while (!ready())
        {
            if (failure != null) throw new Exception(failure);
            if (DateTime.UtcNow > deadline) throw new TimeoutException("Odpoveď lokálneho API neprišla včas.");
            await Frames(1);
        }
    }

    private async Task Frames(int count)
    {
        for (int i = 0; i < count; i++) await ToSignal(GetTree(), "idle_frame");
    }

    private void Check(bool condition, string message)
    {
        checks++;
        if (!condition) throw new Exception(message);
    }
}

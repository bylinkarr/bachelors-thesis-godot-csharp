using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class SmokeRunner : Node
{
    private Main main;
    private Requests requests;
    private int checks;

    public override async void _Ready()
    {
        SetProcess(false);
        try
        {
            await Frames(3);
            main = GetNode<Main>("/root/Main");
            requests = GetNode<Requests>("/root/Requests");
            main.CurrentScene = null;
            requests.DemoEnabled = true;
            requests.Request(Requests.TypesApi.TypeGetUser, new List<string> { "", "" });
            await Frames(5);
            Check(main.User.UserName == "demo", "Ukážkový používateľ");
            requests.Request(Requests.TypesApi.TypeGetTest);
            requests.Request(Requests.TypesApi.TypeGetAllMaterialsTest, new List<string> { "1" });
            await Frames(5);
            Check(requests.Materials.Count == 3, "Fronta požiadaviek a materiály");
            for (int game = 1; game <= 3; game++)
            {
                main.Player.ActualGame = (MainCharacter.TypeGame)game;
                main.GotoScene("res://Scenes/game" + game + ".tscn");
                await Frames(10);
                Check(main.CurrentScene != null && main.CurrentScene.Filename.EndsWith("game" + game + ".tscn"), "Načítanie hry " + game);
                Check(main.User.Test.otazky.Count == 3, "Otázky pred spustením hry " + game);
                if (game > 1)
                {
                    Node slots = main.CurrentScene.GetNode("GameOn");
                    for (int i = 0; i < 3; i++) Check(slots.GetChild(i).GetChildCount() == 1, "Jedno miesto, jeden herný predmet");
                }
                main.Player.BlockEverything = true;
                for (int question = 0; question < 3; question++)
                {
                    if (game == 1)
                    {
                        Check(main.NextQuestion(), "Ďalšia otázka");
                        QAnsws choices = main.CurrentScene.GetNode<QAnsws>("GameOn/QAnsws");
                        Answs swords = main.CurrentScene.GetNode<Answs>("GameOn/Answs");
                        choices.Reset(); choices.Reset();
                        swords.Reset(); swords.Reset();
                        Check(choices.GetChild(0).GetChildCount() == 1, "Truhlice sa pri opakovaní nehromadia");
                        Check(swords.GetChild(0).GetChildCount() == 1, "Meče sa pri opakovaní nehromadia");
                    }
                    else
                    {
                        Dialog.questionare.ShowQuestionare();
                        Check(Dialog.questionare.GetNode<Popup>("Popup").Visible, "Dialóg otázky");
                        Check(Dialog.questionare.GetNode("Popup/HBoxContainer").GetChildCount() == 3, "Možnosti v dialógu");
                    }
                    main.CurrentQuestion.GetQuestionResponseOptionAt(0).Selected = true;
                    main.GivePoints();
                    main.GivePoints();
                    if (game > 1) Dialog.questionare.GetNode<Popup>("Popup").Hide();
                }
                Check(main.Progress.Get(game).Current == 3, "Bodovanie bez dvojitého odovzdania");
                Check(!main.NextQuestion(), "Koniec otázok");
                main.Player.ActualGame = MainCharacter.TypeGame.Game0;
                main.GotoScene("res://Scenes/main.tscn");
                await Frames(10);
                Check(main.Points == game * 3, "Návrat do hlavnej mapy");
            }
            main.Player.ActualGame = MainCharacter.TypeGame.GameNone;
            main.GotoScene("res://Scenes/Base.tscn");
            await Frames(10);
            Check(main.CurrentScene is Base, "Návrat do menu");
            GD.Print("PASS: " + checks + " kontrol v Godote");
            GetTree().Quit();
        }
        catch (Exception error)
        {
            GD.PushError(error.ToString());
            GetTree().Quit(1);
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

using Godot;
using System;
using System.Collections.Generic;

public class Main : Node
{
    public Node CurrentScene { get; set; }
    public ActualQuestion CurrentQuestion { get; set; }
    public bool AnimationProcess { get; set; }
    public MainCharacter Player;
    public int Points { get; set; }
    public Player User = new Player();
    public GameProgress Progress { get; } = new GameProgress();
    public bool FromBase = false;
    private Requests requests;
    private int counter;
    private int gamePoints;
    private PackedScene pendingScene;
    private bool changingScene;

    public override void _Ready() { CallDeferred(nameof(Initialize)); }

    public void Initialize()
    {
        CurrentScene = GetTree().CurrentScene;
        Player = GetNode<MainCharacter>("/root/MainCharacter");
        requests = GetNode<Requests>("/root/Requests");
        requests.Connect(nameof(Requests.QuestionsAndAnswersLoaded), this, nameof(OnQuestionsLoaded));
        requests.Connect(nameof(Requests.RequestFailed), this, nameof(OnRequestFailed));
    }

    public void GotoScene(string path)
    {
        if (changingScene) return;
        changingScene = true;
        CallDeferred(nameof(DeferredGotoScene), path);
    }

    public void DeferredGotoScene(string path)
    {
        pendingScene = ResourceLoader.Load<PackedScene>(path);
        if (pendingScene == null)
        {
            changingScene = false; GD.PushError("Scéna sa nedá načítať: " + path); return;
        }
        if (Player.ActualGame >= MainCharacter.TypeGame.Game1 && Player.ActualGame <= MainCharacter.TypeGame.Game3)
        {
            requests.Request(Requests.TypesApi.TypeGetQuestionsWithAnswerByGame,
                new List<string> { User.Test.Test_id.ToString(), ((int)Player.ActualGame).ToString() });
            return;
        }
        ShowPendingScene();
        if (Player.ActualGame == MainCharacter.TypeGame.Game0)
            requests.Request(Requests.TypesApi.TypeGetPoints, new List<string> { User.UserName, User.Test.Test_id.ToString() });
    }

    private void OnQuestionsLoaded()
    {
        if (pendingScene == null) return;
        if (User.Test.otazky.Count == 0) { OnRequestFailed("Pre túto hru nie sú dostupné otázky."); return; }
        int game = (int)Player.ActualGame;
        int capacity = game == 2 ? 5 : game == 3 ? 6 : int.MaxValue;
        if (User.Test.otazky.Count > capacity || (game == 1 && User.Test.otazky.Exists(question => question.odpovede.Count > 3)))
        {
            OnRequestFailed("Otázky presahujú kapacitu hernej mapy."); return;
        }
        counter = 0; gamePoints = 0;
        Points = Progress.TotalPoints - Progress.Get((int)Player.ActualGame).Current;
        CurrentQuestion = null;
        ShowPendingScene();
    }

    private void ShowPendingScene()
    {
        Node next = pendingScene.Instance();
        pendingScene = null;
        Player.SetZeroPosition(); Player.BlockEverything = false; Player.BlockMovementLR(false); AnimationProcess = false;
        if (IsInstanceValid(CurrentScene)) CurrentScene.QueueFree();
        CurrentScene = next;
        GetTree().Root.AddChild(CurrentScene);
        GetTree().CurrentScene = CurrentScene;
        changingScene = false;
    }

    private void OnRequestFailed(string message)
    {
        bool loadingGame = pendingScene != null;
        pendingScene = null; changingScene = false;
        if (loadingGame && Player != null) Player.ActualGame = MainCharacter.TypeGame.Game0;
        if (CurrentScene is Base menu) menu.ShowError(message); else GD.PushWarning(message);
    }

    public bool NextQuestion()
    {
        if (counter >= User.Test.otazky.Count) return false;
        Otazky question = User.Test.otazky[counter++];
        CurrentQuestion = new ActualQuestion(question.Otazka_id, User.Test.Test_id, question.TypOdpovede, question.TextOtazky, "", question.odpovede);
        return true;
    }

    public void GivePoints()
    {
        if (CurrentQuestion == null || CurrentQuestion.Answered) return;
        int delta = AnswerEvaluator.Evaluate(GetAnswers(), CurrentQuestion.GetQuestionType(), CurrentQuestion.SubmittedText);
        CurrentQuestion.Answered = true;
        Points += delta; gamePoints += delta;
        Progress.Set((int)Player.ActualGame, gamePoints, User.Test.otazky.Count);
        Godot.Collections.Dictionary data = new Godot.Collections.Dictionary
        {
            { "id_test", User.Test.Test_id }, { "id_otazka", CurrentQuestion.GetQuestionId() },
            { "id_user", User.UserName }, { "spravnost", delta == 1 ? 1 : 0 },
            { "datum_odpovede", DateTime.UtcNow.ToString("o") }
        };
        requests.Post(Requests.TypesApi.TypePostZodpovedanaOtazka, new List<string>(), JSON.Print(data));
    }

    private IEnumerable<Option> GetAnswers()
    {
        for (int i = 0; i < CurrentQuestion.SizeOfquestionResponseOptions(); i++) yield return CurrentQuestion.GetQuestionResponseOptionAt(i);
    }
}

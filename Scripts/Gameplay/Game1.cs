using Godot;

public class Game1 : Node2D
{
    private Main main;
    public override void _Ready()
    {
        main = GetNode<Main>("/root/Main");
        GetNode<Requests>("/root/Requests").Connect(nameof(Requests.GetScore), this, nameof(PointsGame));
        main.Player.SetCamera(false); main.Player.SetLight(false); PointsGame();
    }
    private void _on_Button_button_up()
    {
        main.Player.Hide(); main.Player.ActualGame = MainCharacter.TypeGame.GameNone;
        main.GotoScene("res://Scenes/Base.tscn");
    }
    private void PointsGame()
    {
        main.Points = main.Progress.TotalPoints;
        GetNode<Label>("Label").Text = "Body: " + main.Points;
        for (int game = 1; game <= 3; game++)
        {
            GameProgress.Score score = main.Progress.Get(game);
            GetNode<Label>("Door" + game + "/Label").Text = score.Current + "/" + score.Total;
        }
    }
}

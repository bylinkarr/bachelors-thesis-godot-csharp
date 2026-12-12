using Godot;
using System.Linq;

public class LeftDoor : Node2D
{
    private bool hasEnteredDoor;
    private Main main;
    public override void _Ready() { main = GetNode<Main>("/root/Main"); }

    private bool CanExit()
    {
        return main.User.Test.otazky.Count == 0 ||
            (main.CurrentQuestion != null && main.CurrentQuestion.Answered &&
             main.User.Test.otazky.Last().Otazka_id == main.CurrentQuestion.GetQuestionId());
    }

    public override void _Process(float delta)
    {
        if (!hasEnteredDoor || !CanExit() || !Input.IsActionJustPressed("enter")) return;
        main.Player.SetCamera(false);
        main.Player.SetLight(false);
        main.Player.ActualGame = MainCharacter.TypeGame.Game0;
        main.GotoScene("res://Scenes/main.tscn");
    }

    private void _on_Area2D_body_entered(object body)
    {
        if (!(body is MainCharacter)) return;
        hasEnteredDoor = true;
        GetNode<Label>("Label").Visible = !CanExit();
    }

    private void _on_Area2D_body_exited(object body)
    {
        if (!(body is MainCharacter)) return;
        hasEnteredDoor = false;
        GetNode<Label>("Label").Hide();
    }
}

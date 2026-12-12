using Godot;

public class GameDoor : Node2D
{
    [Export] public int GameNumber = 1;
    private bool hasEnteredDoor;
    private Main main;
    private Label status;
    public override void _Ready()
    {
        main = GetNode<Main>("/root/Main");
        status = GetNodeOrNull<Label>("Label2");
    }
    public override void _Process(float delta)
    {
        bool available = main.Progress.CanEnter(GameNumber);
        if (status != null) status.AddColorOverride("font_color", available ? new Color("#85F4E4") : new Color("#555555"));
        if (!hasEnteredDoor || !available || !Input.IsActionJustPressed("enter")) return;
        main.Player.ActualGame = (MainCharacter.TypeGame)GameNumber;
        main.GotoScene("res://Scenes/game" + GameNumber + ".tscn");
    }
    private void _on_Area2D_body_entered(object body) { if (body is MainCharacter) hasEnteredDoor = true; }
    private void _on_Area2D_body_exited(object body) { if (body is MainCharacter) hasEnteredDoor = false; }
}

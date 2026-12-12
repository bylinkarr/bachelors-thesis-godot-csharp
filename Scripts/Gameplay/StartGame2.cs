using Godot;
using System;
using System.Linq;

public class StartGame2 : Node2D
{
    public override void _Ready()
    {
        Main main = GetNode<Main>("/root/Main");
        main.Player.SetCamera(true);
        main.Player.SetLight(true);
        GetNode<Label>("/root/MainCharacter/CanvasLayer/Label").Text = "Body: " + main.Points;
        LoadCrates();
        Dialog.dialog.SetText(main.User.Test.LearningTextList.ElementAtOrDefault(1)?.UcebnyText ?? "");
        Dialog.dialog.ShowDialog();
    }

    public void LoadCrates()
    {
        Main main = GetNode<Main>("/root/Main");
        PackedScene scene = ResourceLoader.Load<PackedScene>("res://Scenes/Crate.tscn");
        for (int i = 0; i < main.User.Test.otazky.Count; i++)
        {
            GetChild(i).AddChild(scene.Instance());
        }
    }
}

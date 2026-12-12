using Godot;
using System;

public class CrateScript : Node2D
{

    private void _on_Area2D_body_entered(object body)
    {
        var main = (Main)GetNode("/root/Main");

        if (body is MainCharacter && !main.Player.BlockEverything)
        {

            Dialog.questionare.ShowQuestionare();
        }
    }

    private void _on_Area2D_body_exited(object body)
    {
        if (body is MainCharacter) QueueFree();
    }
}

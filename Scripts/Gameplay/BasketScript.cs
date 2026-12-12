using Godot;
using System;

public class BasketScript : Node2D
{

    private void _on_Area2D_body_entered(object body)
    {
        var mainCharacter = (MainCharacter)GetNode("/root/MainCharacter");
        if (body is MainCharacter && !GetNode<Main>("/root/Main").Player.BlockEverything)
        {

            Dialog.questionare.ShowQuestionare();
        }
    }

    private void _on_Area2D_body_exited(object body)
    {
        if (body is MainCharacter) QueueFree();
    }
}

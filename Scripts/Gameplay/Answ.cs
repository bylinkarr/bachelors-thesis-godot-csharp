using Godot;
using System;

public class Answ : Node2D
{
    private int speed = 150;
    public bool Start { get; set; }
    private string mQuestion;

    public override void _Process(float delta)
    {
        if (Start)
            this.Position += Transform.y * delta * speed;

    }
    private void _on_Area2D_body_entered(object body)
    {

        QueueFree();
    }

    private void _on_Area2D_area_entered(object area)
    {
        QueueFree();
    }

    public void SetQuestion(string question)
    {
        mQuestion = question;
    }
}

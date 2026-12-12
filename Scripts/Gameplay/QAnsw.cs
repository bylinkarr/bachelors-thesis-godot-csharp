using Godot;
using System;

public class QAnsw : Node2D
{
    public bool InZone { get; set; }
    public int Identificator { get; set; }
    public bool IsCorrect { get; set; }
    public Option Option { get; set; } = null;
    private Texture chest;
    private Texture chestSelected;
    [Signal]
    public delegate void Clicked(int identificar);
    public override void _Ready()
    {
        chest = ResourceLoader.Load("res://images/Decor_Chest.png") as Texture;
        chestSelected = ResourceLoader.Load("res://images/Decor_Chest_Selected.png") as Texture;

    }
    public override void _Process(float delta)
    {
        if (InZone && Input.IsActionJustPressed("jump"))
        {
            if (Option != null)
            {
                if (Option.Selected)
                {
                    Option.Selected = false;
                    GetNode<Sprite>("Sprite").Texture = chest;

                }
                else
                {
                    Option.Selected = true;
                    GetNode<Sprite>("Sprite").Texture = chestSelected;

                }
            }
            GetNode<Popup>("Control/Popup").Hide();

        }
        var main = (Main)GetNode("/root/Main");
        if (InZone && Option != null && Input.IsActionJustPressed("enter"))
        {
            Option.Selected = true;
            GetNode<Sprite>("Sprite").Texture = chestSelected;
            LineEdit ed = GetNode<LineEdit>("Control/Popup/TextEdit");

            if (ed.Visible)
            {
                main.CurrentQuestion.SubmittedText = ed.Text;
            }
            EmitSignal(nameof(Clicked), Identificator);

            ed.Visible = false;
            GetNode<Popup>("Control/Popup").Hide();
        }

    }

    private void _on_Area2D_body_entered(object body)
    {
        if (body is KinematicBody2D)
        {
            if (body is MainCharacter)
            {
                ShowAnswPop();
                InZone = true;
            }
        }
    }

    private void _on_Area2D_body_exited(object body)
    {
        if (body is KinematicBody2D)
        {
            if (body is MainCharacter)
            {
                GetNode<Popup>("Control/Popup").Hide();
                InZone = false; ;
            }
        }
    }
    private void _on_Area2D_area_entered(object area)
    {
        var main = (Main)GetNode("/root/Main");
        main.AnimationProcess = false;
        QueueFree();

    }

    private void ShowAnswPop()
    {
        GetNode<Popup>("Control/Popup").Popup_();
        var main = (Main)GetNode("/root/Main");
        var label = GetNode<Label>("Control/Popup/Label");
        var image = GetNode<TextureRect>("Control/Popup/TextureRect");
        LineEdit ed = GetNode<LineEdit>("Control/Popup/TextEdit");

        ed.Visible = false;
        switch (main.CurrentQuestion.GetQuestionType())
        {
            case 1:
                label.Text = Option.AnswerText;
                break;
            case 2:
                ed.Visible = true;
                break;
            case 3:
                image.Texture = AnswerImage.Load(Option.Image);
                image.SetPosition(new Vector2());

                break;
            default:
                break;
        }
        InZone = true;
    }
}

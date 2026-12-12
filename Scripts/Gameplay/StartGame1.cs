using Godot;
using System;
using System.Linq;

public class StartGame1 : Node2D
{
    private int counter = 0;
    private int maxCounter = 3;
    private bool visibilityNotSet = true;
    private Main main;

    public override void _Ready()
    {
        GetNode<Node2D>("Wall").Visible = false;
        GetNode<Node2D>("Wall2").Visible = false;
        main = (Main)GetNode("/root/Main");

        main.AnimationProcess = true;
        main.CurrentScene.GetNode<Label>("GameOn/QuestionV/Control/Label2").Text = "Body: " + main.Points;
        Dialog.dialog.SetText(main.User.Test.LearningTextList.ElementAtOrDefault(0)?.UcebnyText ?? "");
        Dialog.dialog.ShowDialog();

    }

    public override void _Process(float delta)
    {
        if (!visibilityNotSet && !main.AnimationProcess && counter != maxCounter && main.NextQuestion())
        {
            NextQuestion();
            main.AnimationProcess = true;
            var player = (MainCharacter)GetNode("/root/MainCharacter");
            player.BlockMovementLR(false);
        }
        if (counter == maxCounter && !main.AnimationProcess)
        {
            GetNode<Node2D>("Wall").Visible = false;
            GetNode<Node2D>("Wall2").Visible = false;
            var player = (MainCharacter)GetNode("/root/MainCharacter");
            player.BlockMovementLR(false);
        }

    }

    private void _on_Area2D_body_entered(object body)
    {
        if (body is KinematicBody2D)
        {
            if (visibilityNotSet)
            {
                GetNode<Node2D>("Wall").Visible = true;
                GetNode<Node2D>("Wall2").Visible = true;
                maxCounter = main.User.Test.otazky.Count;
                if (main.NextQuestion()) NextQuestion();
                visibilityNotSet = false;
            }
        }
    }

    private void _on_QAnsws_ClickedAndUnderAnsw()
    {
        GetNode<Panel>("QuestionV/Control/Popup").Visible = false;
        GetNode<Answs>("Answs").SetStart();
        main.GivePoints();
        main.CurrentScene.GetNode<Label>("GameOn/QuestionV/Control/Label2").Text = "Body: " + main.Points;
    }
    public void NextQuestion()
    {
        if (counter != maxCounter)
        {
            GetNode<Answs>("Answs").Reset();
            GetNode<QAnsws>("QAnsws").Reset();
            GetNode<Panel>("QuestionV/Control/Popup").Visible = true;
            GetNode<Label>("QuestionV/Control/Popup/Label").Text = main.CurrentQuestion.GetQuestionText();
            counter++;
        }
    }

}

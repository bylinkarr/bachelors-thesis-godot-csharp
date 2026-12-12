using Godot;
using Godot.Collections;
using System;
using System.Linq;

public class QAnsws : Node2D
{
    private bool loaded = false;
    private Array<QAnsw> listOfAnsw = new Array<QAnsw>();
    [Signal]
    public delegate void ClickedAndUnderAnsw();

    public bool GetLoaded()
    {
        return loaded;
    }

    public void Reset()
    {
        loaded = false;
        foreach (Node slot in GetChildren())
        {
            foreach (Node child in slot.GetChildren())
            {
                slot.RemoveChild(child);
                child.QueueFree();
            }
        }
        listOfAnsw.Clear();
        var main = (Main)GetNode("/root/Main");
        for (int i = 0; i < main.CurrentQuestion.SizeOfquestionResponseOptions(); i++)
        {
            PackedScene qAnswScene = ResourceLoader.Load("res://Scenes/QAnsw.tscn") as PackedScene;
            QAnsw qAnsw = qAnswScene.Instance() as QAnsw;
            Option option = main.CurrentQuestion.GetQuestionResponseOptionAt(i);
            GetChild(i).AddChild(qAnsw);
            qAnsw.Position = new Vector2();
            qAnsw.Option = option;
            qAnsw.Identificator = i;
            qAnsw.Connect("Clicked", this, "itemHit");
            listOfAnsw.Add(qAnsw);

        }

        loaded = true;

    }

    public void itemHit(int identificar)
    {
        if (identificar < 0 || identificar >= listOfAnsw.Count) return;
        MainCharacter character = (MainCharacter)GetNode("/root/MainCharacter");
        character.GlobalPosition = new Vector2(listOfAnsw.ElementAt(identificar).GlobalPosition.x - 60, character.GlobalPosition.y);
        character.BlockMovementLR(true);
        listOfAnsw.Clear();
        EmitSignal(nameof(ClickedAndUnderAnsw));

    }
}

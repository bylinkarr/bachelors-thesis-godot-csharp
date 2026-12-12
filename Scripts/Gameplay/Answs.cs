using Godot;
using System;

public class Answs : Node2D
{

    private bool loaded = false;

    public bool GetLoaded()
    {
        return loaded;
    }

    public void SetStart()
    {
        var main = (Main)GetNode("/root/Main");
        for (int i = 0; i < main.CurrentQuestion.SizeOfquestionResponseOptions(); i++)
        {
            Answ answ = GetChild(i).GetNode<Answ>("Answ") as Answ;
            answ.Start = true;
        }
        main.AnimationProcess = true;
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
        var main = (Main)GetNode("/root/Main");
        for (int i = 0; i < main.CurrentQuestion.SizeOfquestionResponseOptions(); i++)
        {
            PackedScene answScene = ResourceLoader.Load("res://Scenes/Answ.tscn") as PackedScene;
            Node2D answ = answScene.Instance() as Node2D;
            GetChild(i).AddChild(answ);
            answ.Position = new Vector2();
        }
        loaded = true;
    }

}

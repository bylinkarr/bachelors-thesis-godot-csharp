using Godot;
using System;

public class Dialog : CanvasLayer
{
    public static DialogControl dialog;
    public static Questionare questionare;
    public override void _Ready()
    {
        dialog = GetNode("DialogControl") as DialogControl;
        questionare = GetNode("Questionare") as Questionare;
    }
}

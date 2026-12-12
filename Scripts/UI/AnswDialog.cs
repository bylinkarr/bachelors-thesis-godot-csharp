using Godot;
using System;

public class AnswDialog : Control
{

    public void SetTexture(bool selected)
    {
        if (selected)
        {
            GetNode<Sprite>("TextureRect2").Visible = false;
            GetNode<Sprite>("TextureRect3").Visible = true;
        }
        else
        {
            GetNode<Sprite>("TextureRect2").Visible = true;
            GetNode<Sprite>("TextureRect3").Visible = false;
        }

    }
}

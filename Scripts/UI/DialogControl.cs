using Godot;
using System;

public class DialogControl : Control
{

    public override void _Process(float delta)
    {
        if (Input.IsActionJustPressed("enter") && GetNode<Popup>("Popup").Visible)
        {
            SetPlayerMovement(false);
            GetNode<Popup>("Popup").Hide();
        }
    }

    public void ShowDialog()
    {
        SetPlayerMovement(true);
        GetNode<Popup>("Popup").PopupExclusive = true;
        GetNode<Popup>("Popup").Popup_();
    }

    public void SetPlayerMovement(bool blocked)
    {
        var main = (Main)GetNode("/root/Main");
        main.Player.BlockEverything = blocked;
    }

    public void SetText(string _text)
    {
        RichTextLabel label = GetNode<Popup>("Popup").GetNode<ColorRect>("ColorRect").GetChild(0) as RichTextLabel;
        label.Text = _text;
    }

}

using Godot;

public class MovementWall : Node2D
{
    [Export] public bool BlocksLeft;

    public override void _Ready() { Hide(); }

    private void _on_Area2D_body_entered(object body)
    {
        if (Visible && body is MainCharacter player) SetBlocked(player, true);
    }

    private void _on_Area2D_body_exited(object body)
    {
        if (body is MainCharacter player) SetBlocked(player, false);
    }

    private void SetBlocked(MainCharacter player, bool blocked)
    {
        if (BlocksLeft) player.BlockLeft = blocked;
        else player.BlockRight = blocked;
    }
}

using Godot;
using System;

public class MainCharacter : KinematicBody2D
{
    public enum TypeGame
    {
        Game0,
        Game1,
        Game2,
        Game3,
        Game4,
        Game5,
        GameNone
    }
    private int speed = 200;
    private int gravity = 900;
    private float friction = .5f;
    private float acceleration = .45f;
    private int heightJump = 470;
    private AnimatedSprite sprite;
    private AnimatedSprite robot;
    public bool BlockLeft { get; set; }
    public bool BlockRight { get; set; }
    public bool BlockEverything { get; set; }
    public TypeGame ActualGame { get; set; }
    private Vector2 velocity = new Vector2();
    public bool BaseSc { get; set; }

    public override void _Ready()
    {
        sprite = GetNode<AnimatedSprite>("AnimatedSprite");
        robot = GetNode<AnimatedSprite>("Robot");
        GetNode<Camera2D>("Camera2D").Current = false;
        GetNode<Label>("CanvasLayer/Label").Visible = false;
        SetZeroPosition();
    }

    public override void _PhysicsProcess(float delta)
    {
        if (!BlockEverything)
        {
            movement(delta);
            velocity = MoveAndSlide(velocity, Vector2.Up, true);
        }
    }

    private void movement(float delta)
    {
        int smer = 0;
        int per = 0;

        if (Input.IsActionPressed("ui_left") && !BlockLeft)
        {
            smer -= 1;
            sprite.FlipH = true;
            robot.FlipH = false;
        }
        if (Input.IsActionPressed("ui_right") && !BlockRight)
        {
            smer += 1;
            sprite.FlipH = false;
            robot.FlipH = true;

        }
        if (smer != 0)
        {
            velocity.x = Mathf.Lerp(velocity.x, smer * speed, acceleration);
            sprite.Play("moving");
        }
        else
        {
            velocity.x = Mathf.Lerp(velocity.x, 0, friction);
            sprite.Play("default");
        }
        if (IsOnFloor())
        {
            if (Input.IsActionJustPressed("jump"))
            {
                velocity.y = -heightJump;
            }
        }

        if (ActualGame == TypeGame.Game2)
        {
            if (Input.IsActionPressed("ui_up") && !BlockRight)
            {
                per -= 1;
                sprite.FlipH = false;
                robot.FlipH = true;

            }
            if (Input.IsActionPressed("ui_down") && !BlockRight)
            {
                per += 1;
                sprite.FlipH = false;
                robot.FlipH = true;

            }
            if (per != 0)
            {
                velocity.y = Mathf.Lerp(velocity.y, per * speed, acceleration);
                sprite.Play("moving");
            }
            else
            {
                velocity.y = Mathf.Lerp(velocity.y, 0, friction);
                sprite.Play("default");

            }
        }
        else
        {
            velocity.y += gravity * delta;
        }
    }

    public void BlockMovementLR(bool block)
    {
        BlockLeft = block;
        BlockRight = block;
    }

    public void SetZeroPosition()
    {
        velocity.x = 0;
        velocity.y = 0;
        this.GlobalPosition = new Vector2(0, 22);
    }
    public Dialog GetDialog()
    {
        return this.GetNode<Dialog>("Dialog");
    }

    public void SetCamera(bool cameraon)
    {
        if (cameraon)
        {
            GetNode<Camera2D>("Camera2D").Current = cameraon;
            GetNode<Label>("CanvasLayer/Label").Visible = true;
        }
        else
        {
            GetNode<Camera2D>("Camera2D").Current = cameraon;
            GetNode<Label>("CanvasLayer/Label").Visible = false;

        }
    }

    public void SetLight(bool light)
    {
        GetNode<Light2D>("Light2D").Enabled = light;

    }
}

using Godot;

public class Questionare : Control
{
    private int currentIndex;
    private Main main;
    private Popup popup;
    private HBoxContainer container;
    private LineEdit textAnswer;

    public override void _Ready()
    {
        main = GetNode<Main>("/root/Main");
        popup = GetNode<Popup>("Popup");
        popup.PopupExclusive = true;
        container = GetNode<HBoxContainer>("Popup/HBoxContainer");
        textAnswer = GetNode<LineEdit>("Popup/TextEdit");
    }

    public override void _Process(float delta)
    {
        if (!popup.Visible || main.CurrentQuestion == null) return;
        if (Input.IsActionJustPressed("enter"))
        {
            main.CurrentQuestion.SubmittedText = textAnswer.Text;
            main.GivePoints();
            GetNode<Label>("/root/MainCharacter/CanvasLayer/Label").Text = "Body: " + main.Points;
            SetPlayerMovement(false);
            popup.Hide();
            ClearAnswers();
            return;
        }
        if (main.CurrentQuestion.GetQuestionType() == 2 || container.GetChildCount() == 0) return;
        if (Input.IsActionJustPressed("jump"))
        {
            Option option = main.CurrentQuestion.GetQuestionResponseOptionAt(currentIndex);
            option.Selected = !option.Selected;
            container.GetChild<AnswDialog>(currentIndex).SetTexture(option.Selected);
        }
        int direction = Input.IsActionJustPressed("ui_right") ? 1 : Input.IsActionJustPressed("ui_left") ? -1 : 0;
        if (direction != 0)
        {
            container.GetChild<AnswDialog>(currentIndex).SetTexture(main.CurrentQuestion.GetQuestionResponseOptionAt(currentIndex).Selected);
            currentIndex = Mathf.Clamp(currentIndex + direction, 0, container.GetChildCount() - 1);
            container.GetChild<AnswDialog>(currentIndex).SetTexture(true);
        }
    }

    public void ShowQuestionare()
    {
        if (popup.Visible || !main.NextQuestion()) return;
        ClearAnswers();
        currentIndex = 0;
        SetPlayerMovement(true);
        popup.Popup_();
        GetNode<Label>("Popup/Label").Text = main.CurrentQuestion.GetQuestionText();
        textAnswer.Text = "";
        textAnswer.Visible = main.CurrentQuestion.GetQuestionType() == 2;
        if (textAnswer.Visible) { textAnswer.GrabFocus(); return; }
        PackedScene scene = ResourceLoader.Load<PackedScene>("res://Scenes/AnswDialog.tscn");
        for (int i = 0; i < main.CurrentQuestion.SizeOfquestionResponseOptions(); i++)
        {
            AnswDialog answer = scene.Instance<AnswDialog>();
            container.AddChild(answer);
            Option option = main.CurrentQuestion.GetQuestionResponseOptionAt(i);
            answer.GetNode<Label>("Label").Text = option.AnswerText;
            if (main.CurrentQuestion.GetQuestionType() == 3)
            {
                answer.GetNode<TextureRect>("TextureRect").Texture = AnswerImage.Load(option.Image);
                answer.GetNode<Label>("Label").Text = "";
            }
            answer.SetTexture(i == 0);
        }
    }

    private void ClearAnswers()
    {
        foreach (Node child in container.GetChildren()) { container.RemoveChild(child); child.QueueFree(); }
    }

    public void SetPlayerMovement(bool blocked) { main.Player.BlockEverything = blocked; }
}

using Godot;
using System;
using System.Collections.Generic;

public class Base : Node2D
{
    private Requests requests;
    private Main main;
    private float messageTime;
    private Label messageLabel;
    private CheckBox demoMode;
    private List<Material> actualMaterials = new List<Material>();
    private bool UserMaterials = false;
    public override void _Ready()
    {
        main = (Main)GetNode("/root/Main");

        requests = GetNode<Requests>("/root/Requests");
        messageLabel = GetNode<Label>("Settings/ColorRect/EditAddLabel");
        demoMode = new CheckBox { Text = "Ukážka bez servera", Pressed = requests.DemoEnabled };
        demoMode.AddColorOverride("font_color", Colors.Black);
        demoMode.AddColorOverride("font_color_hover", Colors.Black);
        demoMode.AddColorOverride("font_color_pressed", Colors.Black);
        demoMode.AddFontOverride("font", GetNode<Label>("Control/Menu/VBoxContainer/Label2").GetFont("font"));
        GetNode<VBoxContainer>("Control/Menu/VBoxContainer").AddChild(demoMode);
        requests.Connect("UserFound", this, "OnUserLogin");
        requests.Connect("TestFound", this, "OnTestFound");
        requests.Connect("AllTests", this, "OnAllTests");
        requests.Connect("MaterialAdd", this, "OnDialog");
        requests.Connect("MaterialsTest", this, "OnMaterialsTest");
        if (main.User.UserName != "")
        {
            OnTestFound();
        }

    }
    public override void _Process(float delta)
    {
        if (messageLabel.Visible)
        {
            messageTime -= delta;
            if (messageTime <= 0) messageLabel.Hide();
        }
    }

    private void _on_Button_button_up()
    {
        var username = GetNode<LineEdit>("Control/Menu/VBoxContainer/LineEdit").Text;
        var password = GetNode<LineEdit>("Control/Menu/VBoxContainer/LineEdit2").Text;

        requests.DemoEnabled = demoMode.Pressed;
        if (!requests.DemoEnabled && (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password)))
        {
            ShowError("Vyplň meno a heslo alebo vyber ukážkový režim.");
            return;
        }
        List<string> list = new List<string> { username, password };
        requests.Request(Requests.TypesApi.TypeGetUser, list);

    }

    private void _on_Play_button_up()
    {
        main.Player = (MainCharacter)GetNode("/root/MainCharacter");
        main.Player.ZIndex = 10;
        main.Player.BaseSc = true;
        main.Player.ActualGame = MainCharacter.TypeGame.Game0;
        main.Player.Show();
        main.GotoScene("res://Scenes/main.tscn");

    }

    private void _on_SettingsOfGame_button_up()
    {
        GetNode<CanvasLayer>("Control").Visible = false;
        GetNode<CanvasLayer>("Settings").Visible = true;
        requests.Request(Requests.TypesApi.TypeGetAllTests, null);
    }

    private void OnAllTests()
    {

        OptionButton option = GetNode<OptionButton>("Settings/ColorRect/OptionButton");
        option.Clear();
        foreach (string item in requests.Tests)
        {
            int separator = item.IndexOf('-');
            if (separator > 0 && int.TryParse(item.Substring(0, separator), out int id)) option.AddItem(item.Substring(separator + 1), id);
        }
        GetMaterials(option.Selected);
    }
    private void ShowBasic()
    {
        GetNode<VBoxContainer>("Control/Menu/VBoxContainer").Visible = false;
        GetNode<VBoxContainer>("Control/Menu/VBoxContainer2").Visible = true;
        Control control = GetNode<Control>("Control2");
        control.Visible = true;
        control.GetNode<Label>("Container/Label/Label").Text = main.User.PlayerName;
        control.GetNode<Label>("Container/Label2/Label").Text = main.User.PlayerSecondName;
        control.GetNode<Label>("Container/Label3/Label").Text = ShortText(main.User.Test.TestName, 16);
        GetNode<Button>("Control/Menu/VBoxContainer2/Play").Visible = main.User.Test.TestName != "";
        GetNode<Button>("Control/Menu/VBoxContainer2/SettingsOfGame").Visible = main.User.Admin != 0;

    }

    private void OnUserLogin(bool found)
    {
        if (found)
        {
            main.FromBase = true;
            List<string> list = new List<string> { main.User.UserName };
            requests.Request(Requests.TypesApi.TypeGetTest, list);
        }
        else
        {
            GetNode<Label>("Control/Menu/VBoxContainer/Label4").Visible = true;
            GetNode<ColorRect>("Control/Menu").RectSize = new Vector2(GetNode<ColorRect>("Control/Menu").RectSize.x, 400);
        }
    }
    private void OnTestFound()
    {
        UserMaterials = false;
        ShowBasic();
        requests.Request(Requests.TypesApi.TypeGetAllMaterialsTest, new List<string> { main.User.Test.Test_id.ToString() });

    }
    private void OnMaterialsTest()
    {
        List<Material> list = requests.Materials;
        if (!UserMaterials)
        {
            main.User.Test.LearningTextList = list;
            UserMaterials = true;
        }
        else
        {
            actualMaterials.Clear();
            actualMaterials.AddRange(list);
            LoadMaterials();
        }

    }

    private void LoadMaterials()
    {
        OptionButton option = GetNode<OptionButton>("Settings/ColorRect/OptionButton2");
        option.Clear();
        int i = 0;
        foreach (var item in actualMaterials)
        {
            i++;
            option.AddItem(i + " " + ShortText(item.UcebnyText, 10));
        }
        GetMaterialText(0);
    }

    private void _on_OptionButton_item_selected(int index)
    {
        GetMaterials(index);
    }

    private void GetMaterials(int index)
    {
        OptionButton option = GetNode<OptionButton>("Settings/ColorRect/OptionButton");
        if (index < 0 || index >= option.GetItemCount()) return;
        requests.Request(Requests.TypesApi.TypeGetAllMaterialsTest, new List<string> { option.GetItemId(index).ToString() });
    }

    private void GetMaterialText(int index)
    {
        TextEdit textEdit = GetNode<TextEdit>("Settings/ColorRect/TextEdit");
        LineEdit temaEdit = GetNode<LineEdit>("Settings/ColorRect/TextEdit2");
        bool valid = index >= 0 && index < actualMaterials.Count;
        GetNode<Button>("Settings/ColorRect/OkButton").Disabled = !valid;
        GetNode<Button>("Settings/ColorRect/AddButton").Disabled = !valid;
        if (!valid) { textEdit.Text = ""; temaEdit.Text = ""; return; }
        temaEdit.Text = actualMaterials[index].Tema;
        textEdit.Text = actualMaterials[index].UcebnyText;
    }

    private void _on_OkButton_button_up()
    {
        TextEdit textEdit = GetNode<TextEdit>("Settings/ColorRect/TextEdit");
        OptionButton option = GetNode<OptionButton>("Settings/ColorRect/OptionButton2");
        if (option.Selected < 0 || option.Selected >= actualMaterials.Count) return;
        var dataToSend = new Godot.Collections.Dictionary
        {
            { "ucebny_text", textEdit.Text }
        };
        string json = JSON.Print(dataToSend);
        requests.Post(Requests.TypesApi.TypePostMaterial, new List<string> { actualMaterials[option.Selected].Id.ToString() }, json);
    }

    private void _on_OptionButton2_item_selected(int index)
    {
        GetMaterialText(index);
    }

    private void _on_BackButton_button_up()
    {
        GetNode<CanvasLayer>("Control").Visible = true;
        Label lab = GetNode<Label>("Settings/ColorRect/EditAddLabel");
        lab.Visible = false;
        GetNode<CanvasLayer>("Settings").Visible = false;
    }

    private void _on_AddButton_button_up()
    {
        TextEdit textEdit = GetNode<TextEdit>("Settings/ColorRect/TextEdit");  // text editor materialu
        LineEdit temaEdit = GetNode<LineEdit>("Settings/ColorRect/TextEdit2"); // text editor temy materialu
        OptionButton testOption = GetNode<OptionButton>("Settings/ColorRect/OptionButton"); //vyber testu
        OptionButton option = GetNode<OptionButton>("Settings/ColorRect/OptionButton2"); //vyber materialu
        if (option.Selected < 0 || option.Selected >= actualMaterials.Count || testOption.Selected < 0) return;
        int idTest = testOption.GetItemId(testOption.Selected);
        var dataToSend = new Godot.Collections.Dictionary
    {
        {"param1", actualMaterials[option.Selected].Id},
        {"param2", idTest},
        {"param4", textEdit.Text},
        {"param5", temaEdit.Text}
    };
        string json = JSON.Print(dataToSend);
        requests.Post(Requests.TypesApi.TypePostMaterialToTest, new List<string>(), json);
    }

    private void OnDialog(int index)
    {
        Label lab = GetNode<Label>("Settings/ColorRect/EditAddLabel");
        switch (index)
        {
            case 0:
                lab.Text = "Test uz ma prideleny maximalny pocet materialov";
                break;
            case 2:
                lab.Text = "Material  je uz prideleny";
                break;
            default:
                lab.Text = "Ok";
                if (main.User.UserName != "")
                {
                    OnTestFound();
                }
                break;
        }
        lab.Visible = true;
        messageTime = 4;
    }
    public void ShowError(string message)
    {
        Label label = GetNode<Label>("Control/Menu/VBoxContainer/Label4");
        label.Text = message;
        label.Show();
    }

    private static string ShortText(string value, int length)
    {
        if (string.IsNullOrEmpty(value)) return "—";
        return value.Length > length ? value.Substring(0, length) + "…" : value;
    }
}

using System;

public class Option
{
    public int OptionId { get; set; }
    public string AnswerText { get; set; }
    public string Image { get; set; }
    public int IsCorrect { get; set; }
    public bool Selected { get; set; } = false;

    public Option(int mOptionId, string mAnswerText, string mImage, int isCorrect, bool mSelected = false)
    {
        OptionId = mOptionId;
        AnswerText = mAnswerText;
        Image = mImage;
        IsCorrect = isCorrect;
        Selected = mSelected;
    }

}

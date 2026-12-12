using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
public class ActualQuestion
{
    public string SubmittedText { get; set; } = "";
    public bool Answered { get; set; }
    private int questionId;
    private int testId;
    private int questionType;
    private string questionText;
    private string questionImage;
    private List<Option> questionResponseOptions = new List<Option>();
    public ActualQuestion(int mQuestionId, int mTestId, int mQuestionType, string mQuestionText, string mQuestionImage = "null", List<Option> mQuestionResponseOptions = null)
    {
        questionId = mQuestionId;
        testId = mTestId;
        questionText = mQuestionText;
        questionType = mQuestionType;
        questionImage = mQuestionImage;
        questionResponseOptions = (mQuestionResponseOptions ?? new List<Option>()).Select(option =>
            new Option(option.OptionId, option.AnswerText, option.Image, option.IsCorrect)).ToList();

    }

    public Option GetQuestionResponseOptionAt(int number)
    {
        return questionResponseOptions.ElementAtOrDefault(number);
    }
    public int SizeOfquestionResponseOptions()
    {
        return questionResponseOptions.Count;
    }

    public int GetQuestionId() { return questionId; }
    public int GetTestId() { return testId; }

    public string GetQuestionText() { return questionText; }

    public int GetQuestionType() { return questionType; }

    public string GetQuestionImage() { return questionImage; }

}

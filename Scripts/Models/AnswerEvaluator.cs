using System;
using System.Collections.Generic;
using System.Linq;

public static class AnswerEvaluator
{
    public static int Evaluate(IEnumerable<Option> options, int questionType, string submittedText)
    {
        List<Option> answers = options.ToList();
        if (answers.Count == 0) return 0;
        if (questionType == 2)
        {
            return answers.Any(answer => answer.IsCorrect == 1 && string.Equals(
                answer.AnswerText.Trim(), (submittedText ?? "").Trim(), StringComparison.OrdinalIgnoreCase)) ? 1 : -1;
        }
        bool allCorrect = answers.All(answer => answer.Selected == (answer.IsCorrect == 1));
        if (allCorrect) return 1;
        return answers.Any(answer => answer.Selected && answer.IsCorrect == 1) ? 0 : -1;
    }
}

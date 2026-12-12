using System;
using System.Collections.Generic;
using System.Linq;

public class GameProgress
{
    public class Score
    {
        public int Current { get; set; }
        public int Total { get; set; }
    }

    private readonly Dictionary<int, Score> scores = new Dictionary<int, Score>();
    public int TotalPoints { get { return scores.Values.Sum(score => score.Current); } }

    public void Clear() { scores.Clear(); }

    public void Set(int game, int current, int total)
    {
        if (game < 1 || game > 5 || total < 0) throw new ArgumentOutOfRangeException(nameof(game));
        scores[game] = new Score { Current = current, Total = total };
    }

    public Score Get(int game)
    {
        return scores.TryGetValue(game, out Score value) ? value : new Score();
    }

    public bool CanEnter(int game)
    {
        if (game == 1) return true;
        if (game < 2 || game > 3) return false;
        Score previous = Get(game - 1);
        return previous.Total > 0 && previous.Current * 2 >= previous.Total;
    }
}

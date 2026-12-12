using System;

public class GamesState
{
    private readonly bool[] states = new bool[5];
    public bool GetItemAt(int number)
    {
        return number >= 0 && number < states.Length && states[number];
    }
    public void SetItemAt(int number)
    {
        if (number < 0 || number >= states.Length) throw new ArgumentOutOfRangeException(nameof(number));
        states[number] = true;
    }
}

using System;

public class Player
{
    public string UserName { get; set; } = "";
    public string PlayerName { get; set; } = "";
    public string PlayerSecondName { get; set; } = "";
    public int Admin { get; set; } = 0;

    public Test Test { get; set; } = new Test() { };

}

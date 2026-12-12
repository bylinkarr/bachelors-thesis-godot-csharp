using System;
using System.Collections.Generic;
using System.Linq;
public class Test
{

    public int Test_id { get; set; } = 0;
    public string TestName { get; set; } = "";
    public List<Otazky> otazky { get; set; } = new List<Otazky>();
    public List<Material> LearningTextList { get; set; } = new List<Material>();
    public void clearAll()
    {
        foreach (var item in otazky)
        {
            item.odpovede.Clear();
        }
        otazky.Clear();
    }
}

public class Otazky
{
    public int Otazka_id { get; set; }
    public string TextOtazky { get; set; }

    public int PocetBodov { get; set; }

    public int TypOdpovede { get; set; }

    public System.Collections.Generic.List<Option> odpovede = new List<Option>();

    public Otazky(int id, string otazkaText, int pocetBodov, int typOdpovede)
    {
        Otazka_id = id;
        TextOtazky = otazkaText;
        PocetBodov = pocetBodov;
        TypOdpovede = typOdpovede;
    }

}

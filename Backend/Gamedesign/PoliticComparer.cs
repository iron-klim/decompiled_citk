using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign;

public class PoliticComparer : IComparer<(Characters, CharacterInfo)>
{
  public int Compare((Characters, CharacterInfo) x, (Characters, CharacterInfo) y)
  {
    return (double) x.Item2.Power != (double) y.Item2.Power ? x.Item2.Power.CompareTo(y.Item2.Power) : -((int) x.Item1).CompareTo((int) y.Item1);
  }
}

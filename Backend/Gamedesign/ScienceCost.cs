using System;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class ScienceCost
{
  public int militaryPoints;
  public int physicPoints;
  public int cyberneticPoints;
  public int civilPoints;

  public int Sum()
  {
    return this.militaryPoints + this.physicPoints + this.cyberneticPoints + this.civilPoints;
  }

  public override bool Equals(object obj)
  {
    ScienceCost scienceCost = obj as ScienceCost;
    return (object) scienceCost != null && this.militaryPoints == scienceCost.militaryPoints && this.physicPoints == scienceCost.physicPoints && this.cyberneticPoints == scienceCost.cyberneticPoints && this.civilPoints == scienceCost.civilPoints;
  }

  public static bool operator ==(ScienceCost a1, ScienceCost a2) => a1.Equals((object) a2);

  public static bool operator !=(ScienceCost a1, ScienceCost a2) => !(a1 == a2);

  public static ScienceCost operator +(ScienceCost a1, ScienceCost a2)
  {
    return new ScienceCost()
    {
      militaryPoints = a1.militaryPoints + a2.militaryPoints,
      physicPoints = a1.physicPoints + a2.physicPoints,
      cyberneticPoints = a1.cyberneticPoints + a2.cyberneticPoints,
      civilPoints = a1.civilPoints + a2.civilPoints
    };
  }

  public static ScienceCost operator -(ScienceCost a1, ScienceCost a2)
  {
    return new ScienceCost()
    {
      militaryPoints = a1.militaryPoints - a2.militaryPoints,
      physicPoints = a1.physicPoints - a2.physicPoints,
      cyberneticPoints = a1.cyberneticPoints - a2.cyberneticPoints,
      civilPoints = a1.civilPoints - a2.civilPoints
    };
  }

  public override string ToString()
  {
    return $"militaryPoints = {this.militaryPoints}; physicPoints = {this.physicPoints}; cyberneticPoints = {this.cyberneticPoints}; civilPoints = {this.civilPoints}";
  }

  public override int GetHashCode()
  {
    return this.militaryPoints * 1000000 + this.physicPoints * 10000 + this.cyberneticPoints * 100 + this.civilPoints;
  }

  public ScienceCost Clone()
  {
    return new ScienceCost()
    {
      militaryPoints = this.militaryPoints,
      physicPoints = this.physicPoints,
      cyberneticPoints = this.cyberneticPoints,
      civilPoints = this.civilPoints
    };
  }
}

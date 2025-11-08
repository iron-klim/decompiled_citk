using System;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class TechnologyStatus
{
  public ScienceCost investedCost = new ScienceCost();
  public TechnologyStatus.TechnologyState state;
  public DateTime? researchEndDate;

  public enum TechnologyState
  {
    NotStarted,
    InProgess,
    Completed,
  }
}

using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.TechnologiesSystem.Technologies.GameTechnologies;

[Technology(ScienceTree.Agriculture)]
public class Technology2 : AbstractTechnology
{
  private readonly int[] subTechnologiesIds = new int[10]
  {
    20,
    21,
    22,
    23,
    24,
    25,
    26,
    27,
    28,
    29
  };
  private readonly ScienceCost[] subTechnologiesCosts = new ScienceCost[10]
  {
    new ScienceCost() { civilPoints = 60, cyberneticPoints = 0 },
    new ScienceCost()
    {
      civilPoints = 100,
      cyberneticPoints = 0
    },
    new ScienceCost()
    {
      physicPoints = 100,
      civilPoints = 200,
      cyberneticPoints = 100
    },
    new ScienceCost()
    {
      physicPoints = 156,
      civilPoints = 625,
      cyberneticPoints = 0
    },
    new ScienceCost()
    {
      physicPoints = 375,
      civilPoints = 625,
      cyberneticPoints = 0
    },
    new ScienceCost() { physicPoints = 60, civilPoints = 60 },
    new ScienceCost() { physicPoints = 83, civilPoints = 83 },
    new ScienceCost()
    {
      physicPoints = 100,
      civilPoints = 200,
      cyberneticPoints = 100
    },
    new ScienceCost()
    {
      physicPoints = 312,
      civilPoints = 312,
      cyberneticPoints = 156
    },
    new ScienceCost()
    {
      physicPoints = 375,
      civilPoints = 375,
      cyberneticPoints = 375
    }
  };

  public override TechnologyTreeType TreeType => TechnologyTreeType.TwoLinesDiscount;

  public override int[] SubTechnologiesIds => this.subTechnologiesIds;

  public override bool CanBeResearchedByPlayer => true;

  public override void CompleteTechnology(int number, GameState gameState)
  {
    base.CompleteTechnology(number, gameState);
    Debug.Log((object) number);
  }

  public override void DoInfluence(GameState gameState)
  {
  }

  protected override ScienceCost GetTechnologyCost(int number) => this.subTechnologiesCosts[number];
}

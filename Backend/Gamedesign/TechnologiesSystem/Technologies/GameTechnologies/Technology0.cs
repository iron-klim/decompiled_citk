using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.TechnologiesSystem.Technologies.GameTechnologies;

[Technology(ScienceTree.Computers)]
public class Technology0 : AbstractTechnology
{
  private readonly int[] subTechnologiesIds = new int[10]
  {
    0,
    1,
    2,
    3,
    4,
    5,
    6,
    7,
    8,
    9
  };
  private readonly ScienceCost[] subTechnologiesCosts = new ScienceCost[10]
  {
    new ScienceCost()
    {
      physicPoints = 60,
      cyberneticPoints = 60
    },
    new ScienceCost()
    {
      civilPoints = 83,
      cyberneticPoints = 83
    },
    new ScienceCost()
    {
      physicPoints = 100,
      civilPoints = 100,
      cyberneticPoints = 200
    },
    new ScienceCost()
    {
      physicPoints = 156,
      civilPoints = 312,
      cyberneticPoints = 312
    },
    new ScienceCost()
    {
      physicPoints = 375,
      civilPoints = 375,
      cyberneticPoints = 375
    },
    new ScienceCost()
    {
      physicPoints = 60,
      cyberneticPoints = 60
    },
    new ScienceCost()
    {
      physicPoints = 83,
      cyberneticPoints = 83
    },
    new ScienceCost()
    {
      militaryPoints = 100,
      civilPoints = 100,
      cyberneticPoints = 200
    },
    new ScienceCost()
    {
      militaryPoints = 156,
      civilPoints = 312,
      cyberneticPoints = 312
    },
    new ScienceCost()
    {
      militaryPoints = 375,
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

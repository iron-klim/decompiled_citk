using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.TechnologiesSystem.Technologies.GameTechnologies;

[Technology(ScienceTree.Military)]
public class Technology3 : AbstractTechnology
{
  private readonly int[] subTechnologiesIds = new int[10]
  {
    30,
    31 /*0x1F*/,
    32 /*0x20*/,
    33,
    34,
    35,
    36,
    37,
    38,
    39
  };
  private readonly ScienceCost[] subTechnologiesCosts = new ScienceCost[10]
  {
    new ScienceCost() { physicPoints = 0, militaryPoints = 60 },
    new ScienceCost()
    {
      militaryPoints = 83,
      cyberneticPoints = 83
    },
    new ScienceCost()
    {
      physicPoints = 100,
      cyberneticPoints = 100,
      militaryPoints = 200
    },
    new ScienceCost()
    {
      cyberneticPoints = 156,
      civilPoints = 156,
      militaryPoints = 500
    },
    new ScienceCost()
    {
      physicPoints = 375,
      militaryPoints = 375,
      cyberneticPoints = 375
    },
    new ScienceCost()
    {
      cyberneticPoints = 60,
      militaryPoints = 60
    },
    new ScienceCost()
    {
      cyberneticPoints = 83,
      militaryPoints = 83
    },
    new ScienceCost()
    {
      cyberneticPoints = 100,
      physicPoints = 100,
      militaryPoints = 200
    },
    new ScienceCost()
    {
      physicPoints = 156,
      militaryPoints = 312,
      cyberneticPoints = 312
    },
    new ScienceCost()
    {
      physicPoints = 375,
      militaryPoints = 375,
      cyberneticPoints = 375
    }
  };

  public override TechnologyTreeType TreeType => TechnologyTreeType.TwoLinesMutuallyExclusive;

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

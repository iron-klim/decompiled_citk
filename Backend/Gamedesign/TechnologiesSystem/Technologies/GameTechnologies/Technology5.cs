using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.TechnologiesSystem.Technologies.GameTechnologies;

[Technology(ScienceTree.American)]
public class Technology5 : AbstractTechnology
{
  private readonly int[] subTechnologiesIds = new int[10]
  {
    50,
    51,
    52,
    53,
    54,
    55,
    56,
    57,
    58,
    59
  };
  private readonly ScienceCost[] subTechnologiesCosts = new ScienceCost[10]
  {
    new ScienceCost()
    {
      physicPoints = 100,
      militaryPoints = 500,
      cyberneticPoints = 100
    },
    new ScienceCost()
    {
      physicPoints = 1500,
      militaryPoints = 1000
    },
    new ScienceCost()
    {
      physicPoints = 1500,
      militaryPoints = 1500
    },
    new ScienceCost()
    {
      physicPoints = 2000,
      cyberneticPoints = 2000
    },
    new ScienceCost()
    {
      physicPoints = 2500,
      cyberneticPoints = 2000
    },
    new ScienceCost()
    {
      civilPoints = 100,
      militaryPoints = 500,
      cyberneticPoints = 100
    },
    new ScienceCost()
    {
      civilPoints = 1500,
      cyberneticPoints = 1500
    },
    new ScienceCost()
    {
      civilPoints = 4500,
      cyberneticPoints = 4500
    },
    new ScienceCost()
    {
      civilPoints = 3000,
      physicPoints = 3000
    },
    new ScienceCost()
    {
      civilPoints = 3000,
      cyberneticPoints = 3000
    }
  };

  public override TechnologyTreeType TreeType => TechnologyTreeType.TwoLines;

  public override int[] SubTechnologiesIds => this.subTechnologiesIds;

  public override bool CanBeResearchedByPlayer => false;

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

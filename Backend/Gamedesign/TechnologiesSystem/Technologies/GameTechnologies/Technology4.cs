using Backend.Managers;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.TechnologiesSystem.Technologies.GameTechnologies;

[Technology(ScienceTree.Nuclear)]
public class Technology4 : AbstractTechnology
{
  private readonly int[] subTechnologiesIds = new int[10]
  {
    40,
    41,
    42,
    43,
    44,
    45,
    46,
    47,
    48 /*0x30*/,
    49
  };
  private readonly ScienceCost[] subTechnologiesCosts = new ScienceCost[10]
  {
    new ScienceCost() { physicPoints = 60, militaryPoints = 0 },
    new ScienceCost() { civilPoints = 83, physicPoints = 83 },
    new ScienceCost()
    {
      civilPoints = 100,
      cyberneticPoints = 100,
      physicPoints = 200
    },
    new ScienceCost()
    {
      civilPoints = 0,
      physicPoints = 625,
      cyberneticPoints = 156
    },
    new ScienceCost()
    {
      physicPoints = 375,
      civilPoints = 375,
      cyberneticPoints = 375
    },
    new ScienceCost() { militaryPoints = 60, physicPoints = 60 },
    new ScienceCost() { physicPoints = 83, militaryPoints = 83 },
    new ScienceCost()
    {
      cyberneticPoints = 100,
      militaryPoints = 100,
      physicPoints = 200
    },
    new ScienceCost()
    {
      cyberneticPoints = 156,
      physicPoints = 312,
      militaryPoints = 312
    },
    new ScienceCost()
    {
      physicPoints = 375,
      militaryPoints = 375,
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

  public override (string condition, bool satisfied) GetAdditionalConditions(
    int number,
    GameState gameState)
  {
    return number < 5 ? ($"\n{LanguageManager.inst["text_formatting", "AND"]}\n{string.Format(LanguageManager.inst["conditions", "ActiveDisabled"], (object) LanguageManager.inst["modif_names", "modif60"])}", !gameState.activeModificators.ContainsKey(60)) : base.GetAdditionalConditions(number, gameState);
  }

  public override void DoInfluence(GameState gameState)
  {
  }

  protected override ScienceCost GetTechnologyCost(int number) => this.subTechnologiesCosts[number];
}

#nullable disable
namespace Backend.Gamedesign.TechnologiesSystem.Technologies.GameTechnologies;

[Technology(ScienceTree.SpaceProgram)]
public class Technology1 : AbstractTechnology
{
  private readonly int[] subTechnologiesIds = new int[10]
  {
    10,
    11,
    12,
    13,
    14,
    15,
    16 /*0x10*/,
    17,
    18,
    19
  };
  private readonly ScienceCost[] subTechnologiesCosts = new ScienceCost[10]
  {
    new ScienceCost() { physicPoints = 60, militaryPoints = 60 },
    new ScienceCost()
    {
      cyberneticPoints = 5,
      militaryPoints = 83,
      physicPoints = 83
    },
    new ScienceCost()
    {
      physicPoints = 100,
      cyberneticPoints = 100,
      militaryPoints = 200
    },
    new ScienceCost()
    {
      physicPoints = 156,
      civilPoints = 312,
      militaryPoints = 312
    },
    new ScienceCost()
    {
      physicPoints = 375,
      militaryPoints = 375,
      cyberneticPoints = 375
    },
    new ScienceCost() { civilPoints = 60, physicPoints = 60 },
    new ScienceCost() { physicPoints = 83, civilPoints = 83 },
    new ScienceCost()
    {
      cyberneticPoints = 100,
      civilPoints = 100,
      physicPoints = 200
    },
    new ScienceCost()
    {
      civilPoints = 156,
      physicPoints = 312,
      cyberneticPoints = 312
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
  }

  public override void DoInfluence(GameState gameState)
  {
  }

  protected override ScienceCost GetTechnologyCost(int number) => this.subTechnologiesCosts[number];
}

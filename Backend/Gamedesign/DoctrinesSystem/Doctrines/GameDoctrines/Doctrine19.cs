using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.LegislationLaw)]
public class Doctrine19 : AbstractDoctrine
{
  private Dictionary<DoctrineState, List<DoctrineState>> incidentList = new Dictionary<DoctrineState, List<DoctrineState>>()
  {
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[3]
    {
      133,
      132,
      131
    },
    [AbstractDoctrine.DoctrineBranchType.TopRight] = new int[1]
    {
      134
    }
  };

  protected override Dictionary<DoctrineState, List<DoctrineState>> IncidentList
  {
    get => this.incidentList;
  }

  public override Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> Variants => this.variants;

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
  }

  public override string GetDescription(GameState gameState, DoctrineState variant)
  {
    int num = this.Variants[variant.branch][variant.number];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            textFormatter.AddText(LanguageManager.inst["conditions", "NoEffects"], "#FF0000");
            break;
          case 1:
            textFormatter.AddPoliticalPower(15f).AddLiberalizationLevel(-3f).AddRadicalsPower(1f).AddIntelligentsiaLoyalty(-1f).AddFreedomLevel(-5f);
            break;
          case 2:
            textFormatter.AddPoliticalPower(50f).AddLiberalizationLevel(-3f).AddRadicalsPower(5f).AddIntelligentsiaLoyalty(-5f).AddFreedomLevel(-20f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        if (number == 0)
        {
          textFormatter.AddIntelligentsiaLoyalty(1f).AddFreedomLevel(10f).AddRadicalsPower(-2f).AddLiberalizationLevel(3f).AddPoliticalPower(-15f);
          break;
        }
        break;
    }
    return $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num}"]}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter.NewFinalizeInColor()}";
  }

  public override void DoInfluence(GameState gameState)
  {
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.LegislationLaw].branch;
    int number = gameState.doctrines[DoctrineType.LegislationLaw].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Top:
        if (number != 1)
        {
          if (number != 2)
            break;
          gameState.FreedomLevel -= 20f;
          gameState.PoliticalPower += 50f;
          gameState.LiberalizationLevel -= 3f;
          gameState.IntelligentsiaLoyalty -= 5f;
          gameState.RadicalsPower += 5f;
          break;
        }
        gameState.FreedomLevel -= 5f;
        gameState.PoliticalPower += 15f;
        gameState.LiberalizationLevel -= 3f;
        --gameState.IntelligentsiaLoyalty;
        ++gameState.RadicalsPower;
        break;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        if (number != 0)
          break;
        gameState.FreedomLevel += 10f;
        gameState.PoliticalPower -= 15f;
        gameState.LiberalizationLevel += 3f;
        ++gameState.IntelligentsiaLoyalty;
        gameState.RadicalsPower -= 2f;
        break;
    }
  }

  public override void GetConditions(
    GameState gameState,
    GameRules gameRules,
    DoctrineState newVariant,
    List<(bool, string)> conditions,
    bool needOnlyDoctrReqs = false)
  {
    base.GetConditions(gameState, gameRules, newVariant, conditions);
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top)
    {
      if (newVariant.number == 2)
      {
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.TypeOfGovernment].number <= 0 ? (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft ? 0 : (gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? 1 : 0)) : 1) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[3]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopLeft,
            number = 2
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopLeft,
            number = 1
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
            number = 0
          }
        })));
        conditions.Add((gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].number > 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.SeparationOfGovernmentBranches, AbstractDoctrine.DoctrineBranchType.Top, 1, true)));
      }
      else if (newVariant.number == 1)
      {
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopRight || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.doctrines[DoctrineType.TypeOfGovernment].number != 0 ? 0 : (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft ? 1 : 0)) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[4]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopRight,
            number = 0
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
            number = 0
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
            number = 1
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
            number = 1
          }
        })));
      }
      else
      {
        if (newVariant.number != 0)
          return;
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopLeft ? 1 : (gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? 1 : 0)) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[2]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopLeft,
            number = 1
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopLeft,
            number = 2
          }
        })));
      }
    }
    else
    {
      if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.TopRight)
        return;
      conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft ? 1 : (gameState.doctrines[DoctrineType.TypeOfGovernment].number != 1 ? 1 : 0)) : 0) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[3]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.TopLeft,
          number = 1
        },
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.TopLeft,
          number = 2
        },
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
          number = 1
        }
      })));
    }
  }
}

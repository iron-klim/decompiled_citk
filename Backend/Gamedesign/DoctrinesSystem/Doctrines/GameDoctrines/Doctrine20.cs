using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.JudicialPower)]
public class Doctrine20 : AbstractDoctrine
{
  private Dictionary<DoctrineState, List<DoctrineState>> incidentList = new Dictionary<DoctrineState, List<DoctrineState>>()
  {
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.TopLeft] = new int[2]
    {
      136,
      135
    },
    [AbstractDoctrine.DoctrineBranchType.TopRight] = new int[1]
    {
      137
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      138
    },
    [AbstractDoctrine.DoctrineBranchType.Bottom] = new int[1]
    {
      139
    }
  };

  protected override Dictionary<DoctrineState, List<DoctrineState>> IncidentList
  {
    get => this.incidentList;
  }

  public override Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> Variants => this.variants;

  public override string GetDescription(GameState gameState, DoctrineState variant)
  {
    int num = this.Variants[variant.branch][variant.number];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          textFormatter.AddSelfFulfillment(1f).AddIntelligentsiaLoyalty(1f).AddLiberalizationLevel(1f).AddOrderLevel(-1f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        switch (number)
        {
          case 0:
            textFormatter.AddOrderLevel(1f).AddRadicalsPower(-1f).AddLiberalizationLevel(-3f).AddIntelligentsiaLoyalty(-1f).AddSelfFulfillment(-1f).AddFreedomLevel(-10f);
            break;
          case 1:
            textFormatter.AddIncomeSource(gameState, 5f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, 5f, true, IncomeSource.HeavyIndustry).AddOrderLevel(1f).AddRadicalsPower(-1f).AddLiberalizationLevel(-5f).AddUnityLevel(-1f).AddIntelligentsiaLoyalty(-2f).AddSelfFulfillment(-3f).AddFreedomLevel(-15f).AddPoliticalPower(-25f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        if (number == 0)
        {
          textFormatter.AddIncomeSource(gameState, 5f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, 5f, true, IncomeSource.HeavyIndustry).AddEmploymentLevel(1f).AddIntelligentsiaLoyalty(1f).AddOrderLevel(1f).AddRadicalsPower(1f).AddFreedomLevel(-1f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number == 0)
        {
          textFormatter.AddSelfFulfillment(1f).AddIntelligentsiaLoyalty(2f).AddFreedomLevel(3f).AddLiberalizationLevel(2f).AddOrderLevel(-2f).AddCorruptionLevel(-2f);
          break;
        }
        break;
    }
    return $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num}"]}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter.NewFinalizeInColor()}";
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.JudicialPower].branch;
    int number = gameState.doctrines[DoctrineType.JudicialPower].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        if (number != 1)
          break;
        incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 1.05f;
        incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 1.05f;
        break;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        if (number != 0)
          break;
        incomeByIncomeSources[IncomeSource.LightIndustry] *= 1.05f;
        incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 1.05f;
        break;
    }
  }

  public override void DoInfluence(GameState gameState)
  {
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.JudicialPower].branch;
    int number = gameState.doctrines[DoctrineType.JudicialPower].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        ++gameState.LiberalizationLevel;
        --gameState.OrderLevel;
        ++gameState.SelfFulfillment;
        ++gameState.IntelligentsiaLoyalty;
        break;
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        if (number != 0)
        {
          if (number != 1)
            break;
          gameState.FreedomLevel -= 15f;
          gameState.LiberalizationLevel -= 5f;
          --gameState.UnityLevel;
          ++gameState.OrderLevel;
          --gameState.RadicalsPower;
          gameState.SelfFulfillment -= 3f;
          gameState.IntelligentsiaLoyalty -= 2f;
          gameState.PoliticalPower -= 25f;
          break;
        }
        gameState.FreedomLevel -= 10f;
        gameState.LiberalizationLevel -= 3f;
        ++gameState.OrderLevel;
        --gameState.RadicalsPower;
        --gameState.SelfFulfillment;
        --gameState.IntelligentsiaLoyalty;
        break;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        if (number != 0)
          break;
        --gameState.FreedomLevel;
        ++gameState.RadicalsPower;
        ++gameState.OrderLevel;
        ++gameState.EmploymentLevel;
        --gameState.IntelligentsiaLoyalty;
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number != 0)
          break;
        gameState.FreedomLevel += 3f;
        gameState.LiberalizationLevel += 2f;
        gameState.OrderLevel -= 2f;
        ++gameState.SelfFulfillment;
        gameState.IntelligentsiaLoyalty += 2f;
        gameState.CorruptionLevel -= 2f;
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
      if (newVariant.number != 2 && newVariant.number != 1)
        return;
      conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopRight ? 0 : (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 1 : (gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? 1 : 0))) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[2]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.TopRight,
          number = 0
        },
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
          number = 1
        }
      })));
    }
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Central)
    {
      conditions.Add((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 0, false)));
    }
    else
    {
      if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.Bottom)
        return;
      conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft ? 1 : (gameState.doctrines[DoctrineType.TypeOfGovernment].number > 0 ? 1 : 0)) : 0) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[3]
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
          number = 0
        }
      })));
    }
  }
}

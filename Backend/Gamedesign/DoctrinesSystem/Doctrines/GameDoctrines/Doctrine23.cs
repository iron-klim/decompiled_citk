using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.LawEnforcement)]
public class Doctrine23 : AbstractDoctrine
{
  private Dictionary<DoctrineState, List<DoctrineState>> incidentList = new Dictionary<DoctrineState, List<DoctrineState>>()
  {
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[2]
    {
      151,
      150
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      152
    },
    [AbstractDoctrine.DoctrineBranchType.BottomLeft] = new int[2]
    {
      153,
      154
    },
    [AbstractDoctrine.DoctrineBranchType.BottomRight] = new int[2]
    {
      155,
      156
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
          textFormatter.AddOrderLevel(1f).AddIntelligentsiaLoyalty(-1f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            textFormatter.AddOrderLevel(1f).AddPoliticalPower(15f).AddRadicalsPower(-1f).AddSelfFulfillment(-1f).AddIntelligentsiaLoyalty(-2f).AddFreedomLevel(-5f);
            break;
          case 1:
            textFormatter.AddOrderLevel(1f).AddSpecialServicesLoyalty(2f).AddRadicalsPower(-1f).AddCorruptionLevel(-1f).AddLiberalizationLevel(-2f).AddArmyLoyalty(-1f).AddSelfFulfillment(-2f).AddIntelligentsiaLoyalty(-2f).AddSpiritualContentment(-2f).AddFreedomLevel(-15f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            textFormatter.AddIntelligentsiaLoyalty(1f).AddFreedomLevel(3f).AddLiberalizationLevel(1f).AddOrderLevel(-1f);
            break;
          case 1:
            textFormatter.AddUnityLevel(1f).AddSelfFulfillment(1f).AddIntelligentsiaLoyalty(2f).AddFreedomLevel(7f).AddLiberalizationLevel(5f).AddArmyLoyalty(-1f).AddSpecialServices(-2f).AddOrderLevel(-2f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            textFormatter.AddIncomeSource(gameState, 10f, true, IncomeSource.Services).AddSelfFulfillment(1f).AddIntelligentsiaLoyalty(1f).AddFreedomLevel(1f).AddRadicalsPower(1f).AddLiberalizationLevel(1f).AddOrderLevel(-1f);
            break;
          case 1:
            textFormatter.AddIncomeSource(gameState, 25f, true, IncomeSource.Services).AddIntelligentsiaLoyalty(1f).AddLiberalizationLevel(-1f).AddRadicalsPower(-1f).AddSelfFulfillment(-4f).AddOrderLevel(-5f).AddFreedomLevel(-8f);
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
    int branch = (int) gameState.doctrines[DoctrineType.LawEnforcement].branch;
    int number = gameState.doctrines[DoctrineType.LawEnforcement].number;
    if (branch != 6)
      return;
    if (number != 0)
    {
      if (number != 1)
        return;
      incomeByIncomeSources[IncomeSource.Services] *= 1.25f;
    }
    else
      incomeByIncomeSources[IncomeSource.Services] *= 1.1f;
  }

  public override void DoInfluence(GameState gameState)
  {
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.LawEnforcement].branch;
    int number = gameState.doctrines[DoctrineType.LawEnforcement].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        ++gameState.OrderLevel;
        --gameState.IntelligentsiaLoyalty;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        if (number != 0)
        {
          if (number != 1)
            break;
          gameState.FreedomLevel -= 15f;
          --gameState.CorruptionLevel;
          ++gameState.OrderLevel;
          --gameState.RadicalsPower;
          gameState.SelfFulfillment -= 2f;
          gameState.IntelligentsiaLoyalty -= 2f;
          gameState.SpiritualContentment -= 2f;
          --gameState.ArmyLoyalty;
          gameState.SpecialServicesLoyalty += 2f;
          gameState.LiberalizationLevel -= 2f;
          break;
        }
        gameState.FreedomLevel -= 5f;
        gameState.PoliticalPower += 15f;
        ++gameState.OrderLevel;
        --gameState.RadicalsPower;
        --gameState.SelfFulfillment;
        gameState.IntelligentsiaLoyalty -= 2f;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        if (number != 0)
        {
          if (number != 1)
            break;
          gameState.FreedomLevel += 7f;
          gameState.LiberalizationLevel += 5f;
          gameState.OrderLevel -= 2f;
          ++gameState.SelfFulfillment;
          gameState.IntelligentsiaLoyalty += 2f;
          --gameState.ArmyLoyalty;
          gameState.SpecialServices -= 2f;
          ++gameState.UnityLevel;
          break;
        }
        gameState.FreedomLevel += 3f;
        --gameState.OrderLevel;
        ++gameState.IntelligentsiaLoyalty;
        ++gameState.LiberalizationLevel;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        if (number != 0)
        {
          if (number != 1)
            break;
          gameState.FreedomLevel -= 8f;
          --gameState.RadicalsPower;
          --gameState.LiberalizationLevel;
          gameState.OrderLevel -= 5f;
          gameState.SelfFulfillment -= 4f;
          ++gameState.IntelligentsiaLoyalty;
          break;
        }
        ++gameState.FreedomLevel;
        ++gameState.RadicalsPower;
        ++gameState.LiberalizationLevel;
        --gameState.OrderLevel;
        ++gameState.SelfFulfillment;
        ++gameState.IntelligentsiaLoyalty;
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
      if (newVariant.number == 1)
      {
        conditions.Add((gameState.activeModificators.ContainsKey(19) && gameState.activeModificators[19].level == 3, LanguageManager.inst["doctrines_window", "sorm"] ?? ""));
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopRight ? 0 : (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 1 : (gameState.doctrines[DoctrineType.TypeOfGovernment].number != 1 ? 1 : 0))) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[2]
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
      else
      {
        if (newVariant.number != 0)
          return;
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft ? 1 : 0) : 1) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[4]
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
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
            number = 1
          }
        })));
      }
    }
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Central)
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
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft)
    {
      if (newVariant.number == 0)
      {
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
      else
      {
        if (newVariant.number != 1)
          return;
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft ? 1 : 0) : 0) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[4]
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
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
            number = 1
          }
        })));
      }
    }
    else
    {
      if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.BottomRight)
        return;
      if (newVariant.number == 0)
      {
        conditions.Add((!DoctrineUtils.IsThisDoctrinePlannedEconomy(gameState.doctrines[DoctrineType.TypeOfEconomy]), LanguageManager.inst["doctrines_window", "need_market"] ?? ""));
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopRight ? 1 : 0) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[1]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopRight,
            number = 0
          }
        })));
      }
      else
      {
        if (newVariant.number != 1)
          return;
        conditions.Add((!DoctrineUtils.IsThisDoctrinePlannedEconomy(gameState.doctrines[DoctrineType.TypeOfEconomy]), LanguageManager.inst["doctrines_window", "need_market"] ?? ""));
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
    }
  }
}

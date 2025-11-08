using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.ControlOfMedia)]
public class Doctrine21 : AbstractDoctrine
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
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[3]
    {
      142,
      141,
      140
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      143
    },
    [AbstractDoctrine.DoctrineBranchType.BottomLeft] = new int[1]
    {
      144 /*0x90*/
    },
    [AbstractDoctrine.DoctrineBranchType.BottomRight] = new int[1]
    {
      165
    }
  };

  protected override Dictionary<DoctrineState, List<DoctrineState>> IncidentList
  {
    get => this.incidentList;
  }

  public override bool NeedBottomHorizontalLines => true;

  public override Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> Variants => this.variants;

  public override string GetDescription(GameState gameState, DoctrineState variant)
  {
    int num1 = this.Variants[variant.branch][variant.number];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    int num2 = 0;
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          textFormatter.AddIntelligentsiaLoyalty(1f).AddSpiritualContentment(2f).AddLiberalizationLevel(2f).AddPoliticalPower(-15f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            num2 = -4;
            textFormatter.AddLiberalizationLevel(-1f).AddIntelligentsiaLoyalty(-1f).AddFreedomLevel(-5f);
            break;
          case 1:
            num2 = -3;
            textFormatter.AddPoliticalPower(15f).AddLiberalizationLevel(-1f).AddSpiritualContentment(-1f).AddIntelligentsiaLoyalty(-1f).AddFreedomLevel(-10f);
            break;
          case 2:
            num2 = -4;
            textFormatter.AddIntelligentsiaLoyalty(5f).AddPoliticalPower(25f).AddRadicalsPower(-3f).AddLiberalizationLevel(-5f).AddUnityLevel(-1f).AddSpiritualContentment(-2f).AddEducation(-3f).AddFreedomLevel(-15f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        if (number == 0)
        {
          textFormatter.AddIntelligentsiaLoyalty(2f).AddSpiritualContentment(2f).AddFreedomLevel(4f).AddForgeryLevel(-1f).AddCorruptionLevel(-1f).AddRadicalsPower(1f).AddLiberalizationLevel(3f).AddOrderLevel(-1f).AddUnityLevel(-1f).AddSpecialServices(-1f).AddPoliticalPower(-25f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        if (number == 0)
        {
          num2 = -2;
          textFormatter.AddUnityLevel(1f).AddOrderLevel(1f).AddFreedomLevel(3f).AddPoliticalPower(5f).AddLiberalizationLevel(-1f).AddRadicalsPower(-1f).AddIntelligentsiaLoyalty(-1f).AddSpiritualContentment(-3f);
          break;
        }
        break;
    }
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifDoctrineInfl"] + ":", "blue", align: true);
    textFormatter.AddText($"— «{LanguageManager.inst["modif_names", "modif57"]}»: {num2:+0.##;-0.##}", num2 < 0 ? "#006400" : "#FF0000");
    return $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num1}"]}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter.NewFinalizeInColor()}";
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
  }

  public override void DoInfluence(GameState gameState)
  {
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.ControlOfMedia].branch;
    int number = gameState.doctrines[DoctrineType.ControlOfMedia].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        gameState.PoliticalPower -= 15f;
        gameState.LiberalizationLevel += 2f;
        ++gameState.IntelligentsiaLoyalty;
        gameState.SpiritualContentment += 2f;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            gameState.FreedomLevel -= 5f;
            --gameState.LiberalizationLevel;
            --gameState.IntelligentsiaLoyalty;
            return;
          case 1:
            gameState.FreedomLevel -= 10f;
            gameState.PoliticalPower += 15f;
            --gameState.LiberalizationLevel;
            --gameState.SpiritualContentment;
            --gameState.IntelligentsiaLoyalty;
            return;
          case 2:
            gameState.FreedomLevel -= 15f;
            gameState.PoliticalPower += 25f;
            gameState.Education -= 3f;
            gameState.LiberalizationLevel -= 5f;
            gameState.RadicalsPower -= 3f;
            gameState.SpiritualContentment -= 2f;
            --gameState.UnityLevel;
            gameState.IntelligentsiaLoyalty += 5f;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        if (number != 0)
          break;
        gameState.FreedomLevel += 4f;
        gameState.PoliticalPower -= 25f;
        --gameState.UnityLevel;
        ++gameState.RadicalsPower;
        gameState.LiberalizationLevel += 3f;
        gameState.SpiritualContentment += 2f;
        gameState.IntelligentsiaLoyalty += 2f;
        --gameState.CorruptionLevel;
        --gameState.ForgeryLevel;
        --gameState.OrderLevel;
        --gameState.SpecialServices;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        if (number != 0)
          break;
        gameState.FreedomLevel += 3f;
        gameState.PoliticalPower += 5f;
        --gameState.LiberalizationLevel;
        gameState.SpiritualContentment -= 3f;
        --gameState.IntelligentsiaLoyalty;
        ++gameState.UnityLevel;
        --gameState.RadicalsPower;
        ++gameState.OrderLevel;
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
        conditions.Add((gameState.activeModificators.ContainsKey(23) && gameState.activeModificators[23].level < 2 || !gameState.activeModificators.ContainsKey(23), LanguageManager.inst["doctrines_window", "inthernet1"] ?? ""));
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopRight || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.doctrines[DoctrineType.TypeOfGovernment].number != 0 ? 0 : (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft ? 1 : (gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? 1 : 0))) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[3]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopRight,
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
        if (newVariant.number != 1)
          return;
        conditions.Add((gameState.activeModificators.ContainsKey(23) && gameState.activeModificators[23].level != 3 || !gameState.activeModificators.ContainsKey(23), LanguageManager.inst["doctrines_window", "inthernet2"] ?? ""));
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
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft)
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
      if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.BottomRight)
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
  }
}

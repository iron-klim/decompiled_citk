using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.FreedomInArt)]
public class Doctrine22 : AbstractDoctrine
{
  private Dictionary<DoctrineState, List<DoctrineState>> incidentList = new Dictionary<DoctrineState, List<DoctrineState>>()
  {
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.TopLeft] = new int[2]
    {
      146,
      145
    },
    [AbstractDoctrine.DoctrineBranchType.TopRight] = new int[2]
    {
      166,
      167
    },
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[1]
    {
      168
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      147
    },
    [AbstractDoctrine.DoctrineBranchType.Bottom] = new int[2]
    {
      148,
      149
    }
  };

  protected override Dictionary<DoctrineState, List<DoctrineState>> IncidentList
  {
    get => this.incidentList;
  }

  public override bool NeedTopHorizontalLines => true;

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
          textFormatter.AddPoliticalPower(5f).AddLiberalizationLevel(-1f).AddSpiritualContentment(-1f).AddFreedomLevel(-5f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        switch (number)
        {
          case 0:
            textFormatter.AddUnityLevel(1f).AddArmyIndustryEffectiveness(1f).AddHeavyIndustryEffectiveness(1f).AddEducation(3f).AddPoliticalPower(10f).AddLiberalizationLevel(1f).AddSpiritualContentment(-3f).AddFreedomLevel(-10f);
            break;
          case 1:
            num2 = -4;
            textFormatter.AddAgroEffectiveness(1f).AddLightIndustryEffectiveness(1f).AddUnityLevel(2f).AddArmyIndustryEffectiveness(3f).AddHeavyIndustryEffectiveness(3f).AddPoliticalPower(25f).AddLiberalizationLevel(-5f).AddEducationAccess(-2f).AddSpiritualContentment(-5f).AddFreedomLevel(-20f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        if (number == 0)
        {
          num2 = 1;
          textFormatter.AddIntelligentsiaLoyalty(2f).AddSpiritualContentment(2f).AddPoliticalPower(10f).AddRadicalsPower(-2f).AddLiberalizationLevel(-3f).AddUnityLevel(-1f).AddEducation(-5f).AddFreedomLevel(-15f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        switch (number)
        {
          case 0:
            num2 = -3;
            textFormatter.AddUnityLevel(1f).AddPoliticalPower(10f).AddRadicalsPower(-1f).AddLiberalizationLevel(-1f).AddSpiritualContentment(-1f).AddFreedomLevel(-10f);
            break;
          case 1:
            num2 = -3;
            textFormatter.AddUnityLevel(2f).AddPoliticalPower(25f).AddRadicalsPower(-2f).AddLiberalizationLevel(-5f).AddIntelligentsiaLoyalty(-1f).AddSpiritualContentment(-3f).AddEducation(-3f).AddFreedomLevel(-20f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            num2 = 2;
            textFormatter.AddIntelligentsiaLoyalty(1f).AddSpiritualContentment(1f).AddLiberalizationLevel(2f).AddPoliticalPower(-5f);
            break;
          case 1:
            num2 = 5;
            textFormatter.AddIntelligentsiaLoyalty(1f).AddSpiritualContentment(2f).AddFreedomLevel(5f).AddLiberalizationLevel(3f).AddEducation(-1f).AddPoliticalPower(-10f);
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
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.FreedomInArt].branch;
    int number = gameState.doctrines[DoctrineType.FreedomInArt].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        gameState.FreedomLevel -= 5f;
        --gameState.LiberalizationLevel;
        --gameState.SpiritualContentment;
        gameState.PoliticalPower += 5f;
        break;
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        if (number != 0)
        {
          if (number != 1)
            break;
          gameState.FreedomLevel -= 20f;
          gameState.UnityLevel += 2f;
          gameState.PoliticalPower += 25f;
          gameState.LiberalizationLevel -= 5f;
          gameState.SpiritualContentment -= 5f;
          gameState.EducationAccess -= 2f;
          gameState.ArmyIndustryEffectiveness += 3f;
          gameState.HeavyIndustryEffectiveness += 3f;
          ++gameState.LightIndustryEffectiveness;
          ++gameState.AgroEffectiveness;
          break;
        }
        gameState.FreedomLevel -= 10f;
        ++gameState.LiberalizationLevel;
        gameState.PoliticalPower += 10f;
        gameState.SpiritualContentment -= 3f;
        ++gameState.UnityLevel;
        gameState.Education += 3f;
        ++gameState.ArmyIndustryEffectiveness;
        ++gameState.HeavyIndustryEffectiveness;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        if (number != 0)
          break;
        gameState.FreedomLevel -= 15f;
        gameState.LiberalizationLevel -= 3f;
        gameState.IntelligentsiaLoyalty += 2f;
        gameState.PoliticalPower += 10f;
        gameState.SpiritualContentment += 2f;
        --gameState.UnityLevel;
        gameState.RadicalsPower -= 2f;
        gameState.Education -= 5f;
        break;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        if (number != 0)
        {
          if (number != 1)
            break;
          gameState.FreedomLevel -= 20f;
          gameState.UnityLevel += 2f;
          gameState.RadicalsPower -= 2f;
          gameState.PoliticalPower += 25f;
          gameState.Education -= 3f;
          gameState.LiberalizationLevel -= 5f;
          gameState.SpiritualContentment -= 3f;
          --gameState.IntelligentsiaLoyalty;
          break;
        }
        gameState.FreedomLevel -= 10f;
        --gameState.LiberalizationLevel;
        gameState.PoliticalPower += 10f;
        --gameState.SpiritualContentment;
        ++gameState.UnityLevel;
        --gameState.RadicalsPower;
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number != 0)
        {
          if (number != 1)
            break;
          gameState.FreedomLevel += 5f;
          gameState.LiberalizationLevel += 3f;
          gameState.PoliticalPower -= 10f;
          gameState.SpiritualContentment += 2f;
          ++gameState.IntelligentsiaLoyalty;
          --gameState.Education;
          break;
        }
        gameState.LiberalizationLevel += 2f;
        ++gameState.IntelligentsiaLoyalty;
        gameState.PoliticalPower -= 5f;
        ++gameState.SpiritualContentment;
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
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.TopLeft || newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top || newVariant.branch == AbstractDoctrine.DoctrineBranchType.TopRight)
      conditions.Add((gameState.activeModificators.ContainsKey(23) && gameState.activeModificators[23].level < 2 || !gameState.activeModificators.ContainsKey(23), LanguageManager.inst["doctrines_window", "inthernet1"] ?? ""));
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.TopLeft)
    {
      if (newVariant.number == 1)
      {
        conditions.Add((gameState.doctrines[DoctrineType.ControlOfMedia].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.ControlOfMedia].number > 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.ControlOfMedia, AbstractDoctrine.DoctrineBranchType.Top, 1, true)));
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
        if (newVariant.number != 0)
          return;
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
    }
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top)
      conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 1 : (gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? 1 : 0)) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[1]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
          number = 1
        }
      })));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.TopRight)
    {
      if (newVariant.number == 0)
      {
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 1 : (gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? 1 : 0)) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[1]
        {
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
        conditions.Add((gameState.doctrines[DoctrineType.ControlOfMedia].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.ControlOfMedia].number > 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.ControlOfMedia, AbstractDoctrine.DoctrineBranchType.Top, 1, true)));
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
    }
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Central)
    {
      conditions.Add((gameState.activeModificators.ContainsKey(23) && gameState.activeModificators[23].level != 3 || !gameState.activeModificators.ContainsKey(23), LanguageManager.inst["doctrines_window", "inthernet2"] ?? ""));
      conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 1 : (gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? 1 : 0)) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[1]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
          number = 1
        }
      })));
    }
    else
    {
      if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.Bottom || newVariant.number != 1)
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

using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.TypeOfEconomy)]
public class Doctrine5 : AbstractDoctrine
{
  private Dictionary<DoctrineState, List<DoctrineState>> incidentList = new Dictionary<DoctrineState, List<DoctrineState>>()
  {
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Top, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 2)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 2)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 2)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.TopLeft] = new int[1]
    {
      171
    },
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[2]
    {
      34,
      33
    },
    [AbstractDoctrine.DoctrineBranchType.TopRight] = new int[1]
    {
      170
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      35
    },
    [AbstractDoctrine.DoctrineBranchType.BottomLeft] = new int[3]
    {
      36,
      37,
      38
    },
    [AbstractDoctrine.DoctrineBranchType.Bottom] = new int[3]
    {
      39,
      40,
      41
    },
    [AbstractDoctrine.DoctrineBranchType.BottomRight] = new int[3]
    {
      42,
      43,
      169
    }
  };

  public override bool SupportsTransition => true;

  public override void DoTransitionInfluence(GameState gameState)
  {
    if (!this.IsInTransition(gameState))
      return;
    float num = (float) ((gameState.doctrineTransitions[this.DoctrineNumber].prolongedTransition ? 1.0 : 4.0) * (0.25 + 0.75 * (1.0 - (double) Mathf.Pow((float) (2.0 * (double) ((float) (gameState.doctrineTransitions[this.DoctrineNumber].transitionEndDate - gameState.date).TotalDays / (float) DoctrineUtils.GetDoctrineTransitionTime(gameState, gameState.doctrineTransitions[this.DoctrineNumber].prolongedTransition, this.DoctrineNumber)) - 1.0), 2f))));
    if (DoctrineUtils.IsTheFirstHigher(gameState.doctrineTransitions[this.DoctrineNumber].newState, gameState.doctrines[this.DoctrineNumber]))
    {
      gameState.ServicesEffectiveness -= 1f * num;
      gameState.AgroEffectiveness -= 1f * num;
      gameState.LightIndustryEffectiveness -= 1f * num;
      gameState.CorruptionLevel += 1f * num;
      gameState.ForgeryLevel += 1f * num;
    }
    else
    {
      gameState.ArmyIndustryEffectiveness -= 1f * num;
      gameState.HeavyIndustryEffectiveness -= 1f * num;
      gameState.LightIndustryEffectiveness -= 1f * num;
      gameState.CorruptionLevel += 1f * num;
      gameState.ForgeryLevel += 1f * num;
    }
  }

  protected override string GetTransitionEffectsDescription(
    GameState gameState,
    bool prolongedTransition,
    DoctrineState newVariant,
    int transitionDays)
  {
    int doctrineTransitionTime = DoctrineUtils.GetDoctrineTransitionTime(gameState, prolongedTransition, this.DoctrineNumber);
    float num1 = doctrineTransitionTime <= 0 ? 0.0f : (float) ((prolongedTransition ? 1.0 : 4.0) * (0.25 + 0.75 * (1.0 - (double) Mathf.Pow((float) (2.0 * (double) (transitionDays / doctrineTransitionTime) - 1.0), 2f))));
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    if (DoctrineUtils.IsTheFirstHigher(newVariant, gameState.doctrines[this.DoctrineNumber]))
      textFormatter.AddServicesEffectiveness(-1f * num1).AddAgroEffectiveness(-1f * num1).AddLightIndustryEffectiveness(-1f * num1).AddCorruptionLevel(1f * num1).AddForgeryLevel(1f * num1);
    else
      textFormatter.AddArmyIndustryEffectiveness(-1f * num1).AddHeavyIndustryEffectiveness(-1f * num1).AddLightIndustryEffectiveness(-1f * num1).AddCorruptionLevel(1f * num1).AddForgeryLevel(1f * num1);
    if (!this.IsInTransition(gameState))
    {
      float num2 = prolongedTransition ? 1f : 4f;
      textFormatter.AddLine(LanguageManager.inst["doctrines_window", "transition_max_message"]);
      if (DoctrineUtils.IsTheFirstHigher(newVariant, gameState.doctrines[this.DoctrineNumber]))
        textFormatter.AddServicesEffectiveness(-1f * num2).AddAgroEffectiveness(-1f * num2).AddLightIndustryEffectiveness(-1f * num2).AddCorruptionLevel(1f * num2).AddForgeryLevel(1f * num2);
      else
        textFormatter.AddArmyIndustryEffectiveness(-1f * num2).AddHeavyIndustryEffectiveness(-1f * num2).AddLightIndustryEffectiveness(-1f * num2).AddCorruptionLevel(1f * num2).AddForgeryLevel(1f * num2);
    }
    return textFormatter.Finalize();
  }

  protected override Dictionary<DoctrineState, List<DoctrineState>> IncidentList
  {
    get => this.incidentList;
  }

  public override bool NeedBottomHorizontalLines => true;

  public override Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> Variants => this.variants;

  public override string GetDescription(GameState gameState, DoctrineState variant)
  {
    int num1 = this.Variants[variant.branch][variant.number];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    string str1 = $"<color=#006907>{LanguageManager.inst["doctrines_window", "effects"]}:</color>";
    float[] numArray = new float[10];
    AbstractDoctrine.DoctrineBranchType branch1 = gameState.doctrines[DoctrineType.PricingPolicy].branch;
    int number1 = gameState.doctrines[DoctrineType.PricingPolicy].number;
    switch (branch1)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number1 == 0 && (DoctrineUtils.IsThisDoctrinePlannedEconomy(variant) || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.TypeOfEconomy].number == 2))
        {
          numArray[0] += 2f;
          ++numArray[1];
          --numArray[2];
          numArray[5] -= 3f;
          numArray[6] -= 2f;
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number1)
        {
          case 0:
            if (!DoctrineUtils.IsThisDoctrineTransisitionalEconomy(variant))
            {
              ++numArray[0];
              numArray[1] += 2f;
              --numArray[2];
              numArray[3] -= 3f;
              numArray[4] += 2f;
              break;
            }
            break;
          case 1:
            if (!DoctrineUtils.IsThisDoctrinePlannedEconomy(variant))
            {
              ++numArray[0];
              numArray[1] += 2f;
              --numArray[2];
              numArray[3] -= 3f;
              numArray[4] += 2f;
              break;
            }
            break;
          case 2:
            if (!DoctrineUtils.IsThisDoctrinePlannedEconomy(variant))
            {
              numArray[0] += 2f;
              numArray[1] += 4f;
              numArray[2] -= 2f;
              numArray[3] -= 6f;
              numArray[4] += 4f;
              break;
            }
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number1 == 0 && (DoctrineUtils.IsThisDoctrinePlannedEconomy(variant) || DoctrineUtils.IsThisDoctrineTransisitionalEconomy(variant)))
        {
          numArray[0] += 4f;
          numArray[1] += 2f;
          numArray[2] -= 2f;
          numArray[5] -= 6f;
          numArray[6] -= 4f;
          break;
        }
        break;
    }
    if (DoctrineUtils.IsThisDoctrinePlannedEconomy(variant))
    {
      if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Central)
      {
        numArray[2] -= 5f;
        numArray[1] += 3f;
      }
      else if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      {
        numArray[7] -= 5f;
        numArray[5] -= 5f;
        numArray[2] -= 5f;
        numArray[1] += 3f;
      }
    }
    else if (DoctrineUtils.IsThisDoctrineTransisitionalEconomy(variant))
    {
      if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.TradePolicy].number > 0)
      {
        numArray[2] -= 5f;
        numArray[8] -= 3f;
        numArray[3] -= 5f;
        numArray[9] -= 3f;
      }
      else if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      {
        numArray[7] -= 3f;
        numArray[5] -= 3f;
        numArray[2] -= 3f;
        numArray[1] += 3f;
      }
    }
    else if (variant.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && variant.number > 1)
    {
      if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Top)
      {
        if (gameState.doctrines[DoctrineType.TradePolicy].number == 1)
        {
          numArray[2] -= 3f;
          numArray[8] -= 6f;
          numArray[3] -= 3f;
          numArray[9] -= 3f;
        }
        else if (gameState.doctrines[DoctrineType.TradePolicy].number == 2)
        {
          numArray[1] += 3f;
          numArray[8] -= 6f;
          numArray[3] -= 6f;
          numArray[0] += 3f;
        }
      }
      else if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Central)
      {
        numArray[2] -= 3f;
        numArray[8] -= 6f;
        numArray[3] -= 3f;
        numArray[9] -= 3f;
      }
      else if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      {
        numArray[1] += 3f;
        numArray[8] -= 6f;
        numArray[3] -= 6f;
        numArray[0] += 3f;
      }
    }
    else if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Top)
    {
      if (gameState.doctrines[DoctrineType.TradePolicy].number == 0)
      {
        --numArray[2];
        numArray[8] -= 3f;
        --numArray[3];
        --numArray[9];
      }
      else if (gameState.doctrines[DoctrineType.TradePolicy].number == 1)
      {
        numArray[2] -= 3f;
        numArray[8] -= 6f;
        numArray[3] -= 3f;
        numArray[9] -= 3f;
      }
      else if (gameState.doctrines[DoctrineType.TradePolicy].number == 2)
      {
        numArray[1] += 3f;
        numArray[8] -= 6f;
        numArray[3] -= 6f;
        numArray[0] += 3f;
      }
    }
    string str2;
    if (DoctrineUtils.IsThisDoctrinePlannedEconomy(variant))
      str2 = $"<color=#ff00ffff>{LanguageManager.inst["doctrines_window", "type"]}:</color> <color=#ff0000ff>{LanguageManager.inst["doctrines_window", "planned"]}</color>\n{str1}\n{LanguageManager.inst["doctrines_window", "inflationP"]}\n{LanguageManager.inst["doctrines_window", "corruptionP"]}\n{LanguageManager.inst["doctrines_window", "forgeryP"]}\n{LanguageManager.inst["doctrines_window", "importP"]}";
    else if (DoctrineUtils.IsThisDoctrineTransisitionalEconomy(variant))
      str2 = $"<color=#ff00ffff>{LanguageManager.inst["doctrines_window", "type"]}:</color> <color=#008080ff>{LanguageManager.inst["doctrines_window", "transistional"]}</color>\n{str1}\n{LanguageManager.inst["doctrines_window", "inflationM"]}\n{LanguageManager.inst["doctrines_window", "corruptionM"]}\n{LanguageManager.inst["doctrines_window", "forgeryM"]}\n{LanguageManager.inst["doctrines_window", "importM"]}";
    else
      str2 = $"<color=#ff00ffff>{LanguageManager.inst["doctrines_window", "type"]}:</color> <color=#0000ffff>{LanguageManager.inst["doctrines_window", "capitalism"]}</color>\n{str1}\n{LanguageManager.inst["doctrines_window", "inflationM"]}\n{LanguageManager.inst["doctrines_window", "corruptionM"]}\n{LanguageManager.inst["doctrines_window", "forgeryM"]}\n{LanguageManager.inst["doctrines_window", "importM"]}";
    for (int index = 0; index < numArray.Length; ++index)
      numArray[index] /= 2f;
    int num2 = 0;
    int num3 = 0;
    float ipi = StatisticUtils.GetIPI(gameState);
    AbstractDoctrine.DoctrineBranchType branch2 = variant.branch;
    int number2 = variant.number;
    switch (branch2)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number2 == 0)
        {
          num2 = 5;
          textFormatter1.AddIncomeSource(gameState, -25f, true, IncomeSource.MilitaryIndustrialComplex);
          textFormatter1.AddIncomeSource(gameState, -25f, true, IncomeSource.HeavyIndustry);
          textFormatter1.AddPoliticalPower(ipi * 3f);
          textFormatter1.AddAgroEffectiveness(ipi / 3f);
          textFormatter1.AddHousingLevel(ipi / 5f);
          textFormatter1.AddHeavyIndustryEffectiveness(ipi / 3f);
          textFormatter1.AddEmploymentLevel(3f);
          textFormatter1.AddForgeryLevel(2f);
          textFormatter1.AddOrderLevel(ipi / 5f);
          textFormatter1.AddCompetitivenessLevel(-1f);
          textFormatter1.AddLightIndustryEffectiveness(-1f);
          textFormatter1.AddServicesEffectiveness(-3f);
          textFormatter2.AddEconomicalMutualExclusiveText(gameState, 0);
          if ((double) numArray[7] != 0.0)
            textFormatter3.AddArmyIndustryEffectiveness(numArray[7]);
          if ((double) numArray[5] != 0.0)
            textFormatter3.AddHeavyIndustryEffectiveness(numArray[5]);
          if ((double) numArray[1] != 0.0)
            textFormatter3.AddForgeryLevel(numArray[1]);
          if ((double) numArray[8] != 0.0)
            textFormatter3.AddCompetitivenessLevel(numArray[8]);
          if ((double) numArray[2] != 0.0)
            textFormatter3.AddLightIndustryEffectiveness(numArray[2]);
          if ((double) numArray[3] != 0.0)
            textFormatter3.AddServicesEffectiveness(numArray[3]);
          if ((double) numArray[0] != 0.0)
            textFormatter3.AddCorruptionLevel(numArray[0]);
          if ((double) numArray[4] != 0.0)
            textFormatter3.AddRadicalsPower(numArray[4]);
          if ((double) numArray[6] != 0.0)
            textFormatter3.AddSelfFulfillment(numArray[6]);
          if ((double) numArray[9] != 0.0)
          {
            textFormatter3.AddLuxuryGoodsLevel(numArray[9]);
            break;
          }
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        if (number2 == 0)
        {
          num2 = 5;
          textFormatter1.AddIncomeSource(gameState, 25f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, 25f, true, IncomeSource.HeavyIndustry).AddEducation(1f).AddEducationAccess(1f).AddEmploymentLevel(2f).AddHousingLevel(2f).AddAgroEffectiveness(ipi / 3f).AddArmyIndustryEffectiveness(ipi / 3f).AddHeavyIndustryEffectiveness(ipi / 3f).AddLightIndustryEffectiveness(ipi / 3f).AddMilitaryPoints(ipi / 2f).AddPhysicsPoints(ipi / 2f).AddCyberneticPoints(ipi / 2f).AddCorruptionLevel(-1f).AddFreedomLevel(-1f).AddRadicalsPower(1f).AddLiberalizationLevel(1f).AddForgeryLevel(2f).AddPoliticalPower(-25f).AddSubjectRels(gameState, Countries.USSR, -2f, change_name: true);
          textFormatter2.AddEconomicalMutualExclusiveText(gameState, 0);
          if ((double) numArray[7] != 0.0)
            textFormatter3.AddArmyIndustryEffectiveness(numArray[7]);
          if ((double) numArray[5] != 0.0)
            textFormatter3.AddHeavyIndustryEffectiveness(numArray[5]);
          if ((double) numArray[2] != 0.0)
            textFormatter3.AddLightIndustryEffectiveness(numArray[2]);
          if ((double) numArray[3] != 0.0)
            textFormatter3.AddServicesEffectiveness(numArray[3]);
          if ((double) numArray[6] != 0.0)
            textFormatter3.AddSelfFulfillment(numArray[6]);
          if ((double) numArray[1] != 0.0)
            textFormatter3.AddForgeryLevel(numArray[1]);
          if ((double) numArray[0] != 0.0)
            textFormatter3.AddCorruptionLevel(numArray[0]);
          if ((double) numArray[4] != 0.0)
            textFormatter3.AddRadicalsPower(numArray[4]);
          if ((double) numArray[8] > 0.0)
            textFormatter3.AddCompetitivenessLevel(numArray[8]);
          if ((double) numArray[9] > 0.0)
          {
            textFormatter3.AddLuxuryGoodsLevel(numArray[9]);
            break;
          }
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number2)
        {
          case 0:
            num2 = -3;
            textFormatter1.AddAgroEffectiveness(ipi / 3f);
            textFormatter1.AddLightIndustryEffectiveness(ipi / 3f);
            textFormatter1.AddHousingLevel(ipi / 3f);
            textFormatter1.AddFreedomLevel(5f);
            textFormatter1.AddCompetitivenessLevel(1f);
            textFormatter1.AddSelfFulfillment(4f);
            textFormatter1.AddCorruptionLevel(-3f);
            textFormatter1.AddRadicalsPower(-2f);
            textFormatter1.AddLiberalizationLevel(3f);
            textFormatter1.AddArmyIndustryEffectiveness(-3f);
            textFormatter1.AddHeavyIndustryEffectiveness(-3f);
            textFormatter1.AddPoliticalPower(-15f);
            textFormatter2.AddEconomicalMutualExclusiveText(gameState, 0);
            if ((double) numArray[2] != 0.0)
              textFormatter3.AddLightIndustryEffectiveness(numArray[2]);
            if ((double) numArray[8] != 0.0)
              textFormatter3.AddCompetitivenessLevel(numArray[8]);
            if ((double) numArray[6] != 0.0)
              textFormatter3.AddSelfFulfillment(numArray[6]);
            if ((double) numArray[0] != 0.0)
              textFormatter3.AddCorruptionLevel(numArray[0]);
            if ((double) numArray[1] != 0.0)
              textFormatter3.AddForgeryLevel(numArray[1]);
            if ((double) numArray[4] != 0.0)
              textFormatter3.AddRadicalsPower(numArray[4]);
            if ((double) numArray[7] != 0.0)
              textFormatter3.AddArmyIndustryEffectiveness(numArray[7]);
            if ((double) numArray[5] != 0.0)
              textFormatter3.AddHeavyIndustryEffectiveness(numArray[5]);
            if ((double) numArray[3] != 0.0)
              textFormatter3.AddServicesEffectiveness(numArray[3]);
            if ((double) numArray[9] != 0.0)
            {
              textFormatter3.AddLuxuryGoodsLevel(numArray[9]);
              break;
            }
            break;
          case 1:
            num2 = -5;
            num3 = -6;
            textFormatter1.AddAgroEffectiveness(ipi);
            textFormatter1.AddArmyIndustryEffectiveness(ipi);
            textFormatter1.AddHeavyIndustryEffectiveness(ipi);
            textFormatter1.AddLightIndustryEffectiveness(ipi);
            textFormatter1.AddServicesEffectiveness(ipi);
            textFormatter1.AddSelfFulfillment(ipi);
            textFormatter1.AddEmploymentLevel(ipi);
            textFormatter1.AddHousingLevel(ipi);
            textFormatter1.AddFreedomLevel(ipi);
            textFormatter1.AddForgeryLevel(-ipi);
            textFormatter1.AddCorruptionLevel(-ipi);
            textFormatter1.AddRadicalsPower(-ipi);
            textFormatter1.AddLiberalizationLevel(ipi);
            textFormatter2.AddEconomicalMutualExclusiveText(gameState, 0);
            if ((double) numArray[7] != 0.0)
              textFormatter3.AddArmyIndustryEffectiveness(numArray[7]);
            if ((double) numArray[5] != 0.0)
              textFormatter3.AddHeavyIndustryEffectiveness(numArray[5]);
            if ((double) numArray[2] != 0.0)
              textFormatter3.AddLightIndustryEffectiveness(numArray[2]);
            if ((double) numArray[3] != 0.0)
              textFormatter3.AddServicesEffectiveness(numArray[3]);
            if ((double) numArray[6] != 0.0)
              textFormatter3.AddSelfFulfillment(numArray[6]);
            if ((double) numArray[1] != 0.0)
              textFormatter3.AddForgeryLevel(numArray[1]);
            if ((double) numArray[0] != 0.0)
              textFormatter3.AddCorruptionLevel(numArray[0]);
            if ((double) numArray[4] != 0.0)
              textFormatter3.AddRadicalsPower(numArray[4]);
            if ((double) numArray[8] > 0.0)
              textFormatter3.AddCompetitivenessLevel(numArray[8]);
            if ((double) numArray[9] > 0.0)
            {
              textFormatter3.AddLuxuryGoodsLevel(numArray[9]);
              break;
            }
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        if (number2 == 0)
        {
          num2 = 5;
          textFormatter1.AddIncomeSource(gameState, 15f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, 15f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, 15f, true, IncomeSource.Agriculture).AddIncomeSource(gameState, 15f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, ipi).AddEmploymentLevel(2f).AddHousingLevel(3f).AddAgroEffectiveness(ipi / 3f).AddArmyIndustryEffectiveness(ipi / 3f).AddHeavyIndustryEffectiveness(ipi / 3f).AddPoliticalPower(25f).AddForgeryLevel(3f).AddSelfFulfillment(-1f).AddLuxuryGoodsLevel(-3f).AddFirstNeedsGoods(-1f).AddCompetitivenessLevel(-2f).AddFreedomLevel(-2f).AddServicesEffectiveness(-3f);
          textFormatter2.AddEconomicalMutualExclusiveText(gameState, 0);
          if ((double) numArray[7] != 0.0)
            textFormatter3.AddArmyIndustryEffectiveness(numArray[7]);
          if ((double) numArray[5] != 0.0)
            textFormatter3.AddHeavyIndustryEffectiveness(numArray[5]);
          if ((double) numArray[2] != 0.0)
            textFormatter3.AddLightIndustryEffectiveness(numArray[2]);
          if ((double) numArray[3] != 0.0)
            textFormatter3.AddServicesEffectiveness(numArray[3]);
          if ((double) numArray[6] != 0.0)
            textFormatter3.AddSelfFulfillment(numArray[6]);
          if ((double) numArray[1] != 0.0)
            textFormatter3.AddForgeryLevel(numArray[1]);
          if ((double) numArray[0] != 0.0)
            textFormatter3.AddCorruptionLevel(numArray[0]);
          if ((double) numArray[4] != 0.0)
            textFormatter3.AddRadicalsPower(numArray[4]);
          if ((double) numArray[8] > 0.0)
            textFormatter3.AddCompetitivenessLevel(numArray[8]);
          if ((double) numArray[9] > 0.0)
          {
            textFormatter3.AddLuxuryGoodsLevel(numArray[9]);
            break;
          }
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number2)
        {
          case 0:
            num2 = 0;
            num3 = 2;
            textFormatter1.AddIncomeSource(gameState, 50f, true, IncomeSource.Agriculture);
            textFormatter1.AddIncomeSource(gameState, 10f, true, IncomeSource.LightIndustry);
            textFormatter1.AddIncomeSource(gameState, -50f, true, IncomeSource.HeavyIndustry);
            textFormatter1.AddIncomeSource(gameState, -10f, true, IncomeSource.MilitaryIndustrialComplex);
            textFormatter1.AddAgroEffectiveness(ipi);
            textFormatter1.AddHousingLevel(ipi / 3f);
            textFormatter1.AddLightIndustryEffectiveness(ipi / 3f);
            textFormatter1.AddEmploymentLevel(1f);
            textFormatter1.AddForgeryLevel(1f);
            textFormatter1.AddCorruptionLevel(1f);
            textFormatter1.AddServicesEffectiveness(-1f);
            textFormatter1.AddHeavyIndustryEffectiveness((float) (-(double) ipi / 3.0));
            textFormatter2.AddEconomicalMutualExclusiveText(gameState, 1);
            if ((double) numArray[2] != 0.0)
              textFormatter3.AddLightIndustryEffectiveness(numArray[2]);
            if ((double) numArray[1] != 0.0)
              textFormatter3.AddForgeryLevel(numArray[1]);
            if ((double) numArray[0] != 0.0)
              textFormatter3.AddCorruptionLevel(numArray[0]);
            if ((double) numArray[3] != 0.0)
              textFormatter3.AddServicesEffectiveness(numArray[3]);
            if ((double) numArray[7] != 0.0)
              textFormatter3.AddArmyIndustryEffectiveness(numArray[7]);
            if ((double) numArray[5] != 0.0)
              textFormatter3.AddHeavyIndustryEffectiveness(numArray[5]);
            if ((double) numArray[4] != 0.0)
              textFormatter3.AddRadicalsPower(numArray[4]);
            if ((double) numArray[6] != 0.0)
              textFormatter3.AddSelfFulfillment(numArray[6]);
            if ((double) numArray[8] != 0.0)
              textFormatter3.AddCompetitivenessLevel(numArray[8]);
            if ((double) numArray[9] != 0.0)
            {
              textFormatter3.AddLuxuryGoodsLevel(numArray[9]);
              break;
            }
            break;
          case 1:
            num2 = 0;
            num3 = 2;
            textFormatter1.AddIncomeSource(gameState, 25f, true, IncomeSource.HeavyIndustry);
            textFormatter1.AddIncomeSource(gameState, 25f, true, IncomeSource.Services);
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter1.AddCountryRelations(gameState, (float) (5 - gameState.Defcon), Countries.USA, change_name: true);
            if ((double) gameState.EmploymentLevel > 80.0)
              textFormatter1.AddServicesEffectiveness(3f);
            else
              textFormatter1.AddServicesEffectiveness(4f);
            textFormatter1.AddLightIndustryEffectiveness(3f);
            textFormatter1.AddFirstNeedsGoods(2f);
            textFormatter1.AddFreedomLevel(2f);
            textFormatter1.AddAgroEffectiveness(1f);
            textFormatter1.AddIntelligentsiaLoyalty(1f);
            textFormatter1.AddLiberalizationLevel(-2f);
            textFormatter1.AddForgeryLevel(2f);
            textFormatter1.AddCorruptionLevel(2f);
            textFormatter1.AddEmploymentLevel((float) (-(10.0 - (double) ipi) / 2.0));
            textFormatter1.AddHeavyIndustryEffectiveness(-3f);
            textFormatter1.AddSelfFulfillment(-6f);
            textFormatter1.AddIncomeSource(gameState, (float) -gameState.Population / 500f);
            textFormatter2.AddEconomicalMutualExclusiveText(gameState, 1);
            if ((double) numArray[3] != 0.0)
              textFormatter3.AddServicesEffectiveness(numArray[3]);
            if ((double) numArray[2] != 0.0)
              textFormatter3.AddLightIndustryEffectiveness(numArray[2]);
            if ((double) numArray[1] != 0.0)
              textFormatter3.AddForgeryLevel(numArray[1]);
            if ((double) numArray[0] != 0.0)
              textFormatter3.AddCorruptionLevel(numArray[0]);
            if ((double) numArray[7] != 0.0)
              textFormatter3.AddArmyIndustryEffectiveness(numArray[7]);
            if ((double) numArray[7] != 0.0)
              textFormatter3.AddHeavyIndustryEffectiveness(numArray[5]);
            if ((double) numArray[6] != 0.0)
              textFormatter3.AddSelfFulfillment(numArray[6]);
            if ((double) numArray[4] != 0.0)
              textFormatter3.AddRadicalsPower(numArray[4]);
            if ((double) numArray[8] != 0.0)
              textFormatter3.AddCompetitivenessLevel(numArray[8]);
            if ((double) numArray[9] != 0.0)
            {
              textFormatter3.AddLuxuryGoodsLevel(numArray[9]);
              break;
            }
            break;
          case 2:
            num2 = -5;
            num3 = 6;
            textFormatter1.AddIncomeSource(gameState, 10f, true, IncomeSource.MilitaryIndustrialComplex);
            textFormatter1.AddIncomeSource(gameState, 10f, true, IncomeSource.HeavyIndustry);
            textFormatter1.AddIncomeSource(gameState, 10f, true, IncomeSource.Agriculture);
            textFormatter1.AddIncomeSource(gameState, 10f, true, IncomeSource.LightIndustry);
            textFormatter1.AddIncomeSource(gameState, 10f, true, IncomeSource.Services);
            textFormatter1.AddIncomeSource(gameState, ipi * 2f);
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter1.AddCountryRelations(gameState, (float) (10 - gameState.Defcon), Countries.USA, change_name: true);
            if ((double) gameState.EmploymentLevel > 70.0)
              textFormatter1.AddServicesEffectiveness(7f);
            else
              textFormatter1.AddServicesEffectiveness(8f);
            textFormatter1.AddIntelligentsiaLoyalty(5f);
            textFormatter1.AddCompetitivenessLevel(5f);
            textFormatter1.AddLightIndustryEffectiveness(5f);
            textFormatter1.AddFreedomLevel(5f);
            textFormatter1.AddAgroEffectiveness(3f);
            textFormatter1.AddLiberalizationLevel(-6f);
            textFormatter1.AddCorruptionLevel(8f);
            textFormatter1.AddHeavyIndustryEffectiveness(-8f);
            textFormatter1.AddEmploymentLevel((float) (-(10.0 - (double) ipi) * 3.0));
            textFormatter1.AddSelfFulfillment(-11f);
            textFormatter2.AddEconomicalMutualExclusiveText(gameState, 2);
            if ((double) numArray[3] != 0.0)
              textFormatter3.AddServicesEffectiveness(numArray[3]);
            if ((double) numArray[8] != 0.0)
              textFormatter3.AddCompetitivenessLevel(numArray[8]);
            if ((double) numArray[2] != 0.0)
              textFormatter3.AddLightIndustryEffectiveness(numArray[2]);
            if ((double) numArray[0] != 0.0)
              textFormatter3.AddCorruptionLevel(numArray[0]);
            if ((double) numArray[7] != 0.0)
              textFormatter3.AddArmyIndustryEffectiveness(numArray[7]);
            if ((double) numArray[5] != 0.0)
              textFormatter3.AddHeavyIndustryEffectiveness(numArray[5]);
            if ((double) numArray[6] != 0.0)
              textFormatter3.AddSelfFulfillment(numArray[6]);
            if ((double) numArray[1] != 0.0)
              textFormatter3.AddForgeryLevel(numArray[1]);
            if ((double) numArray[4] != 0.0)
              textFormatter3.AddRadicalsPower(numArray[4]);
            if ((double) numArray[9] != 0.0)
            {
              textFormatter3.AddLuxuryGoodsLevel(numArray[9]);
              break;
            }
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number2)
        {
          case 0:
            num2 = 5;
            textFormatter1.AddIncomeSource(gameState, 15f, true, IncomeSource.Services);
            textFormatter1.AddLightIndustryEffectiveness(-1f);
            textFormatter1.AddServicesEffectiveness(-2f);
            textFormatter1.AddSelfFulfillment(1f);
            textFormatter1.AddCompetitivenessLevel(1f);
            textFormatter1.AddHeavyIndustryEffectiveness(ipi / 2f);
            textFormatter1.AddArmyIndustryEffectiveness(-2f);
            textFormatter1.AddEmploymentLevel(1f);
            textFormatter1.AddFreedomLevel(1f);
            textFormatter1.AddFirstNeedsGoods(1f);
            textFormatter1.AddCorruptionLevel(3f);
            textFormatter1.AddForgeryLevel(1f);
            textFormatter1.AddIncomeSource(gameState, -5f, true, IncomeSource.MilitaryIndustrialComplex);
            textFormatter1.AddIncomeSource(gameState, -5f, true, IncomeSource.HeavyIndustry);
            textFormatter2.AddEconomicalMutualExclusiveText(gameState, 0);
            if ((double) numArray[2] != 0.0)
              textFormatter3.AddLightIndustryEffectiveness(numArray[2]);
            if ((double) numArray[3] != 0.0)
              textFormatter3.AddServicesEffectiveness(numArray[3]);
            if ((double) numArray[6] != 0.0)
              textFormatter3.AddSelfFulfillment(numArray[6]);
            if ((double) numArray[8] != 0.0)
              textFormatter3.AddCompetitivenessLevel(numArray[8]);
            if ((double) numArray[5] != 0.0)
              textFormatter3.AddHeavyIndustryEffectiveness(numArray[5]);
            if ((double) numArray[7] != 0.0)
              textFormatter3.AddArmyIndustryEffectiveness(numArray[7]);
            if ((double) numArray[0] != 0.0)
              textFormatter3.AddCorruptionLevel(numArray[0]);
            if ((double) numArray[1] != 0.0)
              textFormatter3.AddForgeryLevel(numArray[1]);
            if ((double) numArray[4] != 0.0)
              textFormatter3.AddRadicalsPower(numArray[4]);
            if ((double) numArray[9] != 0.0)
            {
              textFormatter3.AddLuxuryGoodsLevel(numArray[9]);
              break;
            }
            break;
          case 1:
            num2 = 0;
            num3 = 2;
            textFormatter1.AddIncomeSource(gameState, 20f, true, IncomeSource.Agriculture);
            textFormatter1.AddIncomeSource(gameState, 20f, true, IncomeSource.LightIndustry);
            textFormatter1.AddIncomeSource(gameState, 20f, true, IncomeSource.Services);
            textFormatter1.AddIncomeSource(gameState, ipi / 2f);
            textFormatter1.AddLightIndustryEffectiveness(1f);
            textFormatter1.AddForgeryLevel(-1f);
            textFormatter1.AddServicesEffectiveness(1f);
            textFormatter1.AddHeavyIndustryEffectiveness(ipi / 2f);
            textFormatter1.AddArmyIndustryEffectiveness(1f);
            textFormatter1.AddAgroEffectiveness(ipi / 2f);
            textFormatter1.AddCompetitivenessLevel(1f);
            textFormatter1.AddCorruptionLevel(3f);
            textFormatter1.AddEmploymentLevel(-1f);
            textFormatter1.AddSelfFulfillment(-3f);
            textFormatter2.AddEconomicalMutualExclusiveText(gameState, 1);
            if ((double) numArray[2] != 0.0)
              textFormatter3.AddLightIndustryEffectiveness(numArray[2]);
            if ((double) numArray[1] != 0.0)
              textFormatter3.AddForgeryLevel(numArray[1]);
            if ((double) numArray[3] != 0.0)
              textFormatter3.AddServicesEffectiveness(numArray[3]);
            if ((double) numArray[5] != 0.0)
              textFormatter3.AddHeavyIndustryEffectiveness(numArray[5]);
            if ((double) numArray[7] != 0.0)
              textFormatter3.AddArmyIndustryEffectiveness(numArray[7]);
            if ((double) numArray[8] != 0.0)
              textFormatter3.AddCompetitivenessLevel(numArray[8]);
            if ((double) numArray[0] != 0.0)
              textFormatter3.AddCorruptionLevel(numArray[0]);
            if ((double) numArray[6] != 0.0)
              textFormatter3.AddSelfFulfillment(numArray[6]);
            if ((double) numArray[4] != 0.0)
              textFormatter3.AddRadicalsPower(numArray[4]);
            if ((double) numArray[9] != 0.0)
            {
              textFormatter3.AddLuxuryGoodsLevel(numArray[9]);
              break;
            }
            break;
          case 2:
            num2 = -5;
            num3 = 6;
            textFormatter1.AddIncomeSource(gameState, 50f, true, IncomeSource.HeavyIndustry);
            textFormatter1.AddIncomeSource(gameState, ipi / 3f);
            textFormatter1.AddCyberneticPoints(ipi / 2f);
            textFormatter1.AddLightIndustryEffectiveness(10f - ipi);
            textFormatter1.AddArmyIndustryEffectiveness(10f - ipi);
            textFormatter1.AddAgroEffectiveness(10f - ipi);
            textFormatter1.AddIntelligentsiaLoyalty(-3f);
            textFormatter1.AddLiberalizationLevel(-8f);
            textFormatter1.AddHeavyIndustryEffectiveness(10f - ipi);
            textFormatter1.AddCorruptionLevel(ipi * 1.2f);
            textFormatter1.AddServicesEffectiveness(10f - ipi);
            textFormatter1.AddEmploymentLevel((float) -(10.0 - (double) ipi));
            textFormatter1.AddSelfFulfillment(-8f);
            textFormatter1.AddFreedomLevel(-2f);
            textFormatter2.AddEconomicalMutualExclusiveText(gameState, 2);
            if ((double) numArray[2] != 0.0)
              textFormatter3.AddLightIndustryEffectiveness(numArray[2]);
            if ((double) numArray[7] != 0.0)
              textFormatter3.AddArmyIndustryEffectiveness(numArray[7]);
            if ((double) numArray[5] != 0.0)
              textFormatter3.AddHeavyIndustryEffectiveness(numArray[5]);
            if ((double) numArray[3] != 0.0)
              textFormatter3.AddServicesEffectiveness(numArray[3]);
            if ((double) numArray[6] != 0.0)
              textFormatter3.AddSelfFulfillment(numArray[6]);
            if ((double) numArray[1] != 0.0)
              textFormatter3.AddForgeryLevel(numArray[1]);
            if ((double) numArray[0] != 0.0)
              textFormatter3.AddCorruptionLevel(numArray[0]);
            if ((double) numArray[4] != 0.0)
              textFormatter3.AddRadicalsPower(numArray[4]);
            if ((double) numArray[8] != 0.0)
              textFormatter3.AddCompetitivenessLevel(numArray[8]);
            if ((double) numArray[9] != 0.0)
            {
              textFormatter3.AddLuxuryGoodsLevel(numArray[9]);
              break;
            }
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number2)
        {
          case 0:
            num2 = 0;
            num3 = 2;
            textFormatter1.AddIncomeSource(gameState, 20f, true, IncomeSource.Agriculture);
            textFormatter1.AddIncomeSource(gameState, 20f, true, IncomeSource.LightIndustry);
            textFormatter1.AddIncomeSource(gameState, 20f, true, IncomeSource.Services);
            textFormatter1.AddIncomeSource(gameState, -20f, true, IncomeSource.MilitaryIndustrialComplex);
            textFormatter1.AddIncomeSource(gameState, -20f, true, IncomeSource.HeavyIndustry);
            textFormatter1.AddIncomeSource(gameState, (float) (-(double) ipi * 2.0));
            textFormatter1.AddSelfFulfillment(3f);
            textFormatter1.AddAgroEffectiveness(ipi / 2f);
            textFormatter1.AddFirstNeedsGoods(1f);
            textFormatter1.AddLuxuryGoodsLevel(1f);
            textFormatter1.AddFreedomLevel(1f);
            textFormatter1.AddForgeryLevel(-1f);
            textFormatter1.AddUnityLevel((float) (-(double) ipi / 2.0));
            textFormatter1.AddCompetitivenessLevel(-1f);
            textFormatter1.AddLiberalizationLevel(2f);
            textFormatter1.AddCorruptionLevel(1f);
            textFormatter1.AddRadicalsPower(1f);
            textFormatter1.AddEmploymentLevel((float) -(10.0 / (double) ipi));
            textFormatter1.AddPoliticalPower(-15f);
            textFormatter2.AddEconomicalMutualExclusiveText(gameState, 1);
            if ((double) numArray[6] != 0.0)
              textFormatter3.AddSelfFulfillment(numArray[6]);
            if ((double) numArray[9] != 0.0)
              textFormatter3.AddLuxuryGoodsLevel(numArray[9]);
            if ((double) numArray[1] != 0.0)
              textFormatter3.AddForgeryLevel(numArray[1]);
            if ((double) numArray[8] != 0.0)
              textFormatter3.AddCompetitivenessLevel(numArray[8]);
            if ((double) numArray[0] != 0.0)
              textFormatter3.AddCorruptionLevel(numArray[0]);
            if ((double) numArray[4] != 0.0)
              textFormatter3.AddRadicalsPower(numArray[4]);
            if ((double) numArray[2] != 0.0)
              textFormatter3.AddLightIndustryEffectiveness(numArray[2]);
            if ((double) numArray[3] != 0.0)
              textFormatter3.AddServicesEffectiveness(numArray[3]);
            if ((double) numArray[5] != 0.0)
              textFormatter3.AddHeavyIndustryEffectiveness(numArray[5]);
            if ((double) numArray[7] != 0.0)
            {
              textFormatter3.AddHeavyIndustryEffectiveness(numArray[7]);
              break;
            }
            break;
          case 1:
            num2 = 0;
            num3 = 2;
            textFormatter1.AddIncomeSource(gameState, 25f, true, IncomeSource.Agriculture);
            textFormatter1.AddIncomeSource(gameState, 25f, true, IncomeSource.LightIndustry);
            textFormatter1.AddIncomeSource(gameState, 25f, true, IncomeSource.Services);
            textFormatter1.AddIncomeSource(gameState, -30f, true, IncomeSource.MilitaryIndustrialComplex);
            textFormatter1.AddIncomeSource(gameState, -30f, true, IncomeSource.HeavyIndustry);
            textFormatter1.AddAgroEffectiveness(ipi);
            textFormatter1.AddCompetitivenessLevel(2f);
            textFormatter1.AddFreedomLevel(3f);
            textFormatter1.AddFirstNeedsGoods(1f);
            textFormatter1.AddLuxuryGoodsLevel(1f);
            textFormatter1.AddIntelligentsiaLoyalty(1f);
            textFormatter1.AddLiberalizationLevel(-2f);
            if ((double) gameState.EmploymentLevel > 70.0)
            {
              textFormatter1.AddServicesEffectiveness(5f);
              textFormatter1.AddLightIndustryEffectiveness(5f);
            }
            textFormatter1.AddForgeryLevel(-2f);
            textFormatter1.AddRadicalsPower(1f);
            textFormatter1.AddCorruptionLevel(3f);
            textFormatter1.AddUnityLevel((float) (-(double) ipi / 2.0));
            textFormatter1.AddHeavyIndustryEffectiveness(-5f);
            textFormatter1.AddArmyIndustryEffectiveness(-3f);
            textFormatter1.AddEmploymentLevel((float) -(10.0 / (double) ipi));
            textFormatter1.AddSelfFulfillment(-8f);
            textFormatter1.AddPoliticalPower(-15f);
            textFormatter2.AddEconomicalMutualExclusiveText(gameState, 1);
            if ((double) numArray[8] != 0.0)
              textFormatter3.AddCompetitivenessLevel(numArray[8]);
            if ((double) numArray[9] != 0.0)
              textFormatter3.AddLuxuryGoodsLevel(numArray[9]);
            if ((double) numArray[3] != 0.0)
              textFormatter3.AddServicesEffectiveness(numArray[3]);
            if ((double) numArray[2] != 0.0)
              textFormatter3.AddServicesEffectiveness(numArray[2]);
            if ((double) numArray[1] != 0.0)
              textFormatter3.AddForgeryLevel(numArray[1]);
            if ((double) numArray[4] != 0.0)
              textFormatter3.AddRadicalsPower(numArray[4]);
            if ((double) numArray[0] != 0.0)
              textFormatter3.AddCorruptionLevel(numArray[0]);
            if ((double) numArray[5] != 0.0)
              textFormatter3.AddHeavyIndustryEffectiveness(numArray[5]);
            if ((double) numArray[7] != 0.0)
              textFormatter3.AddArmyIndustryEffectiveness(numArray[7]);
            if ((double) numArray[6] != 0.0)
            {
              textFormatter3.AddSelfFulfillment(numArray[6]);
              break;
            }
            break;
          case 2:
            num2 = -5;
            num3 = 6;
            textFormatter1.AddIncomeSource(gameState, ipi * 10f).AddIncomeSource(gameState, 400f, true, IncomeSource.Agriculture).AddIncomeSource(gameState, -90f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, -90f, true, IncomeSource.Services).AddIncomeSource(gameState, -90f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, -90f, true, IncomeSource.HeavyIndustry).AddLightIndustryEffectiveness(5f).AddServicesEffectiveness(5f).AddCompetitivenessLevel(5f).AddFreedomLevel(8f).AddAgroEffectiveness(10f).AddLiberalizationLevel(3f).AddSelfFulfillment(-6f).AddEmploymentLevel((float) -(10.0 - (double) ipi)).AddEcology(-15f).AddText($"{LanguageManager.inst["conditions", "Adds52"]} {((double) gameState.EmploymentLevel > 70.0 ? "<sprite=0>" : "<sprite=1>")}").AddServicesEffectiveness(1f);
            textFormatter2.AddEconomicalMutualExclusiveText(gameState, 3);
            if ((double) numArray[2] != 0.0)
              textFormatter3.AddLightIndustryEffectiveness(numArray[2]);
            if ((double) numArray[8] != 0.0)
              textFormatter3.AddCompetitivenessLevel(numArray[8]);
            if ((double) numArray[6] != 0.0)
              textFormatter3.AddSelfFulfillment(numArray[6]);
            if ((double) numArray[0] != 0.0)
              textFormatter3.AddCorruptionLevel(numArray[0]);
            if ((double) numArray[1] != 0.0)
              textFormatter3.AddForgeryLevel(numArray[1]);
            if ((double) numArray[4] != 0.0)
              textFormatter3.AddRadicalsPower(numArray[4]);
            if ((double) numArray[7] != 0.0)
              textFormatter3.AddArmyIndustryEffectiveness(numArray[7]);
            if ((double) numArray[5] != 0.0)
              textFormatter3.AddHeavyIndustryEffectiveness(numArray[5]);
            if ((double) numArray[3] != 0.0)
              textFormatter3.AddServicesEffectiveness(numArray[3]);
            if ((double) numArray[9] != 0.0)
            {
              textFormatter3.AddLuxuryGoodsLevel(numArray[9]);
              break;
            }
            break;
        }
        break;
    }
    textFormatter1.AddText(LanguageManager.inst["modif_desc", "modifDoctrineInfl"] + ":", "blue", align: true);
    textFormatter1.AddText($"— «{LanguageManager.inst["modif_names", "modif16"]}»: {num2:+0.##;-0.##}", num2 < 0 ? "#006400" : "#FF0000");
    textFormatter1.AddText($"— «{LanguageManager.inst["modif_names", "modif88"]}»: {num3:+0.##;-0.##}", num3 < 0 ? "#006400" : "#FF0000");
    string transitionDescription = this.GetTransitionDescription(gameState);
    return textFormatter3.HasFormattedTexts ? $"{str2}\n<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num1}"]}\n{transitionDescription}\n<color=blue><align=center>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter1.NewFinalizeInColor()}\n{textFormatter2.Finalize()}\n<align=center><color=blue>{LanguageManager.inst["doctrines_window", "doctrineBad"]}:</color></align>\n{textFormatter3.NewFinalizeInColor()}" : $"{str2}\n<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num1}"]}\n{transitionDescription}\n<color=blue><align=center>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter1.NewFinalizeInColor()}\n{textFormatter2.Finalize()}";
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
    float ipi = StatisticUtils.GetIPI(gameState);
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.TypeOfEconomy].branch;
    int number = gameState.doctrines[DoctrineType.TypeOfEconomy].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.75f;
        incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.75f;
        break;
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        if (number != 0)
          break;
        incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 1.25f;
        incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 1.25f;
        break;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        if (number != 0)
          break;
        incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 1.15f;
        incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 1.15f;
        incomeByIncomeSources[IncomeSource.Agriculture] *= 1.15f;
        incomeByIncomeSources[IncomeSource.LightIndustry] *= 1.15f;
        incomeByIncomeSources[IncomeSource.Base] += ipi;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            incomeByIncomeSources[IncomeSource.Agriculture] *= 1.5f;
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 1.1f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.5f;
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.9f;
            return;
          case 1:
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 1.25f;
            incomeByIncomeSources[IncomeSource.Services] *= 1.25f;
            incomeByIncomeSources[IncomeSource.Base] -= (float) gameState.Population / 500f;
            return;
          case 2:
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 1.1f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 1.1f;
            incomeByIncomeSources[IncomeSource.Agriculture] *= 1.1f;
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 1.1f;
            incomeByIncomeSources[IncomeSource.Services] *= 1.1f;
            incomeByIncomeSources[IncomeSource.Base] += ipi * 2f;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            incomeByIncomeSources[IncomeSource.Services] *= 1.15f;
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.95f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.95f;
            return;
          case 1:
            incomeByIncomeSources[IncomeSource.Services] *= 1.2f;
            incomeByIncomeSources[IncomeSource.Agriculture] *= 1.2f;
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 1.2f;
            incomeByIncomeSources[IncomeSource.Base] += ipi / 2f;
            return;
          case 2:
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 1.5f;
            incomeByIncomeSources[IncomeSource.Base] += ipi / 3f;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.8f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.8f;
            incomeByIncomeSources[IncomeSource.Agriculture] *= 1.2f;
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 1.2f;
            incomeByIncomeSources[IncomeSource.Services] *= 1.2f;
            incomeByIncomeSources[IncomeSource.Base] -= ipi * 2f;
            return;
          case 1:
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.7f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.7f;
            incomeByIncomeSources[IncomeSource.Agriculture] *= 1.25f;
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 1.25f;
            incomeByIncomeSources[IncomeSource.Services] *= 1.25f;
            return;
          case 2:
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.1f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.1f;
            incomeByIncomeSources[IncomeSource.Agriculture] *= 4f;
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 0.1f;
            incomeByIncomeSources[IncomeSource.Services] *= 0.1f;
            incomeByIncomeSources[IncomeSource.Base] += ipi * 10f;
            return;
          default:
            return;
        }
    }
  }

  public override void DoInfluence(GameState gameState)
  {
    float ipi = StatisticUtils.GetIPI(gameState);
    AbstractDoctrine.DoctrineBranchType branch1 = gameState.doctrines[DoctrineType.TypeOfEconomy].branch;
    int number1 = gameState.doctrines[DoctrineType.TypeOfEconomy].number;
    switch (branch1)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number1 == 0)
        {
          gameState.AgroEffectiveness += ipi / 3f;
          --gameState.CompetitivenessLevel;
          gameState.EmploymentLevel += 3f;
          gameState.ForgeryLevel += 2f;
          gameState.HousingLevel += ipi / 5f;
          gameState.OrderLevel += ipi / 5f;
          gameState.HeavyIndustryEffectiveness += ipi / 3f;
          --gameState.LightIndustryEffectiveness;
          gameState.ServicesEffectiveness -= 3f;
          gameState.PoliticalPower += ipi * 3f;
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        if (number1 == 0)
        {
          gameState.AgroEffectiveness += ipi / 3f;
          gameState.EmploymentLevel += 2f;
          gameState.ForgeryLevel += 2f;
          gameState.HousingLevel += 2f;
          gameState.ArmyIndustryEffectiveness += ipi / 3f;
          gameState.HeavyIndustryEffectiveness += ipi / 3f;
          gameState.LightIndustryEffectiveness += ipi / 3f;
          ++gameState.CorruptionLevel;
          --gameState.FreedomLevel;
          ++gameState.EducationAccess;
          ++gameState.Education;
          gameState.PoliticalPower -= 25f;
          ++gameState.RadicalsPower;
          ++gameState.LiberalizationLevel;
          using (IEnumerator<KeyValuePair<Countries, Country>> enumerator = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
          {
            Countries? puppetOf = c.Value.puppetOf;
            Countries playerCountry = gameState.playerCountry;
            return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && c.Value.puppetType < Country.PuppetType.PuppetOtherState;
          })).GetEnumerator())
          {
            while (enumerator.MoveNext())
              enumerator.Current.Value.RelationshipWithPlayer -= 2f;
            break;
          }
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number1)
        {
          case 0:
            gameState.SelfFulfillment += 4f;
            gameState.AgroEffectiveness += ipi / 3f;
            ++gameState.CompetitivenessLevel;
            gameState.HousingLevel += ipi / 3f;
            gameState.ArmyIndustryEffectiveness -= 3f;
            gameState.HeavyIndustryEffectiveness -= 3f;
            gameState.LightIndustryEffectiveness += ipi / 3f;
            gameState.ServicesEffectiveness += ipi / 3f;
            gameState.FreedomLevel += 5f;
            gameState.RadicalsPower -= 2f;
            gameState.PoliticalPower -= 15f;
            break;
          case 1:
            gameState.SelfFulfillment += ipi;
            gameState.AgroEffectiveness += ipi;
            gameState.EmploymentLevel += ipi;
            gameState.ForgeryLevel -= ipi;
            gameState.CorruptionLevel -= ipi;
            gameState.HousingLevel += ipi;
            gameState.ArmyIndustryEffectiveness += ipi;
            gameState.HeavyIndustryEffectiveness += ipi;
            gameState.LightIndustryEffectiveness += ipi;
            gameState.ServicesEffectiveness += ipi;
            gameState.FreedomLevel += ipi;
            gameState.LiberalizationLevel -= 3f;
            gameState.RadicalsPower -= ipi;
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        if (number1 == 0)
        {
          gameState.AgroEffectiveness += ipi / 3f;
          gameState.CompetitivenessLevel -= 2f;
          gameState.EmploymentLevel += 2f;
          gameState.ForgeryLevel += 3f;
          gameState.HousingLevel += 3f;
          gameState.ArmyIndustryEffectiveness += ipi / 3f;
          gameState.HeavyIndustryEffectiveness += ipi / 3f;
          gameState.ServicesEffectiveness -= 3f;
          gameState.PoliticalPower += 25f;
          gameState.LuxuryGoodsLevel -= 3f;
          --gameState.FirstNeedsGoods;
          gameState.FreedomLevel -= 2f;
          --gameState.SelfFulfillment;
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number1)
        {
          case 0:
            gameState.AgroEffectiveness += ipi;
            ++gameState.EmploymentLevel;
            ++gameState.CorruptionLevel;
            ++gameState.ForgeryLevel;
            gameState.HousingLevel += ipi / 3f;
            gameState.HeavyIndustryEffectiveness -= ipi / 3f;
            gameState.LightIndustryEffectiveness += ipi / 3f;
            --gameState.ServicesEffectiveness;
            break;
          case 1:
            gameState.SelfFulfillment -= 6f;
            gameState.countries[Countries.USA].RelationshipWithPlayer += (float) (5 - gameState.Defcon);
            ++gameState.IntelligentsiaLoyalty;
            gameState.LightIndustryEffectiveness += 3f;
            gameState.ServicesEffectiveness += 3f;
            gameState.HeavyIndustryEffectiveness -= 3f;
            ++gameState.AgroEffectiveness;
            gameState.EmploymentLevel -= (float) ((10.0 - (double) ipi) / 2.0);
            if ((double) gameState.EmploymentLevel > 80.0)
              ++gameState.ServicesEffectiveness;
            gameState.CorruptionLevel += 2f;
            gameState.ForgeryLevel += 2f;
            gameState.CompetitivenessLevel += 2f;
            gameState.FirstNeedsGoods += 2f;
            gameState.FreedomLevel += 2f;
            gameState.LiberalizationLevel -= 2f;
            break;
          case 2:
            gameState.SelfFulfillment -= 11f;
            gameState.countries[Countries.USA].RelationshipWithPlayer += (float) (10 - gameState.Defcon);
            gameState.IntelligentsiaLoyalty += 5f;
            gameState.LightIndustryEffectiveness += 5f;
            gameState.ServicesEffectiveness += 7f;
            gameState.HeavyIndustryEffectiveness -= 8f;
            gameState.AgroEffectiveness += 3f;
            gameState.EmploymentLevel -= (float) ((10.0 - (double) ipi) * 3.0);
            if ((double) gameState.EmploymentLevel > 70.0)
              ++gameState.ServicesEffectiveness;
            gameState.CorruptionLevel += 8f;
            gameState.CompetitivenessLevel += 5f;
            gameState.FreedomLevel += 5f;
            gameState.LiberalizationLevel -= 6f;
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number1)
        {
          case 0:
            ++gameState.SelfFulfillment;
            gameState.CorruptionLevel += 3f;
            ++gameState.ForgeryLevel;
            --gameState.LightIndustryEffectiveness;
            gameState.ServicesEffectiveness -= 2f;
            ++gameState.CompetitivenessLevel;
            gameState.HeavyIndustryEffectiveness += ipi / 2f;
            gameState.ArmyIndustryEffectiveness -= 2f;
            ++gameState.EmploymentLevel;
            ++gameState.FreedomLevel;
            ++gameState.FirstNeedsGoods;
            break;
          case 1:
            gameState.CorruptionLevel += 3f;
            ++gameState.LightIndustryEffectiveness;
            ++gameState.ServicesEffectiveness;
            ++gameState.CompetitivenessLevel;
            ++gameState.HeavyIndustryEffectiveness;
            ++gameState.ArmyIndustryEffectiveness;
            gameState.AgroEffectiveness += ipi / 2f;
            --gameState.ForgeryLevel;
            --gameState.EmploymentLevel;
            gameState.SelfFulfillment -= 3f;
            break;
          case 2:
            gameState.SelfFulfillment -= 8f;
            gameState.IntelligentsiaLoyalty -= 3f;
            gameState.LightIndustryEffectiveness += 10f - ipi;
            gameState.ServicesEffectiveness += 10f - ipi;
            gameState.HeavyIndustryEffectiveness += 10f - ipi;
            gameState.ArmyIndustryEffectiveness += 10f - ipi;
            gameState.AgroEffectiveness += 10f - ipi;
            gameState.EmploymentLevel -= 10f - ipi;
            gameState.CorruptionLevel += ipi * 1.2f;
            gameState.LiberalizationLevel -= 8f;
            gameState.FreedomLevel -= 2f;
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number1)
        {
          case 0:
            gameState.SelfFulfillment += 3f;
            gameState.AgroEffectiveness += ipi / 2f;
            --gameState.CompetitivenessLevel;
            gameState.UnityLevel -= ipi / 2f;
            gameState.EmploymentLevel -= 10f - ipi;
            --gameState.ForgeryLevel;
            ++gameState.CorruptionLevel;
            ++gameState.RadicalsPower;
            gameState.PoliticalPower -= 15f;
            ++gameState.FirstNeedsGoods;
            ++gameState.LuxuryGoodsLevel;
            ++gameState.FreedomLevel;
            gameState.LiberalizationLevel += 2f;
            break;
          case 1:
            gameState.SelfFulfillment -= 8f;
            gameState.AgroEffectiveness += ipi;
            gameState.CompetitivenessLevel += 2f;
            gameState.UnityLevel -= ipi / 2f;
            gameState.EmploymentLevel -= 10f - ipi;
            if ((double) gameState.EmploymentLevel > 70.0)
            {
              gameState.ServicesEffectiveness += 5f;
              gameState.LightIndustryEffectiveness += 5f;
            }
            gameState.ForgeryLevel -= 2f;
            gameState.CorruptionLevel += 3f;
            ++gameState.RadicalsPower;
            gameState.PoliticalPower -= 15f;
            ++gameState.FirstNeedsGoods;
            ++gameState.LuxuryGoodsLevel;
            gameState.FreedomLevel += 3f;
            ++gameState.IntelligentsiaLoyalty;
            gameState.ArmyIndustryEffectiveness -= 3f;
            gameState.HeavyIndustryEffectiveness -= 5f;
            gameState.LiberalizationLevel -= 2f;
            break;
          case 2:
            gameState.SelfFulfillment -= 6f;
            gameState.LightIndustryEffectiveness += 5f;
            gameState.ServicesEffectiveness += 5f;
            gameState.AgroEffectiveness += 10f;
            gameState.EmploymentLevel -= 10f - ipi;
            if ((double) gameState.EmploymentLevel > 70.0)
              ++gameState.ServicesEffectiveness;
            gameState.CompetitivenessLevel += 5f;
            gameState.FreedomLevel += 8f;
            gameState.LiberalizationLevel += 3f;
            gameState.Ecology -= 15f;
            break;
        }
        break;
    }
    AbstractDoctrine.DoctrineBranchType branch2 = gameState.doctrines[DoctrineType.PricingPolicy].branch;
    int number2 = gameState.doctrines[DoctrineType.PricingPolicy].number;
    switch (branch2)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number2 == 0 && (DoctrineUtils.IsPlannedEconomy(gameState) || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.TypeOfEconomy].number == 2))
        {
          ++gameState.CorruptionLevel;
          gameState.ForgeryLevel += 0.5f;
          gameState.LightIndustryEffectiveness -= 0.5f;
          gameState.HeavyIndustryEffectiveness -= 1.5f;
          --gameState.SelfFulfillment;
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number2)
        {
          case 0:
            if (!DoctrineUtils.IsTransisitionalEconomy(gameState))
            {
              gameState.CorruptionLevel += 0.5f;
              ++gameState.ForgeryLevel;
              gameState.LightIndustryEffectiveness -= 0.5f;
              gameState.ServicesEffectiveness -= 1.5f;
              ++gameState.RadicalsPower;
              break;
            }
            break;
          case 1:
            if (!DoctrineUtils.IsPlannedEconomy(gameState))
            {
              gameState.CorruptionLevel += 0.5f;
              ++gameState.ForgeryLevel;
              gameState.LightIndustryEffectiveness -= 0.5f;
              gameState.ServicesEffectiveness -= 1.5f;
              ++gameState.RadicalsPower;
              break;
            }
            break;
          case 2:
            if (!DoctrineUtils.IsPlannedEconomy(gameState))
            {
              ++gameState.CorruptionLevel;
              gameState.ForgeryLevel += 2f;
              --gameState.LightIndustryEffectiveness;
              gameState.ServicesEffectiveness -= 3f;
              gameState.RadicalsPower += 2f;
              break;
            }
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number2 == 0 && (DoctrineUtils.IsPlannedEconomy(gameState) || DoctrineUtils.IsTransisitionalEconomy(gameState)))
        {
          gameState.CorruptionLevel += 2f;
          ++gameState.ForgeryLevel;
          --gameState.LightIndustryEffectiveness;
          gameState.HeavyIndustryEffectiveness -= 3f;
          gameState.SelfFulfillment -= 2f;
          break;
        }
        break;
    }
    if (DoctrineUtils.IsPlannedEconomy(gameState))
    {
      if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Central)
      {
        gameState.LightIndustryEffectiveness -= 2.5f;
        gameState.ForgeryLevel += 1.5f;
      }
      else
      {
        if (gameState.doctrines[DoctrineType.TradePolicy].branch != AbstractDoctrine.DoctrineBranchType.Bottom)
          return;
        gameState.ArmyIndustryEffectiveness -= 2.5f;
        gameState.HeavyIndustryEffectiveness -= 2.5f;
        gameState.LightIndustryEffectiveness -= 2.5f;
        gameState.ForgeryLevel += 1.5f;
      }
    }
    else if (DoctrineUtils.IsTransisitionalEconomy(gameState))
    {
      if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.TradePolicy].number > 0)
      {
        gameState.LightIndustryEffectiveness -= 2.5f;
        gameState.CompetitivenessLevel -= 1.5f;
        gameState.ServicesEffectiveness -= 2.5f;
        gameState.LuxuryGoodsLevel -= 1.5f;
      }
      else
      {
        if (gameState.doctrines[DoctrineType.TradePolicy].branch != AbstractDoctrine.DoctrineBranchType.Bottom)
          return;
        gameState.ArmyIndustryEffectiveness -= 1.5f;
        gameState.HeavyIndustryEffectiveness -= 1.5f;
        gameState.LightIndustryEffectiveness -= 1.5f;
        gameState.ForgeryLevel += 1.5f;
      }
    }
    else if (gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.doctrines[DoctrineType.TypeOfEconomy].number > 1)
    {
      if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Top)
      {
        if (gameState.doctrines[DoctrineType.TradePolicy].number == 1)
        {
          gameState.LightIndustryEffectiveness -= 1.5f;
          gameState.CompetitivenessLevel -= 3f;
          gameState.ServicesEffectiveness -= 1.5f;
          gameState.LuxuryGoodsLevel -= 1.5f;
        }
        else
        {
          if (gameState.doctrines[DoctrineType.TradePolicy].number != 2)
            return;
          gameState.ForgeryLevel += 1.5f;
          gameState.CompetitivenessLevel -= 3f;
          gameState.ServicesEffectiveness -= 3f;
          gameState.CorruptionLevel += 1.5f;
        }
      }
      else if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Central)
      {
        gameState.LightIndustryEffectiveness -= 1.5f;
        gameState.CompetitivenessLevel -= 3f;
        gameState.ServicesEffectiveness -= 1.5f;
        gameState.LuxuryGoodsLevel -= 1.5f;
      }
      else
      {
        if (gameState.doctrines[DoctrineType.TradePolicy].branch != AbstractDoctrine.DoctrineBranchType.Bottom)
          return;
        gameState.ForgeryLevel += 1.5f;
        gameState.CompetitivenessLevel -= 3f;
        gameState.ServicesEffectiveness -= 3f;
        gameState.CorruptionLevel += 1.5f;
      }
    }
    else
    {
      if (gameState.doctrines[DoctrineType.TradePolicy].branch != AbstractDoctrine.DoctrineBranchType.Top)
        return;
      if (gameState.doctrines[DoctrineType.TradePolicy].number == 0)
      {
        gameState.LightIndustryEffectiveness -= 0.5f;
        gameState.CompetitivenessLevel -= 1.5f;
        gameState.ServicesEffectiveness -= 0.5f;
        gameState.LuxuryGoodsLevel -= 0.5f;
      }
      else if (gameState.doctrines[DoctrineType.TradePolicy].number == 1)
      {
        gameState.LightIndustryEffectiveness -= 1.5f;
        gameState.CompetitivenessLevel -= 3f;
        gameState.ServicesEffectiveness -= 1.5f;
        gameState.LuxuryGoodsLevel -= 1.5f;
      }
      else
      {
        if (gameState.doctrines[DoctrineType.TradePolicy].number != 2)
          return;
        gameState.ForgeryLevel += 1.5f;
        gameState.CompetitivenessLevel -= 3f;
        gameState.ServicesEffectiveness -= 3f;
        gameState.CorruptionLevel += 1.5f;
      }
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
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top && newVariant.number > 0)
    {
      conditions.Add((gameState.acceptedDecisions.Contains(22), LanguageManager.inst["doctrines_window", "ogas"] ?? ""));
      conditions.Add(((gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopRight ? 0 : (gameState.doctrines[DoctrineType.TypeOfGovernment].number >= 0 ? 1 : 0)) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfGovernment, new DoctrineState[1]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.TopRight,
          number = 0
        }
      })));
    }
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top && newVariant.number == 0)
    {
      conditions.Add(((gameState.doctrines[DoctrineType.TradeUnions].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft ? 0 : (gameState.doctrines[DoctrineType.TradeUnions].number == 0 ? 1 : (gameState.doctrines[DoctrineType.TradeUnions].number == 2 ? 1 : 0))) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TradeUnions, new DoctrineState[2]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
          number = 0
        },
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
          number = 2
        }
      })));
      conditions.Add((gameState.doctrines[DoctrineType.ChambersOfParliament].branch != AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.ChambersOfParliament].branch != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.ChambersOfParliament, AbstractDoctrine.DoctrineBranchType.Central, 0, false, false)));
    }
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && newVariant.number > 1)
    {
      conditions.Add(((gameState.doctrines[DoctrineType.TradeUnions].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.TradeUnions].number != 1 ? (gameState.doctrines[DoctrineType.TradeUnions].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 0 : (gameState.doctrines[DoctrineType.TradeUnions].number == 2 ? 1 : 0)) : 1) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TradeUnions, new DoctrineState[2]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
          number = 1
        },
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
          number = 2
        }
      })));
      conditions.Add(((gameState.doctrines[DoctrineType.TradePolicy].branch != AbstractDoctrine.DoctrineBranchType.Top ? 0 : (gameState.doctrines[DoctrineType.TradePolicy].number == 0 ? 1 : 0)) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TradePolicy, new DoctrineState[1]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.Top,
          number = 0
        }
      })));
      conditions.Add(((gameState.doctrines[DoctrineType.PricingPolicy].branch != AbstractDoctrine.DoctrineBranchType.Bottom ? 0 : (gameState.doctrines[DoctrineType.PricingPolicy].number == 0 ? 1 : 0)) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.PricingPolicy, new DoctrineState[1]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.Bottom,
          number = 0
        }
      })));
    }
    if (DoctrineUtils.IsThisDoctrinePlannedEconomy(newVariant))
    {
      ModificatorState modificatorState;
      conditions.Add((!gameState.activeModificators.TryGetValue(53, out modificatorState) || modificatorState.level != 2, $"{LanguageManager.inst["notifications_names", "notification27"]}: {LanguageManager.inst["modif_desc", "modif53var2"]}"));
      conditions.Add((!gameState.activeModificators.TryGetValue(53, out ModificatorState _) || modificatorState.level != 7, $"{LanguageManager.inst["notifications_names", "notification27"]}: {LanguageManager.inst["modif_desc", "modif53var7"]}"));
    }
    else if (gameState.activeModificators.ContainsKey(96 /*0x60*/) && newVariant.branch != AbstractDoctrine.DoctrineBranchType.Top)
    {
      string str = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND).AddModifiesActiveCondition(gameState, 96 /*0x60*/, false).Finalize().Item2;
      conditions.Add((!gameState.acceptedDecisions.Contains(96 /*0x60*/), str));
    }
    EventCompletionState eventCompletionState;
    if (!DoctrineUtils.IsThisDoctrinePlannedEconomy(newVariant) && (!DoctrineUtils.IsThisDoctrineTransisitionalEconomy(newVariant) || newVariant.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && newVariant.number == 1) || gameState.eventsDone.TryGetValue(316, out eventCompletionState) && eventCompletionState.choice == 0)
      return;
    conditions.Add((gameState.countries[gameState.playerCountry].economyAlliance != 0, string.Format(LanguageManager.inst[nameof (conditions), "StateIsNoMilitaryAlliance"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.EU)) ?? ""));
  }
}

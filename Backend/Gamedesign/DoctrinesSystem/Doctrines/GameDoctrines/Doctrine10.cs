using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.TradeUnions)]
public class Doctrine10 : AbstractDoctrine
{
  private Dictionary<DoctrineState, List<DoctrineState>> incidentList = new Dictionary<DoctrineState, List<DoctrineState>>()
  {
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomRight, 1)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      68
    },
    [AbstractDoctrine.DoctrineBranchType.BottomLeft] = new int[3]
    {
      69,
      70,
      71
    },
    [AbstractDoctrine.DoctrineBranchType.BottomRight] = new int[3]
    {
      72,
      73,
      74
    }
  };

  protected override Dictionary<DoctrineState, List<DoctrineState>> IncidentList
  {
    get => this.incidentList;
  }

  public override Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> Variants => this.variants;

  public override string GetDescription(GameState gameState, DoctrineState variant)
  {
    float ipi = StatisticUtils.GetIPI(gameState);
    int num = this.Variants[variant.branch][variant.number];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          textFormatter.AddOrderLevel(2f).AddLiberalizationLevel(-2f).AddRadicalsPower(-2f).AddFreedomLevel(-1f).AddSelfFulfillment(-4f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            textFormatter.AddIncomeSource(gameState, -5f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, -5f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, -5f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, -5f, true, IncomeSource.Agriculture).AddIncomeSource(gameState, -5f, true, IncomeSource.Services).AddOrderLevel(1f).AddCorruptionLevel(-1f).AddLiberalizationLevel(1f);
            break;
          case 1:
            textFormatter.AddIncomeSource(gameState, -10f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, -10f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, -10f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, -10f, true, IncomeSource.Agriculture).AddIncomeSource(gameState, -10f, true, IncomeSource.Services).AddEcology(1f).AddEducationAccess(2f).AddHealthCareAccess(2f).AddSelfFulfillment(2f).AddFreedomLevel(2f).AddForgeryLevel(-1f).AddCorruptionLevel(-2f).AddLiberalizationLevel(2f).AddRadicalsPower(2f);
            break;
          case 2:
            textFormatter.AddIncomeSource(gameState, -15f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, -15f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, -15f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, -15f, true, IncomeSource.Agriculture).AddIncomeSource(gameState, -15f, true, IncomeSource.Services).AddIncomeSource(gameState, -ipi).AddSelfFulfillment(ipi / 2f).AddEducationAccess(ipi / 2f).AddHealthCareAccess(ipi / 2f).AddEcology(ipi / 2f).AddFreedomLevel(ipi / 2f).AddForgeryLevel(-2f).AddCorruptionLevel(-3f).AddLiberalizationLevel(ipi / 2f).AddRadicalsPower(ipi / 2f).AddArmyIndustryEffectiveness((float) (-(double) ipi / 2.0)).AddHeavyIndustryEffectiveness((float) (-(double) ipi / 2.0)).AddPoliticalPower(-50f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            textFormatter.AddIncomeSource(gameState, 25f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, 8f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, 8f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, 8f, true, IncomeSource.Agriculture).AddIncomeSource(gameState, 8f, true, IncomeSource.Services).AddIncomeSource(gameState, ipi).AddOrderLevel(2f).AddArmyIndustryEffectiveness(ipi / 3f).AddHeavyIndustryEffectiveness(ipi / 3f).AddLiberalizationLevel(-2f).AddRadicalsPower(3f).AddForgeryLevel(2f).AddHealthCareAccess(-5f).AddEducationAccess(-1f).AddFreedomLevel((float) -((double) ipi * 2.0)).AddSelfFulfillment(-5f);
            break;
          case 1:
            textFormatter.AddActiveEvent("events55Title").AddSelfFulfillment(ipi / 4f).AddEducationAccess(ipi / 4f).AddHealthCareAccess(ipi / 4f).AddFreedomLevel(ipi / 4f).AddPoliticalPower(25f).AddLiberalizationLevel((float) -((double) ipi / 2.0)).AddForgeryLevel(2f).AddEcology((float) -((double) ipi / 2.0));
            break;
          case 2:
            textFormatter.AddIncomeSource(gameState, 25f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, 25f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, 25f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, 25f, true, IncomeSource.Agriculture).AddIncomeSource(gameState, 25f, true, IncomeSource.Services).AddOrderLevel(4f).AddLiberalizationLevel(-4f).AddCorruptionLevel(5f).AddRadicalsPower(5f).AddHealthCareAccess(-6f).AddEducationAccess(-2f).AddSelfFulfillment(-8f).AddArmyIndustryEffectiveness(ipi / 3f).AddHeavyIndustryEffectiveness(ipi / 3f).AddFreedomLevel((float) (-(double) ipi * 3.0));
            break;
        }
        break;
    }
    return $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num}"]}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter.NewFinalizeInColor()}";
  }

  public override void ChangeVariant(
    GameState gameState,
    DoctrineState newVariant,
    bool prolongedTransition)
  {
    base.ChangeVariant(gameState, newVariant, prolongedTransition);
    if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.BottomRight || newVariant.number != 1)
      return;
    EventManager.inst.ProccessEventImmediately(gameState, 55, true);
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
    float ipi = StatisticUtils.GetIPI(gameState);
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.TradeUnions].branch;
    int number = gameState.doctrines[DoctrineType.TradeUnions].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 0.95f;
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.95f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.95f;
            incomeByIncomeSources[IncomeSource.Agriculture] *= 0.95f;
            incomeByIncomeSources[IncomeSource.Services] *= 0.95f;
            return;
          case 1:
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 0.9f;
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.9f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.9f;
            incomeByIncomeSources[IncomeSource.Agriculture] *= 0.9f;
            incomeByIncomeSources[IncomeSource.Services] *= 0.9f;
            return;
          case 2:
            incomeByIncomeSources[IncomeSource.Base] -= ipi;
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 0.85f;
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.85f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.85f;
            incomeByIncomeSources[IncomeSource.Agriculture] *= 0.85f;
            incomeByIncomeSources[IncomeSource.Services] *= 0.85f;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        if (number != 0)
        {
          if (number != 2)
            break;
          incomeByIncomeSources[IncomeSource.LightIndustry] *= 1.25f;
          incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 1.25f;
          incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 1.25f;
          incomeByIncomeSources[IncomeSource.Agriculture] *= 1.25f;
          incomeByIncomeSources[IncomeSource.Services] *= 1.25f;
          break;
        }
        incomeByIncomeSources[IncomeSource.Base] += ipi;
        incomeByIncomeSources[IncomeSource.LightIndustry] *= 1.08f;
        incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 1.08f;
        incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 1.08f;
        incomeByIncomeSources[IncomeSource.Agriculture] *= 1.08f;
        incomeByIncomeSources[IncomeSource.Services] *= 1.08f;
        break;
    }
  }

  public override void DoInfluence(GameState gameState)
  {
    float ipi = StatisticUtils.GetIPI(gameState);
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.TradeUnions].branch;
    int number = gameState.doctrines[DoctrineType.TradeUnions].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        gameState.SelfFulfillment -= 4f;
        gameState.LiberalizationLevel -= 2f;
        gameState.OrderLevel += 2f;
        --gameState.FreedomLevel;
        gameState.RadicalsPower -= 2f;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
            ++gameState.LiberalizationLevel;
            ++gameState.OrderLevel;
            --gameState.CorruptionLevel;
            return;
          case 1:
            gameState.SelfFulfillment += 2f;
            gameState.LiberalizationLevel += 2f;
            gameState.RadicalsPower += 2f;
            gameState.EducationAccess += 2f;
            gameState.HealthCareAccess += 2f;
            ++gameState.Ecology;
            gameState.CorruptionLevel -= 2f;
            --gameState.ForgeryLevel;
            gameState.FreedomLevel += 2f;
            return;
          case 2:
            gameState.SelfFulfillment += ipi / 2f;
            gameState.LiberalizationLevel += ipi / 2f;
            gameState.RadicalsPower += ipi / 2f;
            gameState.EducationAccess += ipi / 2f;
            gameState.HealthCareAccess += ipi / 2f;
            gameState.Ecology += ipi / 2f;
            gameState.CorruptionLevel -= 3f;
            gameState.ForgeryLevel -= 2f;
            gameState.FreedomLevel += ipi / 2f;
            gameState.PoliticalPower -= 50f;
            gameState.ArmyIndustryEffectiveness -= ipi / 2f;
            gameState.HeavyIndustryEffectiveness -= ipi / 2f;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        switch (number)
        {
          case 0:
            gameState.SelfFulfillment -= 5f;
            gameState.HealthCareAccess -= 5f;
            --gameState.EducationAccess;
            gameState.LiberalizationLevel -= 2f;
            gameState.OrderLevel += 2f;
            gameState.RadicalsPower += 2f;
            gameState.FreedomLevel -= ipi * 2f;
            gameState.ForgeryLevel += 2f;
            gameState.ArmyIndustryEffectiveness += ipi / 3f;
            gameState.HeavyIndustryEffectiveness += ipi / 3f;
            return;
          case 1:
            gameState.SelfFulfillment += ipi / 4f;
            gameState.LiberalizationLevel -= ipi / 2f;
            gameState.EducationAccess += ipi / 4f;
            gameState.HealthCareAccess += ipi / 4f;
            gameState.Ecology -= ipi / 2f;
            gameState.ForgeryLevel += 2f;
            gameState.FreedomLevel += ipi / 4f;
            gameState.PoliticalPower += 25f;
            return;
          case 2:
            gameState.SelfFulfillment -= 8f;
            gameState.HealthCareAccess -= 6f;
            gameState.EducationAccess -= 2f;
            gameState.LiberalizationLevel -= 4f;
            gameState.OrderLevel += 4f;
            gameState.RadicalsPower += 5f;
            gameState.FreedomLevel -= ipi * 3f;
            gameState.CorruptionLevel += 5f;
            gameState.ArmyIndustryEffectiveness += ipi / 3f;
            gameState.HeavyIndustryEffectiveness += ipi / 3f;
            return;
          default:
            return;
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
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Central)
      conditions.Add(((gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && (gameState.doctrines[DoctrineType.TypeOfEconomy].number >= 2 || gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft) ? 0 : (gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 1 : (gameState.doctrines[DoctrineType.TypeOfEconomy].number < 1 ? 1 : 0))) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfEconomy, new DoctrineState[5]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.Top,
          number = 1
        },
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.Top,
          number = 0
        },
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
          number = 2
        },
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
          number = 1
        },
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
          number = 2
        }
      })));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft)
    {
      if (newVariant.number == 0)
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.TypeOfEconomy].number < 2 && gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft ? (gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 1 : (gameState.doctrines[DoctrineType.TypeOfEconomy].number < 1 ? 1 : 0)) : 0) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfEconomy, new DoctrineState[3]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
            number = 2
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
            number = 1
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
            number = 2
          }
        })));
      else if (newVariant.number == 1)
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.TopRight ? 0 : (gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.Bottom ? 1 : (gameState.doctrines[DoctrineType.TypeOfEconomy].number == 1 ? 1 : 0))) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfEconomy, new DoctrineState[5]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopLeft
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopRight
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Central
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Bottom,
            number = 0
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Bottom,
            number = 2
          }
        })));
      else
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.TopRight || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.TypeOfEconomy].number != 1 || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.TypeOfEconomy].number >= 2 ? 0 : (gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 1 : (gameState.doctrines[DoctrineType.TypeOfEconomy].number < 2 ? 1 : 0))) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfEconomy, new DoctrineState[5]
        {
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
            branch = AbstractDoctrine.DoctrineBranchType.Bottom,
            number = 1
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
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
      if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.BottomRight)
        return;
      if (newVariant.number == 0)
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.TypeOfEconomy].number > 0 || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.TypeOfEconomy].number > 0 ? 1 : (gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 0 : (gameState.doctrines[DoctrineType.TypeOfEconomy].number > 0 ? 1 : 0))) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfEconomy, new DoctrineState[6]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
            number = 1
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
            number = 2
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Bottom,
            number = 1
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Bottom,
            number = 2
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
            number = 1
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
            number = 2
          }
        })));
      else if (newVariant.number == 1)
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.TypeOfEconomy].number >= 1 || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.doctrines[DoctrineType.TypeOfEconomy].number >= 2 ? 0 : (gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.TopRight ? 1 : 0)) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.TypeOfEconomy, new DoctrineState[3]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Top,
            number = 1
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
            number = 2
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopRight,
            number = 0
          }
        })));
      else
        conditions.Add(((gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.TypeOfEconomy].number > 0 || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.TypeOfEconomy].number > 1 ? 1 : (gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 0 : (gameState.doctrines[DoctrineType.TypeOfEconomy].number > 1 ? 1 : 0))) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfEconomy, new DoctrineState[4]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Bottom,
            number = 1
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Bottom,
            number = 2
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomLeft,
            number = 2
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
            number = 2
          }
        })));
    }
  }
}

using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.PricingPolicy)]
public class Doctrine8 : AbstractDoctrine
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
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[3]
    {
      60,
      59,
      58
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      61
    },
    [AbstractDoctrine.DoctrineBranchType.Bottom] = new int[1]
    {
      62
    }
  };

  protected override Dictionary<DoctrineState, List<DoctrineState>> IncidentList
  {
    get => this.incidentList;
  }

  public override Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> Variants => this.variants;

  public override string GetDescription(GameState gameState, DoctrineState variant)
  {
    int num1 = this.Variants[variant.branch][variant.number];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    float ipi = StatisticUtils.GetIPI(gameState);
    int num2 = 0;
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          textFormatter.AddIncomeSource(gameState, ipi);
          textFormatter.AddIntelligentsiaLoyalty(1f);
          textFormatter.AddLuxuryGoodsLevel(1f);
          textFormatter.AddRadicalsPower(1f);
          textFormatter.AddSelfFulfillment((float) -(11.0 - (double) ipi));
          num2 = -3;
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            textFormatter.AddIncomeSource(gameState, 25f, true, IncomeSource.LightIndustry);
            textFormatter.AddIncomeSource(gameState, 25f, true, IncomeSource.Services);
            textFormatter.AddIntelligentsiaLoyalty(1f);
            textFormatter.AddLuxuryGoodsLevel(1f);
            textFormatter.AddSelfFulfillment(-1f);
            textFormatter.AddEmploymentLevel(-1f);
            num2 = 0;
            break;
          case 1:
            textFormatter.AddIncomeSource(gameState, (float) (-(double) ipi / 3.0));
            textFormatter.AddFirstNeedsGoods(3f);
            textFormatter.AddSelfFulfillment(1f);
            textFormatter.AddSubjectRels(gameState, gameState.playerCountry, 1f, change_name: true);
            textFormatter.AddRadicalsPower(1f);
            textFormatter.AddLuxuryGoodsLevel(-2f);
            textFormatter.AddIntelligentsiaLoyalty(-1f);
            num2 = 3;
            break;
          case 2:
            textFormatter.AddIncomeSource(gameState, -10f, true, IncomeSource.LightIndustry);
            textFormatter.AddIncomeSource(gameState, -10f, true, IncomeSource.Services);
            textFormatter.AddIncomeSource(gameState, (float) (-(double) ipi / 3.0));
            textFormatter.AddPoliticalPower(15f);
            textFormatter.AddCompetitivenessLevel(1f);
            textFormatter.AddArmyLoyalty(3f);
            textFormatter.AddSelfFulfillment(3f);
            textFormatter.AddSubjectRels(gameState, gameState.playerCountry, 2f, change_name: true);
            textFormatter.AddLiberalizationLevel(-3f);
            textFormatter.AddRadicalsPower(-3f);
            textFormatter.AddFreedomLevel(1f);
            textFormatter.AddServicesEffectiveness(-2f);
            textFormatter.AddFirstNeedsGoods((float) (-(11.0 - (double) ipi) / 2.0));
            textFormatter.AddLuxuryGoodsLevel((float) (-(11.0 - (double) ipi) * 2.0));
            num2 = 6;
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number == 0)
        {
          textFormatter.AddIncomeSource(gameState, ipi * 2f);
          textFormatter.AddLuxuryGoodsLevel(2f);
          textFormatter.AddCompetitivenessLevel(1f);
          textFormatter.AddRadicalsPower(1f);
          textFormatter.AddSelfFulfillment((float) (-(11.0 - (double) ipi) * 2.0));
          textFormatter.AddHealthCareAccess((float) (-(11.0 - (double) ipi) * 2.0));
          textFormatter.AddEducationAccess((float) (-(11.0 - (double) ipi) * 2.0));
          num2 = -5;
          break;
        }
        break;
    }
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifDoctrineInfl"] + ":", "blue", align: true);
    textFormatter.AddText($"— «{LanguageManager.inst["modif_names", "modif16"]}»: {num2:+0.##;-0.##}", num2 < 0 ? "#006400" : "#FF0000");
    return $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num1}"]}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter.NewFinalizeInColor()}";
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
    float ipi = StatisticUtils.GetIPI(gameState);
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.PricingPolicy].branch;
    int number = gameState.doctrines[DoctrineType.PricingPolicy].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        incomeByIncomeSources[IncomeSource.Base] += ipi;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            incomeByIncomeSources[IncomeSource.Agriculture] *= 1.25f;
            incomeByIncomeSources[IncomeSource.Services] *= 1.25f;
            return;
          case 1:
            incomeByIncomeSources[IncomeSource.Base] -= ipi / 3f;
            return;
          case 2:
            incomeByIncomeSources[IncomeSource.Base] -= ipi / 3f;
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 0.9f;
            incomeByIncomeSources[IncomeSource.Services] *= 0.9f;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number != 0)
          break;
        incomeByIncomeSources[IncomeSource.Base] += ipi * 2f;
        break;
    }
  }

  public override void DoInfluence(GameState gameState)
  {
    float ipi = StatisticUtils.GetIPI(gameState);
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.PricingPolicy].branch;
    int number = gameState.doctrines[DoctrineType.PricingPolicy].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        ++gameState.IntelligentsiaLoyalty;
        gameState.SelfFulfillment -= 11f - ipi;
        ++gameState.LuxuryGoodsLevel;
        ++gameState.RadicalsPower;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            ++gameState.IntelligentsiaLoyalty;
            --gameState.SelfFulfillment;
            --gameState.EmploymentLevel;
            ++gameState.LuxuryGoodsLevel;
            return;
          case 1:
            gameState.LuxuryGoodsLevel -= 2f;
            --gameState.IntelligentsiaLoyalty;
            gameState.FirstNeedsGoods += 3f;
            ++gameState.RadicalsPower;
            ++gameState.SelfFulfillment;
            using (List<Countries>.Enumerator enumerator = republicsOfPlayerKeys.GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                Countries current = enumerator.Current;
                ++gameState.countries[current].RelationshipWithPlayer;
              }
              return;
            }
          case 2:
            gameState.ArmyLoyalty += 3f;
            gameState.PoliticalPower += 15f;
            gameState.SelfFulfillment += 3f;
            gameState.FirstNeedsGoods -= (float) ((11.0 - (double) ipi) / 2.0);
            gameState.LuxuryGoodsLevel -= (float) ((11.0 - (double) ipi) * 2.0);
            gameState.RadicalsPower -= 3f;
            gameState.ServicesEffectiveness -= 2f;
            gameState.LiberalizationLevel -= 3f;
            ++gameState.FreedomLevel;
            ++gameState.CompetitivenessLevel;
            using (List<Countries>.Enumerator enumerator = republicsOfPlayerKeys.GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                Countries current = enumerator.Current;
                gameState.countries[current].RelationshipWithPlayer += 2f;
              }
              return;
            }
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number != 0)
          break;
        gameState.SelfFulfillment -= (float) ((11.0 - (double) ipi) * 2.0);
        gameState.HealthCareAccess -= (float) ((11.0 - (double) ipi) * 2.0);
        gameState.EducationAccess -= (float) ((11.0 - (double) ipi) * 2.0);
        gameState.LuxuryGoodsLevel += 2f;
        ++gameState.RadicalsPower;
        ++gameState.CompetitivenessLevel;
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
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top && newVariant.number == 2)
      conditions.Add((DoctrineUtils.IsPlannedEconomy(gameState), LanguageManager.inst["doctrines_window", "type_economy_required"]));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top && newVariant.number == 1)
      conditions.Add((gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.TopRight || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.Central, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.Bottom, 0, true)));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top && newVariant.number == 0)
      conditions.Add(((gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.TypeOfEconomy].number < 2 || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.TypeOfEconomy].number < 2 ? 1 : (gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 0 : (gameState.doctrines[DoctrineType.TypeOfEconomy].number == 0 ? 1 : 0))) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfEconomy, new DoctrineState[5]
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
          number = 0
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
        }
      })));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Central)
      conditions.Add(((gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.TypeOfEconomy].number < 2 || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.Bottom ? 1 : (gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 0 : (gameState.doctrines[DoctrineType.TypeOfEconomy].number < 2 ? 1 : 0))) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfEconomy, new DoctrineState[7]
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
          number = 0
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
          number = 0
        },
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.BottomRight,
          number = 1
        }
      })));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      conditions.Add(((gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.TypeOfEconomy].number > 0 || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.TypeOfEconomy].number == 2 ? 1 : (gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 0 : (gameState.doctrines[DoctrineType.TypeOfEconomy].number > 0 ? 1 : 0))) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfEconomy, new DoctrineState[5]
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
    EventCompletionState eventCompletionState;
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.EU && (!gameState.eventsDone.TryGetValue(316, out eventCompletionState) || eventCompletionState.choice != 0))
    {
      conditions.Add((gameState.countries[gameState.playerCountry].economyAlliance != 0, string.Format(LanguageManager.inst[nameof (conditions), "StateIsNoMilitaryAlliance"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.EU)) ?? ""));
    }
    else
    {
      if (!gameState.activeModificators.ContainsKey(96 /*0x60*/))
        return;
      string str = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND).AddModifiesActiveCondition(gameState, 96 /*0x60*/, false).Finalize().Item2;
      conditions.Add((!gameState.acceptedDecisions.Contains(96 /*0x60*/), str));
    }
  }
}

using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.LabourFreedoms)]
public class Doctrine7 : AbstractDoctrine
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
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[3]
    {
      53,
      52,
      51
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      54
    },
    [AbstractDoctrine.DoctrineBranchType.Bottom] = new int[3]
    {
      55,
      56,
      57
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
          textFormatter.AddIncomeSource(gameState, 10f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, 10f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, 10f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, 10f, true, IncomeSource.Agriculture).AddIncomeSource(gameState, 10f, true, IncomeSource.Services).AddEmploymentLevel(-1f).AddOrderLevel(-1f).AddAmericanPopularHappiness(gameState, 0.5f).AddIntelligentsiaLoyalty(-1f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            num2 = 3;
            textFormatter.AddIncomeSource(gameState, (float) -((11.0 - (double) ipi) / 3.0)).AddSelfFulfillment(1f).AddHealthCare(1f).AddEducation(1f).AddFreedomLevel(1f).AddIntelligentsiaLoyalty(1f).AddServicesEffectiveness(1f).AddEmploymentLevel(2f).AddRadicalsPower(-1f).AddOrderLevel(-1f).AddLightIndustryEffectiveness(-1f).AddHeavyIndustryEffectiveness(-1f);
            break;
          case 1:
            num2 = 6;
            textFormatter.AddIncomeSource(gameState, (float) -((11.0 - (double) ipi) / 2.0)).AddIncomeSource(gameState, -10f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, -10f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, -10f, true, IncomeSource.Agriculture).AddAmericanPopularHappiness(gameState, -0.5f).AddEducation(1f).AddHealthCare(2f).AddFreedomLevel(2f).AddEmploymentLevel(2f).AddIntelligentsiaLoyalty(2f).AddSelfFulfillment(3f).AddServicesEffectiveness(3f).AddRadicalsPower(-2f).AddOrderLevel(-1f).AddHeavyIndustryEffectiveness(-1f).AddLightIndustryEffectiveness(-2f);
            break;
          case 2:
            num2 = 9;
            textFormatter.AddIncomeSource(gameState, (float) -(11.0 - (double) ipi)).AddIncomeSource(gameState, -20f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, -20f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, -20f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, -20f, true, IncomeSource.Agriculture).AddIncomeSource(gameState, -20f, true, IncomeSource.Services).AddSubjectRels(gameState, gameState.playerCountry, 1f, change_name: true).AddAmericanPopularHappiness(gameState, -1f).AddFreedomLevel(3f).AddSelfFulfillment(4f).AddEmploymentLevel(4f).AddHealthCare(4f).AddEducation(4f).AddServicesEffectiveness(4f).AddIntelligentsiaLoyalty(4f).AddRadicalsPower(-4f).AddOrderLevel(-2f).AddEducationAccess(-2f).AddEducationAccess(-2f).AddLightIndustryEffectiveness(-2f).AddHeavyIndustryEffectiveness(-2f).AddArmyIndustryEffectiveness(-2f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            num2 = -3;
            textFormatter.AddIncomeSource(gameState, 25f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, 25f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, 25f, true, IncomeSource.Agriculture).AddIncomeSource(gameState, 25f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, 25f, true, IncomeSource.Services).AddIncomeSource(gameState, ipi / 3f).AddOrderLevel(1f).AddHeavyIndustryEffectiveness(1f).AddArmyIndustryEffectiveness(2f).AddEmploymentLevel(2f).AddRadicalsPower(1f).AddIntelligentsiaLoyalty(-1f).AddSelfFulfillment(-1f).AddEducation(-1f).AddUnityLevel(-1f).AddAmericanPopularHappiness(gameState, 1f).AddFreedomLevel(-1f);
            break;
          case 1:
            num2 = -6;
            textFormatter.AddIncomeSource(gameState, 30f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, 30f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, 30f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, 30f, true, IncomeSource.Agriculture).AddIncomeSource(gameState, 30f, true, IncomeSource.Services).AddIncomeSource(gameState, ipi / 2f).AddOrderLevel(1f).AddLightIndustryEffectiveness(1f).AddHeavyIndustryEffectiveness(1f).AddArmyIndustryEffectiveness(1f).AddAgroEffectiveness(1f).AddRadicalsPower(2f).AddSubjectRels(gameState, gameState.playerCountry, -2f, change_name: true).AddUnityLevel(-2f).AddIntelligentsiaLoyalty(-1f).AddSelfFulfillment(-1f).AddEducation(-1f).AddHealthCare(-1f).AddHealthCareAccess(-1f).AddEmploymentLevel(-1f).AddAmericanPopularHappiness(gameState, 2f).AddFreedomLevel(-2f);
            break;
          case 2:
            num2 = -9;
            textFormatter.AddIncomeSource(gameState, 60f, true, IncomeSource.LightIndustry).AddIncomeSource(gameState, 60f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, 60f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, 60f, true, IncomeSource.Agriculture).AddIncomeSource(gameState, 60f, true, IncomeSource.Services).AddIncomeSource(gameState, ipi).AddOrderLevel(2f).AddLightIndustryEffectiveness(2f).AddHeavyIndustryEffectiveness(2f).AddArmyIndustryEffectiveness(2f).AddAgroEffectiveness(2f).AddRadicalsPower(4f).AddSubjectRels(gameState, gameState.playerCountry, -2f, change_name: true).AddUnityLevel(-2f).AddIntelligentsiaLoyalty(-4f).AddSelfFulfillment(-4f).AddEducation(-4f).AddHealthCare(-4f).AddHealthCareAccess(-4f).AddEmploymentLevel(-4f).AddAmericanPopularHappiness(gameState, 3f).AddFreedomLevel(-6f);
            break;
        }
        break;
    }
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifDoctrineInfl"] + ":", "blue", align: true);
    textFormatter.AddText($"— «{LanguageManager.inst["modif_names", "modif88"]}»: {num2:+0.##;-0.##}", num2 < 0 ? "#006400" : "#FF0000");
    return $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num1}"]}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter.NewFinalizeInColor()}";
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
    float ipi = StatisticUtils.GetIPI(gameState);
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.LabourFreedoms].branch;
    int number = gameState.doctrines[DoctrineType.LabourFreedoms].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        incomeByIncomeSources[IncomeSource.LightIndustry] *= 1.1f;
        incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 1.1f;
        incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 1.1f;
        incomeByIncomeSources[IncomeSource.Agriculture] *= 1.1f;
        incomeByIncomeSources[IncomeSource.Services] *= 1.1f;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            incomeByIncomeSources[IncomeSource.Base] -= (float) ((11.0 - (double) ipi) / 3.0);
            return;
          case 1:
            incomeByIncomeSources[IncomeSource.Base] -= (float) ((11.0 - (double) ipi) / 2.0);
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 0.9f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.9f;
            incomeByIncomeSources[IncomeSource.Agriculture] *= 0.9f;
            return;
          case 2:
            incomeByIncomeSources[IncomeSource.Base] -= 11f - ipi;
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 0.8f;
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.8f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.8f;
            incomeByIncomeSources[IncomeSource.Agriculture] *= 0.8f;
            incomeByIncomeSources[IncomeSource.Services] *= 0.8f;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            incomeByIncomeSources[IncomeSource.Base] += ipi / 3f;
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 1.25f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 1.25f;
            incomeByIncomeSources[IncomeSource.Agriculture] *= 1.25f;
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 1.25f;
            incomeByIncomeSources[IncomeSource.Services] *= 1.25f;
            return;
          case 1:
            incomeByIncomeSources[IncomeSource.Base] += ipi / 2f;
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 1.3f;
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 1.3f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 1.3f;
            incomeByIncomeSources[IncomeSource.Agriculture] *= 1.3f;
            incomeByIncomeSources[IncomeSource.Services] *= 1.3f;
            return;
          case 2:
            incomeByIncomeSources[IncomeSource.Base] += ipi;
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 1.6f;
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 1.6f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 1.6f;
            incomeByIncomeSources[IncomeSource.Agriculture] *= 1.6f;
            incomeByIncomeSources[IncomeSource.Services] *= 1.6f;
            return;
          default:
            return;
        }
    }
  }

  public override void DoInfluence(GameState gameState)
  {
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.LabourFreedoms].branch;
    int number = gameState.doctrines[DoctrineType.LabourFreedoms].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        --gameState.OrderLevel;
        --gameState.IntelligentsiaLoyalty;
        ++gameState.EmploymentLevel;
        gameState.AmericanPopularHappiness += 0.5f;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            --gameState.LightIndustryEffectiveness;
            --gameState.HeavyIndustryEffectiveness;
            ++gameState.SelfFulfillment;
            ++gameState.IntelligentsiaLoyalty;
            ++gameState.ServicesEffectiveness;
            gameState.EmploymentLevel += 2f;
            --gameState.RadicalsPower;
            ++gameState.HealthCare;
            --gameState.OrderLevel;
            ++gameState.Education;
            ++gameState.FreedomLevel;
            return;
          case 1:
            gameState.LightIndustryEffectiveness -= 2f;
            --gameState.HeavyIndustryEffectiveness;
            gameState.SelfFulfillment += 3f;
            gameState.IntelligentsiaLoyalty += 2f;
            gameState.ServicesEffectiveness += 3f;
            gameState.EmploymentLevel += 2f;
            gameState.RadicalsPower -= 2f;
            gameState.HealthCare += 2f;
            --gameState.OrderLevel;
            ++gameState.Education;
            gameState.AmericanPopularHappiness -= 0.5f;
            gameState.FreedomLevel += 2f;
            return;
          case 2:
            gameState.SelfFulfillment += 4f;
            gameState.ServicesEffectiveness += 4f;
            gameState.EmploymentLevel += 4f;
            gameState.IntelligentsiaLoyalty += 4f;
            gameState.RadicalsPower -= 4f;
            gameState.OrderLevel -= 2f;
            gameState.HealthCare += 4f;
            gameState.HealthCareAccess -= 2f;
            gameState.EducationAccess -= 2f;
            gameState.Education += 4f;
            gameState.LightIndustryEffectiveness -= 2f;
            gameState.HeavyIndustryEffectiveness -= 2f;
            gameState.ArmyIndustryEffectiveness -= 2f;
            gameState.FreedomLevel += 3f;
            --gameState.AmericanPopularHappiness;
            using (List<Countries>.Enumerator enumerator = republicsOfPlayerKeys.GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                Countries current = enumerator.Current;
                ++gameState.countries[current].RelationshipWithPlayer;
              }
              return;
            }
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            ++gameState.RadicalsPower;
            --gameState.IntelligentsiaLoyalty;
            --gameState.SelfFulfillment;
            --gameState.Education;
            gameState.EmploymentLevel += 2f;
            ++gameState.OrderLevel;
            gameState.ArmyIndustryEffectiveness += 2f;
            ++gameState.HeavyIndustryEffectiveness;
            --gameState.UnityLevel;
            ++gameState.AmericanPopularHappiness;
            --gameState.FreedomLevel;
            return;
          case 1:
            gameState.RadicalsPower += 2f;
            --gameState.IntelligentsiaLoyalty;
            --gameState.SelfFulfillment;
            --gameState.Education;
            --gameState.HealthCareAccess;
            --gameState.HealthCare;
            gameState.UnityLevel -= 2f;
            --gameState.EmploymentLevel;
            ++gameState.OrderLevel;
            ++gameState.ArmyIndustryEffectiveness;
            ++gameState.HeavyIndustryEffectiveness;
            ++gameState.AgroEffectiveness;
            ++gameState.LightIndustryEffectiveness;
            gameState.FreedomLevel -= 2f;
            gameState.AmericanPopularHappiness += 2f;
            using (List<Countries>.Enumerator enumerator = republicsOfPlayerKeys.GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                Countries current = enumerator.Current;
                gameState.countries[current].RelationshipWithPlayer -= 2f;
              }
              return;
            }
          case 2:
            gameState.RadicalsPower += 4f;
            gameState.IntelligentsiaLoyalty -= 4f;
            gameState.SelfFulfillment -= 4f;
            gameState.Education -= 4f;
            gameState.HealthCareAccess -= 4f;
            gameState.HealthCare -= 4f;
            gameState.UnityLevel -= 2f;
            gameState.EmploymentLevel -= 4f;
            gameState.OrderLevel += 2f;
            gameState.ArmyIndustryEffectiveness += 2f;
            gameState.HeavyIndustryEffectiveness += 2f;
            gameState.AgroEffectiveness += 2f;
            gameState.LightIndustryEffectiveness += 2f;
            gameState.FreedomLevel -= 6f;
            gameState.AmericanPopularHappiness += 3f;
            using (List<Countries>.Enumerator enumerator = republicsOfPlayerKeys.GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                Countries current = enumerator.Current;
                gameState.countries[current].RelationshipWithPlayer -= 2f;
              }
              return;
            }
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
  }
}

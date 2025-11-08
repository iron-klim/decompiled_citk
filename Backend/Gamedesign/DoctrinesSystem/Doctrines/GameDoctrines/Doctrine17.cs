using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.PolicyOfRecruitment)]
public class Doctrine17 : AbstractDoctrine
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
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 2)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 2),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 1)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 2)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 2)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopLeft, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.TopRight, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Central, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)
    },
    [new DoctrineState(AbstractDoctrine.DoctrineBranchType.BottomLeft, 0)] = new List<DoctrineState>()
    {
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0),
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 1)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.TopLeft] = new int[3]
    {
      118,
      117,
      116
    },
    [AbstractDoctrine.DoctrineBranchType.TopRight] = new int[3]
    {
      121,
      120,
      119
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      122
    },
    [AbstractDoctrine.DoctrineBranchType.Bottom] = new int[2]
    {
      123,
      124
    },
    [AbstractDoctrine.DoctrineBranchType.BottomLeft] = new int[1]
    {
      177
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
    float ipi = StatisticUtils.GetIPI(gameState);
    int num2 = 0;
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          textFormatter.AddIncomeSource(gameState, ipi).AddIntelligentsiaLoyalty(1f).AddRadicalsPower(-1f).AddLiberalizationLevel(1f).AddFreedomLevel(-2f).AddText($"{LanguageManager.inst["doctrines_window", "if"]} {LanguageManager.inst["statistic_values_names", "ArmyQuantityLevel"]} {LanguageManager.inst["text_formatting", "Less"]} 90: {((double) gameState.ArmyQuantityLevel < 90.0 ? "<sprite=0>" : "<sprite=1>")}", "blue").AddArmyQuantityLevel(1f).AddText($"{LanguageManager.inst["doctrines_window", "if"]} {LanguageManager.inst["statistic_values_names", "ArmyQuantityLevel"]} {LanguageManager.inst["text_formatting", "GreaterOE"]} 90: {((double) gameState.ArmyQuantityLevel >= 90.0 ? "<sprite=0>" : "<sprite=1>")}", "blue").AddArmyQuantityLevel(-2f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        switch (number)
        {
          case 0:
            num2 = 3;
            textFormatter.AddIncomeSource(gameState, -5f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, -5f, true, IncomeSource.HeavyIndustry).AddUnityLevel(1f).AddArmyQuantityLevel(2f).AddIntelligentsiaLoyalty(-1f).AddEnemiesRelations(gameState, -1f).AddFreedomLevel(-3f);
            break;
          case 1:
            num2 = 6;
            textFormatter.AddIncomeSource(gameState, -25f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, -25f, true, IncomeSource.HeavyIndustry).AddOrderLevel(1f).AddUnityLevel(2f).AddArmyQuantityLevel(4f).AddRadicalsPower(1f).AddIntelligentsiaLoyalty(-2f).AddEnemiesRelations(gameState, -2f).AddFreedomLevel(-5f);
            break;
          case 2:
            num2 = 9;
            textFormatter.AddIncomeSource(gameState, -50f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, -50f, true, IncomeSource.HeavyIndustry).AddIncomeSource(gameState, (float) -(10.0 - (double) ipi)).AddSpecialServices(1f).AddMilitaryStaffLoyalty(1f).AddSpiritualContentment(1f).AddArmyIndustryEffectiveness(1f).AddOrderLevel(2f).AddUnityLevel(3f).AddArmyQuantityLevel(6f).AddArmyLoyalty(-1f).AddLightIndustryEffectiveness(-1f).AddIntelligentsiaLoyalty(-3f).AddEnemiesRelations(gameState, -3f).AddFreedomLevel(-7f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        switch (number)
        {
          case 0:
            num2 = 2;
            textFormatter.AddIncomeSource(gameState, -5f, true, IncomeSource.MilitaryIndustrialComplex).AddArmyQuantityLevel(1f).AddLiberalizationLevel(1f);
            if (gameState.countries[Countries.USA].activeInGame)
              textFormatter.AddCountryRelations(gameState, -1f, Countries.USA, change_name: true);
            if (gameState.countries[Countries.France].activeInGame)
              textFormatter.AddCountryRelations(gameState, -1f, Countries.France);
            if (gameState.countries[Countries.Italy].activeInGame)
              textFormatter.AddCountryRelations(gameState, -1f, Countries.Italy);
            textFormatter.AddFreedomLevel(-4f);
            break;
          case 1:
            num2 = 4;
            textFormatter.AddIncomeSource(gameState, -15f, true, IncomeSource.MilitaryIndustrialComplex).AddOrderLevel(1f).AddArmyLoyalty(1f).AddArmyQuantityLevel(2f).AddRadicalsPower(-1f).AddEnemiesRelations(gameState, -1f).AddFreedomLevel(-7f);
            break;
          case 2:
            num2 = 6;
            textFormatter.AddIncomeSource(gameState, -25f, true, IncomeSource.MilitaryIndustrialComplex).AddIncomeSource(gameState, (float) -(10.0 - (double) ipi)).AddMilitaryStaffLoyalty(1f).AddSpecialServices(1f).AddOrderLevel(1f).AddArmyIndustryEffectiveness(1f).AddSpiritualContentment(1f).AddArmyLoyalty(2f).AddArmyQuantityLevel(3f).AddIntelligentsiaLoyalty(-1f).AddLightIndustryEffectiveness(-1f).AddEnemiesRelations(gameState, -2f).AddFreedomLevel(-10f);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        if (number == 0)
        {
          num2 = -1;
          textFormatter.AddIncomeSource(gameState, 5f, true, IncomeSource.MilitaryIndustrialComplex).AddMilitaryStaffLoyalty(1f).AddArmyLoyalty(1f).AddCorruptionLevel(1f).AddOrderLevel(-1f).AddCountryRelations(gameState, -1f, Countries.USA, change_name: true).AddText($"{LanguageManager.inst["doctrines_window", "if"]} {LanguageManager.inst["statistic_values_names", "ArmyQuantityLevel"]} {LanguageManager.inst["text_formatting", "Less"]} 90: {((double) gameState.ArmyQuantityLevel < 90.0 ? "<sprite=0>" : "<sprite=1>")}", "blue").AddArmyQuantityLevel(1f).AddText($"{LanguageManager.inst["doctrines_window", "if"]} {LanguageManager.inst["statistic_values_names", "ArmyQuantityLevel"]} {LanguageManager.inst["text_formatting", "GreaterOE"]} 90: {((double) gameState.ArmyQuantityLevel >= 90.0 ? "<sprite=0>" : "<sprite=1>")}", "blue").AddArmyQuantityLevel(-1f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            textFormatter.AddIncomeSource(gameState, -ipi).AddIntelligentsiaLoyalty(1f).AddCountryRelations(gameState, -1f, Countries.USA, change_name: true).AddText($"{LanguageManager.inst["doctrines_window", "if"]} {LanguageManager.inst["statistic_values_names", "ArmyQuantityLevel"]} {LanguageManager.inst["text_formatting", "Less"]} 90: {((double) gameState.ArmyQuantityLevel < 90.0 ? "<sprite=0>" : "<sprite=1>")}", "blue").AddArmyQuantityLevel(1f).AddText($"{LanguageManager.inst["doctrines_window", "if"]} {LanguageManager.inst["statistic_values_names", "ArmyQuantityLevel"]} {LanguageManager.inst["text_formatting", "GreaterOE"]} 90: {((double) gameState.ArmyQuantityLevel >= 90.0 ? "<sprite=0>" : "<sprite=1>")}", "blue").AddArmyQuantityLevel(-1f);
            break;
          case 1:
            num2 = -1;
            textFormatter.AddFreedomLevel(3f).AddIntelligentsiaLoyalty(1f).AddText($"{LanguageManager.inst["doctrines_window", "if"]} {LanguageManager.inst["statistic_values_names", "ArmyQuantityLevel"]} {LanguageManager.inst["text_formatting", "Less"]} 75: {((double) gameState.ArmyQuantityLevel < 75.0 ? "<sprite=0>" : "<sprite=1>")}", "blue").AddArmyQuantityLevel(2f).AddText($"{LanguageManager.inst["doctrines_window", "if"]} {LanguageManager.inst["statistic_values_names", "ArmyQuantityLevel"]} {LanguageManager.inst["text_formatting", "GreaterOE"]} 75: {((double) gameState.ArmyQuantityLevel >= 75.0 ? "<sprite=0>" : "<sprite=1>")}", "blue").AddArmyQuantityLevel(1f);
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
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.PolicyOfRecruitment].branch;
    int number = gameState.doctrines[DoctrineType.PolicyOfRecruitment].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        incomeByIncomeSources[IncomeSource.Base] += ipi;
        break;
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        switch (number)
        {
          case 0:
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.95f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.95f;
            return;
          case 1:
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.75f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.75f;
            return;
          case 2:
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.5f;
            incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.5f;
            incomeByIncomeSources[IncomeSource.Base] -= 10f - ipi;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        switch (number)
        {
          case 0:
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.95f;
            return;
          case 1:
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.85f;
            return;
          case 2:
            incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 0.75f;
            incomeByIncomeSources[IncomeSource.Base] -= 10f - ipi;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        if (number != 1)
          break;
        incomeByIncomeSources[IncomeSource.MilitaryIndustrialComplex] *= 1.05f;
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number != 0)
          break;
        incomeByIncomeSources[IncomeSource.Base] -= ipi;
        break;
    }
  }

  public override void DoInfluence(GameState gameState)
  {
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.PolicyOfRecruitment].branch;
    int number = gameState.doctrines[DoctrineType.PolicyOfRecruitment].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        gameState.FreedomLevel -= 2f;
        ++gameState.IntelligentsiaLoyalty;
        ++gameState.LiberalizationLevel;
        --gameState.RadicalsPower;
        if ((double) gameState.ArmyQuantityLevel < 90.0)
        {
          ++gameState.ArmyQuantityLevel;
          break;
        }
        gameState.ArmyQuantityLevel -= 2f;
        break;
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        switch (number)
        {
          case 0:
            gameState.FreedomLevel -= 3f;
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
                --country.Value.RelationshipWithPlayer;
            }
            --gameState.IntelligentsiaLoyalty;
            gameState.ArmyQuantityLevel += 2f;
            ++gameState.UnityLevel;
            return;
          case 1:
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
                country.Value.RelationshipWithPlayer -= 2f;
            }
            gameState.FreedomLevel -= 5f;
            gameState.ArmyQuantityLevel += 4f;
            gameState.IntelligentsiaLoyalty -= 2f;
            ++gameState.OrderLevel;
            ++gameState.RadicalsPower;
            gameState.UnityLevel += 2f;
            return;
          case 2:
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
                country.Value.RelationshipWithPlayer -= 3f;
            }
            gameState.FreedomLevel -= 7f;
            ++gameState.MilitaryStaffLoyalty;
            gameState.ArmyQuantityLevel += 6f;
            gameState.IntelligentsiaLoyalty -= 3f;
            --gameState.ArmyLoyalty;
            gameState.UnityLevel += 3f;
            ++gameState.SpiritualContentment;
            ++gameState.SpecialServices;
            gameState.OrderLevel += 2f;
            ++gameState.ArmyIndustryEffectiveness;
            --gameState.LightIndustryEffectiveness;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        switch (number)
        {
          case 0:
            gameState.FreedomLevel -= 4f;
            --gameState.countries[Countries.USA].RelationshipWithPlayer;
            --gameState.countries[Countries.France].RelationshipWithPlayer;
            --gameState.countries[Countries.Italy].RelationshipWithPlayer;
            ++gameState.LiberalizationLevel;
            ++gameState.ArmyQuantityLevel;
            return;
          case 1:
            gameState.FreedomLevel -= 7f;
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
                --country.Value.RelationshipWithPlayer;
            }
            gameState.ArmyQuantityLevel += 2f;
            ++gameState.OrderLevel;
            --gameState.RadicalsPower;
            ++gameState.ArmyLoyalty;
            return;
          case 2:
            gameState.FreedomLevel -= 10f;
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
                country.Value.RelationshipWithPlayer -= 2f;
            }
            ++gameState.MilitaryStaffLoyalty;
            gameState.ArmyQuantityLevel += 3f;
            --gameState.IntelligentsiaLoyalty;
            gameState.ArmyLoyalty += 2f;
            ++gameState.SpiritualContentment;
            ++gameState.SpecialServices;
            ++gameState.OrderLevel;
            ++gameState.ArmyIndustryEffectiveness;
            --gameState.LightIndustryEffectiveness;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        if (number != 0)
          break;
        --gameState.countries[Countries.USA].RelationshipWithPlayer;
        ++gameState.MilitaryStaffLoyalty;
        ++gameState.ArmyLoyalty;
        ++gameState.CorruptionLevel;
        --gameState.OrderLevel;
        if ((double) gameState.ArmyQuantityLevel < 90.0)
        {
          ++gameState.ArmyQuantityLevel;
          break;
        }
        --gameState.ArmyQuantityLevel;
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            --gameState.countries[Countries.USA].RelationshipWithPlayer;
            ++gameState.IntelligentsiaLoyalty;
            if ((double) gameState.ArmyQuantityLevel < 90.0)
            {
              ++gameState.ArmyQuantityLevel;
              return;
            }
            --gameState.ArmyQuantityLevel;
            return;
          case 1:
            gameState.FreedomLevel += 3f;
            ++gameState.IntelligentsiaLoyalty;
            if ((double) gameState.ArmyQuantityLevel < 75.0)
            {
              gameState.ArmyQuantityLevel += 2f;
              return;
            }
            ++gameState.ArmyQuantityLevel;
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
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.TopLeft || newVariant.branch == AbstractDoctrine.DoctrineBranchType.TopRight)
    {
      if (newVariant.number == 2)
        conditions.Add((gameState.doctrines[DoctrineType.ArmyDoctrine].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.ArmyDoctrine].number >= 2, DoctrineUtils.GetNeedDoctrineString(DoctrineType.ArmyDoctrine, AbstractDoctrine.DoctrineBranchType.Top, 2, true)));
      else if (newVariant.number == 1)
      {
        conditions.Add((gameState.doctrines[DoctrineType.ArmyDoctrine].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.ArmyDoctrine].number >= 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.ArmyDoctrine, AbstractDoctrine.DoctrineBranchType.Top, 0, true)));
      }
      else
      {
        if (newVariant.number != 0)
          return;
        conditions.Add(((gameState.doctrines[DoctrineType.ArmyDoctrine].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.ArmyDoctrine].number != 2 || gameState.doctrines[DoctrineType.ArmyDoctrine].branch == AbstractDoctrine.DoctrineBranchType.Central ? 1 : (gameState.doctrines[DoctrineType.ArmyDoctrine].branch == AbstractDoctrine.DoctrineBranchType.Bottom ? 1 : 0)) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.ArmyDoctrine, new DoctrineState[4]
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
            branch = AbstractDoctrine.DoctrineBranchType.Central,
            number = 0
          },
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.Bottom,
            number = 0
          }
        })));
      }
    }
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Central)
    {
      if (newVariant.number != 0)
        return;
      conditions.Add((gameState.doctrines[DoctrineType.ArmyDoctrine].branch != AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.ArmyDoctrine].number != 2, DoctrineUtils.GetNeedDoctrineString(DoctrineType.ArmyDoctrine, AbstractDoctrine.DoctrineBranchType.Top, 1, false)));
      conditions.Add(((gameState.doctrines[DoctrineType.ArmyDoctrine].branch != AbstractDoctrine.DoctrineBranchType.TopRight ? 1 : (gameState.doctrines[DoctrineType.ArmyDoctrine].number > 0 ? 1 : 0)) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.ArmyDoctrine, new DoctrineState[1]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.TopRight,
          number = 0
        }
      })));
    }
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Bottom)
    {
      conditions.Add((!gameState.activeModificators.ContainsKey(90) || gameState.acceptedDecisions.Contains(118), LanguageManager.inst["doctrines_window", "needNoStudRecr"]));
      if (newVariant.number == 0)
      {
        conditions.Add((gameState.doctrines[DoctrineType.ArmyDoctrine].branch != AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.ArmyDoctrine].number == 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.ArmyDoctrine, AbstractDoctrine.DoctrineBranchType.Top, 0, false)));
        conditions.Add(((gameState.doctrines[DoctrineType.ArmyDoctrine].branch != AbstractDoctrine.DoctrineBranchType.TopRight ? 1 : (gameState.doctrines[DoctrineType.ArmyDoctrine].number == 0 ? 1 : 0)) != 0, DoctrineUtils.GetNotNeededDoctrineString(DoctrineType.ArmyDoctrine, new DoctrineState[1]
        {
          new DoctrineState()
          {
            branch = AbstractDoctrine.DoctrineBranchType.TopRight,
            number = 1
          }
        })));
      }
      else
      {
        if (newVariant.number != 1)
          return;
        conditions.Add((gameState.doctrines[DoctrineType.ArmyDoctrine].branch != AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.ArmyDoctrine].number != 2, DoctrineUtils.GetNeedDoctrineString(DoctrineType.ArmyDoctrine, AbstractDoctrine.DoctrineBranchType.Top, 1, false)));
      }
    }
    else
    {
      if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.BottomLeft)
        return;
      conditions.Add((!DoctrineUtils.IsThisDoctrinePlannedEconomy(gameState.doctrines[DoctrineType.TypeOfEconomy]), LanguageManager.inst["doctrines_window", "need_market"] ?? ""));
    }
  }
}

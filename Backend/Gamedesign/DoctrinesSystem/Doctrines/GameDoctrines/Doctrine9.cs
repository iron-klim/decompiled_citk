using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.TradePolicy)]
public class Doctrine9 : AbstractDoctrine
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
      65,
      64 /*0x40*/,
      63 /*0x3F*/
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      66
    },
    [AbstractDoctrine.DoctrineBranchType.Bottom] = new int[1]
    {
      67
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
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    float ipi = StatisticUtils.GetIPI(gameState);
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          textFormatter1.AddIncomeSource(gameState, -5f, true, IncomeSource.LightIndustry);
          textFormatter1.AddIncomeSource(gameState, -5f, true, IncomeSource.Services);
          textFormatter1.AddLuxuryGoodsLevel(1f);
          textFormatter1.AddCountryZoneRelations(1f);
          textFormatter1.AddCountryRelations(gameState, 1f, Countries.USA);
          textFormatter1.AddCountryRelations(gameState, 1f, Countries.China);
          if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
            textFormatter1.AddEnemiesRelations(gameState, 1f);
          if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
            textFormatter1.AddFriendsRelations(gameState, 3f);
          textFormatter1.AddServicesEffectiveness(1f);
          textFormatter1.AddLiberalizationLevel(1f);
          textFormatter1.AddForgeryLevel(-3f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            textFormatter1.AddIncomeSource(gameState, -5f, true, IncomeSource.LightIndustry);
            textFormatter1.AddIncomeSource(gameState, -5f, true, IncomeSource.Services);
            textFormatter1.AddSelfFulfillment(1f);
            textFormatter1.AddLuxuryGoodsLevel(1f);
            textFormatter1.AddServicesEffectiveness(1f);
            textFormatter1.AddArmyIndustryEffectiveness(1f);
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              textFormatter1.AddFriendsRelations(gameState, 3f);
            textFormatter1.AddIntelligentsiaLoyalty(-1f);
            break;
          case 1:
            textFormatter1.AddIncomeSource(gameState, (float) -(10.0 - (double) ipi));
            textFormatter1.AddSelfFulfillment(1f);
            textFormatter1.AddUnityLevel(1f);
            textFormatter1.AddHeavyIndustryEffectiveness(1f);
            textFormatter1.AddArmyIndustryEffectiveness(1f);
            textFormatter1.AddLiberalizationLevel(-1f);
            textFormatter1.AddIntelligentsiaLoyalty(-1f);
            textFormatter1.AddCompetitivenessLevel(-1f);
            textFormatter2.AddTradeMutualExclusiveText(gameState);
            if (gameState.doctrines[DoctrineType.COMECON].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.COMECON].number > 0)
            {
              textFormatter3.AddCountryLiberalization(gameState, 1f, Countries.USSR, true);
              if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              {
                textFormatter3.AddFriendsRelations(gameState, -2f);
                textFormatter3.AddFriendsDiplomacyVector(gameState, -2f);
                break;
              }
              break;
            }
            break;
          case 2:
            textFormatter1.AddIncomeSource(gameState, (float) -(10.0 - (double) ipi));
            textFormatter1.AddPoliticalPower(5f);
            textFormatter1.AddEmploymentLevel(ipi / 3f);
            textFormatter1.AddSelfFulfillment(ipi / 3f);
            textFormatter1.AddUnityLevel(2f);
            textFormatter1.AddHeavyIndustryEffectiveness(2f);
            textFormatter1.AddArmyIndustryEffectiveness(2f);
            textFormatter1.AddAmericanEconomyLevel(gameState, -1f);
            textFormatter1.AddLiberalizationLevel(-2f);
            textFormatter1.AddCorruptionLevel(1f);
            textFormatter1.AddForgeryLevel(1f);
            textFormatter1.AddLuxuryGoodsLevel(-2f);
            textFormatter1.AddIntelligentsiaLoyalty(-2f);
            textFormatter1.AddCompetitivenessLevel(-2f);
            textFormatter2.AddTradeMutualExclusiveText(gameState);
            if (gameState.doctrines[DoctrineType.COMECON].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.COMECON].number > 0)
            {
              textFormatter3.AddCountryLiberalization(gameState, 1f, Countries.USSR, true);
              if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              {
                textFormatter3.AddFriendsRelations(gameState, -2f);
                textFormatter3.AddFriendsDiplomacyVector(gameState, -2f);
                break;
              }
              break;
            }
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number == 0)
        {
          textFormatter1.AddIncomeSource(gameState, -5f, true, IncomeSource.LightIndustry);
          textFormatter1.AddIncomeSource(gameState, -5f, true, IncomeSource.HeavyIndustry);
          textFormatter1.AddIncomeSource(gameState, -5f, true, IncomeSource.Agriculture);
          textFormatter1.AddIncomeSource(gameState, -5f, true, IncomeSource.Services);
          textFormatter1.AddCompetitivenessLevel(1f);
          textFormatter1.AddLuxuryGoodsLevel(5f);
          textFormatter1.AddCountryZoneRelations(1f);
          textFormatter1.AddCountryRelations(gameState, 3f, Countries.USA);
          textFormatter1.AddCountryRelations(gameState, 3f, Countries.China);
          if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
            textFormatter1.AddEnemiesRelations(gameState, 3f);
          if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
            textFormatter1.AddFriendsRelations(gameState, 3f);
          textFormatter1.AddSelfFulfillment(1f);
          textFormatter1.AddServicesEffectiveness(2f);
          textFormatter1.AddLiberalizationLevel(1f);
          textFormatter1.AddLightIndustryEffectiveness(-1f);
          textFormatter1.AddHeavyIndustryEffectiveness(-1f);
          textFormatter1.AddAgroEffectiveness(-1f);
          textFormatter1.AddForgeryLevel(-5f);
          break;
        }
        break;
    }
    return textFormatter3.HasFormattedTexts ? $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num}"]}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter1.NewFinalizeInColor()}\n{textFormatter2.Finalize()}\n<align=center><color=blue>{LanguageManager.inst["doctrines_window", "doctrineBad"]}:</color></align>\n{textFormatter3.NewFinalizeInColor()}" : $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num}"]}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter1.NewFinalizeInColor()}\n{textFormatter2.Finalize()}";
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
    float ipi = StatisticUtils.GetIPI(gameState);
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.TradePolicy].branch;
    int number = gameState.doctrines[DoctrineType.TradePolicy].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        incomeByIncomeSources[IncomeSource.LightIndustry] *= 0.95f;
        incomeByIncomeSources[IncomeSource.Services] *= 0.95f;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            incomeByIncomeSources[IncomeSource.LightIndustry] *= 0.95f;
            incomeByIncomeSources[IncomeSource.Services] *= 0.95f;
            return;
          case 1:
          case 2:
            incomeByIncomeSources[IncomeSource.Base] -= 10f - ipi;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number != 0)
          break;
        incomeByIncomeSources[IncomeSource.HeavyIndustry] *= 0.95f;
        incomeByIncomeSources[IncomeSource.LightIndustry] *= 0.95f;
        incomeByIncomeSources[IncomeSource.Agriculture] *= 0.95f;
        incomeByIncomeSources[IncomeSource.Services] *= 0.95f;
        break;
    }
  }

  public override void DoInfluence(GameState gameState)
  {
    float ipi = StatisticUtils.GetIPI(gameState);
    CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.TradePolicy].branch;
    int number = gameState.doctrines[DoctrineType.TradePolicy].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        ++gameState.LuxuryGoodsLevel;
        ++gameState.LiberalizationLevel;
        ++gameState.ServicesEffectiveness;
        gameState.ForgeryLevel -= 3f;
        using (Dictionary<Countries, Country>.Enumerator enumerator = gameState.countries.GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            KeyValuePair<Countries, Country> current = enumerator.Current;
            if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, current.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, current.Value))
              current.Value.RelationshipWithPlayer += 3f;
            if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, current.Value))
              ++current.Value.RelationshipWithPlayer;
            else if (current.Value.zoneType == Country.ZoneType.WestEurope)
              ++current.Value.RelationshipWithPlayer;
            ++gameState.countries[Countries.China].RelationshipWithPlayer;
            ++gameState.countries[Countries.USA].RelationshipWithPlayer;
          }
          break;
        }
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            ++gameState.SelfFulfillment;
            --gameState.IntelligentsiaLoyalty;
            ++gameState.ServicesEffectiveness;
            ++gameState.LuxuryGoodsLevel;
            ++gameState.ArmyIndustryEffectiveness;
            using (IEnumerator<KeyValuePair<Countries, Country>> enumerator = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, c.Value))).GetEnumerator())
            {
              while (enumerator.MoveNext())
                enumerator.Current.Value.RelationshipWithPlayer += 3f;
              return;
            }
          case 1:
            ++gameState.SelfFulfillment;
            --gameState.IntelligentsiaLoyalty;
            --gameState.LiberalizationLevel;
            ++gameState.UnityLevel;
            ++gameState.HeavyIndustryEffectiveness;
            ++gameState.ArmyIndustryEffectiveness;
            --gameState.CompetitivenessLevel;
            if (gameState.doctrines[DoctrineType.COMECON].branch != AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.COMECON].number <= 0)
              return;
            using (IEnumerator<KeyValuePair<Countries, Country>> enumerator = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, c.Value))).GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                KeyValuePair<Countries, Country> current = enumerator.Current;
                current.Value.RelationshipWithPlayer -= 2f;
                current.Value.LiberalizationVector += 2f;
                current.Value.ForeignPolicyVector -= 2f;
              }
              return;
            }
          case 2:
            ++gameState.CorruptionLevel;
            ++gameState.ForgeryLevel;
            gameState.IntelligentsiaLoyalty -= 2f;
            gameState.LiberalizationLevel -= 2f;
            gameState.UnityLevel += 2f;
            gameState.EmploymentLevel += ipi / 3f;
            gameState.SelfFulfillment += ipi / 3f;
            gameState.LuxuryGoodsLevel -= 2f;
            gameState.CompetitivenessLevel -= 2f;
            --gameState.AmericanEconomyLevel;
            gameState.PoliticalPower += 5f;
            gameState.HeavyIndustryEffectiveness += 2f;
            gameState.ArmyIndustryEffectiveness += 2f;
            if (gameState.doctrines[DoctrineType.COMECON].branch != AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.COMECON].number <= 0)
              return;
            using (IEnumerator<KeyValuePair<Countries, Country>> enumerator = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, c.Value))).GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                KeyValuePair<Countries, Country> current = enumerator.Current;
                current.Value.RelationshipWithPlayer -= 2f;
                current.Value.LiberalizationVector += 2f;
                current.Value.ForeignPolicyVector -= 2f;
              }
              return;
            }
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number != 0)
          break;
        gameState.LuxuryGoodsLevel += 5f;
        ++gameState.SelfFulfillment;
        ++gameState.LiberalizationLevel;
        gameState.ServicesEffectiveness += 2f;
        --gameState.LightIndustryEffectiveness;
        --gameState.HeavyIndustryEffectiveness;
        --gameState.AgroEffectiveness;
        ++gameState.CompetitivenessLevel;
        gameState.ForgeryLevel -= 5f;
        using (Dictionary<Countries, Country>.Enumerator enumerator = gameState.countries.GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            KeyValuePair<Countries, Country> current = enumerator.Current;
            if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, current.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, current.Value))
              current.Value.RelationshipWithPlayer += 3f;
            if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, current.Value))
              current.Value.RelationshipWithPlayer += 3f;
            else if (current.Value.zoneType == Country.ZoneType.WestEurope)
              current.Value.RelationshipWithPlayer += 3f;
            gameState.countries[Countries.China].RelationshipWithPlayer += 3f;
            gameState.countries[Countries.USA].RelationshipWithPlayer += 3f;
          }
          break;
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
      conditions.Add((gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.Central && (gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.TypeOfEconomy].number > 0), DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.Central, 0, false, false)));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      conditions.Add(((gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.TypeOfEconomy].number <= 0 ? (gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.BottomRight ? 0 : (gameState.doctrines[DoctrineType.TypeOfEconomy].number > 0 ? 1 : 0)) : 1) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.TypeOfEconomy, new DoctrineState[4]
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
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Bottom || gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.EU || gameState.eventsDone.TryGetValue(316, out eventCompletionState) && eventCompletionState.choice == 0)
      return;
    conditions.Add((gameState.countries[gameState.playerCountry].economyAlliance != 0, string.Format(LanguageManager.inst[nameof (conditions), "StateIsNoMilitaryAlliance"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.EU)) ?? ""));
  }
}

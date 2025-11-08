using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.COMECON)]
public class Doctrine4 : AbstractDoctrine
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
      new DoctrineState(AbstractDoctrine.DoctrineBranchType.Bottom, 0)
    }
  };
  private readonly Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> variants = new Dictionary<AbstractDoctrine.DoctrineBranchType, int[]>()
  {
    [AbstractDoctrine.DoctrineBranchType.Top] = new int[3]
    {
      28,
      27,
      26
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      29
    },
    [AbstractDoctrine.DoctrineBranchType.Bottom] = new int[2]
    {
      30,
      31 /*0x1F*/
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
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, c.Value))))
        keyValuePair.Value.RelationshipWithPlayer -= 0.5f * num;
    }
    else
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, c.Value))))
        keyValuePair.Value.LiberalizationVector += 0.5f * num;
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
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation().AddPoliticalPower(-50f * num1);
    if (DoctrineUtils.IsTheFirstHigher(newVariant, gameState.doctrines[this.DoctrineNumber]))
      textFormatter.AddFriendsRelations(gameState, -0.5f * num1);
    else
      textFormatter.AddCountryLiberalizationAlliance(gameState, 0.5f * num1, econtype: gameState.countries[gameState.playerCountry].economyAlliance);
    if (!this.IsInTransition(gameState))
    {
      float num2 = prolongedTransition ? 1f : 4f;
      textFormatter.AddLine(LanguageManager.inst["doctrines_window", "transition_max_message"]).AddPoliticalPower(-50f * num2);
      if (DoctrineUtils.IsTheFirstHigher(newVariant, gameState.doctrines[this.DoctrineNumber]))
        textFormatter.AddFriendsRelations(gameState, -0.5f * num2);
      else
        textFormatter.AddCountryLiberalizationAlliance(gameState, 0.5f * num2, econtype: gameState.countries[gameState.playerCountry].economyAlliance);
    }
    return textFormatter.Finalize();
  }

  protected override Dictionary<DoctrineState, List<DoctrineState>> IncidentList
  {
    get => this.incidentList;
  }

  public override Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> Variants => this.variants;

  public override string GetDescription(GameState gameState, DoctrineState variant)
  {
    int num1 = this.Variants[variant.branch][variant.number];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Country country = gameState.countries[gameState.playerCountry];
    float ipi = StatisticUtils.GetIPI(gameState);
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          textFormatter.AddCountryZoneRelationsNoOurBlock(1f);
          textFormatter.AddCountryZoneRelationsNoOurBlock(1f, Country.ZoneType.SouthEastAsia);
          textFormatter.AddCountryLiberalization(gameState, -1f, Countries.USSR, true);
          if (gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.None)
            textFormatter.AddCountryMilitaryAllianceRels(gameState, -1f, gameState.countries[gameState.playerCountry].militaryAlliance);
          textFormatter.AddExport(-1f);
          textFormatter.AddLiberalizationLevel(1f);
          textFormatter.AddRadicalsPower(1f);
          textFormatter.AddPoliticalPower(-15f);
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            textFormatter.AddPoliticalPower(15f);
            textFormatter.AddIntelligentsiaLoyalty(-1f);
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              textFormatter.AddFriendsRelations(gameState, -1f);
            textFormatter.AddCountryLiberalization(gameState, 1f, Countries.USSR, true);
            break;
          case 1:
            textFormatter.AddExport(1f);
            textFormatter.AddText(string.Format(LanguageManager.inst["doctrines_window", "comeconDoctrineBuff"], (object) CountryUtils.GetEconomicAllianceNameForCountry(gameState, gameState.playerCountry), (object) 4), "#006400");
            if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
              textFormatter.AddText(string.Format(LanguageManager.inst["doctrines_window", "comeconDoctrineBuff"], (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.AssociativeCOMECON), (object) 3), "#006400");
            if (gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
              textFormatter.AddCountryEconomyAllianceRels(gameState, 1f, gameState.countries[gameState.playerCountry].economyAlliance);
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
              textFormatter.AddEnemiesRelations(gameState, -3f);
            textFormatter.AddCountryZoneDiplomacyVectorNoBlock(-2f);
            textFormatter.AddCountryZoneDiplomacyVectorNoBlock(-2f, Country.ZoneType.EastEurope);
            textFormatter.AddCountryZoneDiplomacyVectorNoBlock(-2f, Country.ZoneType.SouthEastAsia);
            textFormatter.AddIntelligentsiaLoyalty(-2f);
            textFormatter.AddLiberalizationLevel(2f);
            textFormatter.AddPoliticalPower(15f);
            textFormatter.AddText($"{LanguageManager.inst["conditions", "Adds37"]}: {(gameState.Reserve < 500 || (double) ipi <= 7.0 ? "<sprite=0>" : "<sprite=1>")}", "blue");
            textFormatter.AddCountryZoneRelationsNoBlock(-1f);
            textFormatter.AddCountryZoneRelationsNoBlock(-1f, Country.ZoneType.EastEurope);
            textFormatter.AddCountryZoneRelationsNoBlock(-1f, Country.ZoneType.SouthEastAsia);
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
            {
              textFormatter.AddEnemiesDiplomacyVector(gameState, -2f);
              break;
            }
            break;
          case 2:
            int num2 = gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
            {
              if (c.Value.economyAlliance != gameState.countries[gameState.playerCountry].economyAlliance || c.Key == gameState.playerCountry)
                return false;
              return !CountryUtils.AreIdeologiesCompatible(gameState, c.Key, gameState.playerCountry) || CountryUtils.AreIdeologiesOpposite(gameState, c.Key, gameState.playerCountry);
            }));
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              textFormatter.AddFriendsRelations(gameState, 1f);
            textFormatter.AddExport(3f);
            textFormatter.AddText(string.Format(LanguageManager.inst["doctrines_window", "comeconDoctrineBuff"], (object) CountryUtils.GetEconomicAllianceNameForCountry(gameState, gameState.playerCountry), (object) 8), "#006400");
            if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON)
              textFormatter.AddText(string.Format(LanguageManager.inst["doctrines_window", "comeconDoctrineBuff"], (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.AssociativeCOMECON), (object) 6), "#006400");
            textFormatter.AddPoliticalPower(25f);
            textFormatter.AddIntelligentsiaLoyalty(-2f);
            textFormatter.AddText($"{LanguageManager.inst["statistic_values_names", "LiberalizationLevel"]}: {num2:+0.##;-0.##} ({LanguageManager.inst["doctrines_window", "areIdeologiesOpposite"]})", "#FF0000");
            textFormatter.AddCountryLiberalization(gameState, 1f, Countries.USSR, true);
            textFormatter.AddCountryZoneDiplomacyVectorNoBlock(-3f);
            textFormatter.AddCountryZoneDiplomacyVectorNoBlock(-3f, Country.ZoneType.EastEurope);
            textFormatter.AddCountryZoneDiplomacyVectorNoBlock(-3f, Country.ZoneType.SouthEastAsia);
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
              textFormatter.AddEnemiesRelations(gameState, -6f);
            textFormatter.AddText($"{LanguageManager.inst["conditions", "Adds37"]}: {(gameState.Reserve < 500 || (double) ipi <= 7.0 ? "<sprite=0>" : "<sprite=1>")}", "blue");
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
              textFormatter.AddEnemiesDiplomacyVector(gameState, -3f);
            textFormatter.AddCountryZoneRelationsNoBlock(-3f);
            textFormatter.AddCountryZoneRelationsNoBlock(-3f, Country.ZoneType.EastEurope);
            textFormatter.AddCountryZoneRelationsNoBlock(-3f, Country.ZoneType.SouthEastAsia);
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            textFormatter.AddText($"{LanguageManager.inst["conditions", "Adds36"]}: {(gameState.Reserve <= 500 || (double) ipi <= 7.0 ? "<sprite=1>" : "<sprite=0>")}", "blue");
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              textFormatter.AddFriendsRelations(gameState, -1f);
            textFormatter.AddCountryLiberalization(gameState, -3f, Countries.USSR, true);
            textFormatter.AddPoliticalPower(-15f);
            textFormatter.AddText($"{LanguageManager.inst["conditions", "Adds37"]}: {(gameState.Reserve < 500 || (double) ipi <= 7.0 ? "<sprite=0>" : "<sprite=1>")}", "blue");
            textFormatter.AddPoliticalPower(15f);
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              textFormatter.AddFriendsRelations(gameState, 1f);
            textFormatter.AddCountryLiberalization(gameState, 3f, Countries.USSR, true);
            textFormatter.AddIntelligentsiaLoyalty(-1f);
            textFormatter.AddExport(-3f);
            break;
          case 1:
            textFormatter.AddIntelligentsiaLoyalty(1f);
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
              textFormatter.AddEnemiesRelations(gameState, 1f);
            textFormatter.AddCountryZoneDiplomacyVectorNoBlock(1f);
            textFormatter.AddCountryZoneDiplomacyVectorNoBlock(1f, Country.ZoneType.EastEurope);
            textFormatter.AddCountryZoneDiplomacyVectorNoBlock(1f, Country.ZoneType.SouthEastAsia);
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              textFormatter.AddFriendsRelations(gameState, 1f);
            textFormatter.AddLibVectorOurIdeology(-1f, true);
            textFormatter.AddLibVectorOurIdeology(1f, false);
            textFormatter.AddExport(-3f);
            textFormatter.AddIncomeSource(gameState, (float) -gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
            {
              if (c.Value.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance && gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
                return true;
              return c.Value.militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance && gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.None;
            })));
            textFormatter.AddText($"{LanguageManager.inst["conditions", "Adds36"]}: {(gameState.Reserve <= 500 || (double) ipi <= 7.0 ? "<sprite=1>" : "<sprite=0>")}", "blue");
            textFormatter.AddCountryZoneDiplomacyVectorNoBlock(1f);
            textFormatter.AddCountryZoneDiplomacyVectorNoBlock(1f, Country.ZoneType.EastEurope);
            textFormatter.AddCountryZoneDiplomacyVectorNoBlock(1f, Country.ZoneType.SouthEastAsia);
            break;
        }
        break;
    }
    string transitionDescription = this.GetTransitionDescription(gameState);
    return country.economyAlliance == Country.EconomyAllianceType.None || CountryUtils.GetStringFriendlyAlliances(gameState) == null ? $"{LanguageManager.inst["doctrine_variant_descs", $"var{num1}"]}\n{transitionDescription}\n<align=center><color=red>{LanguageManager.inst["conditions", "NoEffects"]}</color></align>" : $"{LanguageManager.inst["doctrine_variant_descs", $"var{num1}"]}\n{transitionDescription}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter.NewFinalizeInColor()}";
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
    if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.None)
      return;
    int branch = (int) gameState.doctrines[DoctrineType.COMECON].branch;
    int number = gameState.doctrines[DoctrineType.COMECON].number;
    if (branch != 5 || number != 0)
      return;
    incomeByIncomeSources[IncomeSource.Base] -= (float) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (c.Value.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance && gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None)
        return true;
      return c.Value.militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance && gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.None;
    }));
  }

  public override void DoInfluence(GameState gameState)
  {
    if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.None || CountryUtils.GetStringFriendlyAlliances(gameState) == null)
      return;
    float ipi = StatisticUtils.GetIPI(gameState);
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.COMECON].branch;
    int number = gameState.doctrines[DoctrineType.COMECON].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        foreach (KeyValuePair<Countries, Country> country in gameState.countries)
        {
          if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value))
            --country.Value.RelationshipWithPlayer;
          else if (country.Value.zoneType == Country.ZoneType.WestEurope || country.Value.zoneType == Country.ZoneType.SouthEastAsia)
            ++country.Value.RelationshipWithPlayer;
        }
        CountryUtils.ChangeLiberalizationVector(gameState, -1f);
        --gameState.Export;
        ++gameState.RadicalsPower;
        ++gameState.LiberalizationLevel;
        gameState.PoliticalPower -= 15f;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
                --country.Value.RelationshipWithPlayer;
            }
            CountryUtils.ChangeLiberalizationVector(gameState, 1f);
            --gameState.IntelligentsiaLoyalty;
            gameState.PoliticalPower += 15f;
            return;
          case 1:
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
              {
                country.Value.RelationshipWithPlayer -= 3f;
                if ((double) ipi <= 7.0 || gameState.Reserve <= 500)
                  country.Value.ForeignPolicyVector -= 2f;
              }
              else if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
                ++country.Value.RelationshipWithPlayer;
              else if (country.Value.zoneType == Country.ZoneType.WestEurope || country.Value.zoneType == Country.ZoneType.EastEurope || country.Value.zoneType == Country.ZoneType.SouthEastAsia)
              {
                country.Value.RelationshipWithPlayer -= 2f;
                if ((double) ipi <= 7.0 || gameState.Reserve <= 500)
                  --country.Value.ForeignPolicyVector;
              }
            }
            ++gameState.Export;
            gameState.IntelligentsiaLoyalty -= 2f;
            gameState.LiberalizationLevel += 2f;
            gameState.PoliticalPower += 15f;
            return;
          case 2:
            int num = gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
            {
              if (c.Value.economyAlliance != gameState.countries[gameState.playerCountry].economyAlliance || c.Key == gameState.playerCountry)
                return false;
              return !CountryUtils.AreIdeologiesCompatible(gameState, c.Key, gameState.playerCountry) || CountryUtils.AreIdeologiesOpposite(gameState, c.Key, gameState.playerCountry);
            }));
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
              {
                country.Value.RelationshipWithPlayer -= 6f;
                if ((double) ipi <= 7.0 || gameState.Reserve <= 500)
                  country.Value.ForeignPolicyVector -= 3f;
              }
              else if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
              {
                ++country.Value.RelationshipWithPlayer;
                ++country.Value.LiberalizationVector;
              }
              else if (country.Value.zoneType == Country.ZoneType.WestEurope || country.Value.zoneType == Country.ZoneType.EastEurope || country.Value.zoneType == Country.ZoneType.SouthEastAsia)
              {
                country.Value.RelationshipWithPlayer -= 3f;
                if ((double) ipi <= 7.0 || gameState.Reserve <= 500)
                  country.Value.ForeignPolicyVector -= 3f;
              }
            }
            gameState.Export += 3f;
            gameState.IntelligentsiaLoyalty -= 2f;
            gameState.LiberalizationLevel += (float) num;
            gameState.PoliticalPower += 25f;
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            if ((double) ipi > 7.0 && gameState.Reserve > 500)
            {
              foreach (KeyValuePair<Countries, Country> country in gameState.countries)
              {
                if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
                  ++country.Value.RelationshipWithPlayer;
              }
              CountryUtils.ChangeLiberalizationVector(gameState, -3f);
              gameState.PoliticalPower -= 15f;
              return;
            }
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
                --country.Value.RelationshipWithPlayer;
            }
            CountryUtils.ChangeLiberalizationVector(gameState, 3f);
            gameState.Export -= 3f;
            --gameState.IntelligentsiaLoyalty;
            gameState.PoliticalPower += 15f;
            return;
          case 1:
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
                ++country.Value.RelationshipWithPlayer;
              else if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
              {
                ++country.Value.RelationshipWithPlayer;
                Country.GovernmentType? governmentType1 = country.Value.governmentType;
                Country.GovernmentType? governmentType2 = gameState.countries[Countries.USSR].governmentType;
                if (governmentType1.GetValueOrDefault() == governmentType2.GetValueOrDefault() & governmentType1.HasValue == governmentType2.HasValue)
                  --country.Value.LiberalizationVector;
                else
                  ++country.Value.LiberalizationVector;
              }
              else if (country.Value.zoneType == Country.ZoneType.WestEurope || country.Value.zoneType == Country.ZoneType.EastEurope || country.Value.zoneType == Country.ZoneType.SouthEastAsia)
              {
                ++country.Value.RelationshipWithPlayer;
                if ((double) ipi > 7.0 && gameState.Reserve > 500)
                  ++country.Value.ForeignPolicyVector;
              }
            }
            gameState.Export -= 3f;
            ++gameState.IntelligentsiaLoyalty;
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
    DoctrineState doctrine = gameState.doctrines[this.DoctrineNumber];
    IEnumerable<KeyValuePair<Countries, Country>> source = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.economyAlliance == Country.EconomyAllianceType.COMECON || cou.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact));
    float num1 = source.Any<KeyValuePair<Countries, Country>>() ? source.Average<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, float>) (cou => cou.Value.RelationshipWithPlayer)) : 0.0f;
    float num2 = source.Any<KeyValuePair<Countries, Country>>() ? source.Average<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, float>) (cou => cou.Value.LiberalizationVector)) : 0.0f;
    if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.Top)
    {
      if (newVariant.number < doctrine.number && newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top || newVariant.branch != AbstractDoctrine.DoctrineBranchType.Top)
        conditions.Add((((double) num1 > 50.0 ? 1 : ((double) num2 > 50.0 ? 1 : 0)) != 0, $"{LanguageManager.inst["doctrines_window", "loyaltyAlly"]} > 50 {LanguageManager.inst["doctrines_window", "OR"]} {LanguageManager.inst["doctrines_window", "liberalizationAlly"]} > 50"));
      else
        conditions.Add(((double) num1 > 50.0, LanguageManager.inst["doctrines_window", "loyaltyAlly"] + " > 50"));
    }
    else if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.Bottom)
    {
      if (newVariant.number > doctrine.number && newVariant.branch == AbstractDoctrine.DoctrineBranchType.Bottom)
        conditions.Add((((double) num1 > 50.0 ? 1 : ((double) num2 > 50.0 ? 1 : 0)) != 0, $"{LanguageManager.inst["doctrines_window", "loyaltyAlly"]} > 50 {LanguageManager.inst["doctrines_window", "OR"]} {LanguageManager.inst["doctrines_window", "liberalizationAlly"]} > 50"));
      else
        conditions.Add(((double) num1 > 50.0, LanguageManager.inst["doctrines_window", "loyaltyAlly"] + " > 50"));
    }
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      conditions.Add((((double) num1 > 50.0 ? 1 : ((double) num2 > 50.0 ? 1 : 0)) != 0, $"{LanguageManager.inst["doctrines_window", "loyaltyAlly"]} > 50 {LanguageManager.inst["doctrines_window", "OR"]} {LanguageManager.inst["doctrines_window", "liberalizationAlly"]} > 50"));
    else
      conditions.Add(((double) num1 > 50.0, LanguageManager.inst["doctrines_window", "loyaltyAlly"] + " > 50"));
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top && newVariant.number > 1)
      conditions.Add((gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.DiplomacyLine].number >= 1, DoctrineUtils.GetNeedDoctrineString(DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 1, true)));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top && newVariant.number == 1)
      conditions.Add((gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.DiplomacyLine].number >= 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 0, true)));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top && newVariant.number == 0)
      conditions.Add((gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Central, DoctrineUtils.GetNeedDoctrineString(DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, true)));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Central)
      conditions.Add(((gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.DiplomacyLine].number != 0 ? (gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Central ? 1 : 0) : 1) != 0, DoctrineUtils.GetNeedDoctrineString(DoctrineType.DiplomacyLine, new DoctrineState[2]
      {
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.Central
        },
        new DoctrineState()
        {
          branch = AbstractDoctrine.DoctrineBranchType.Bottom,
          number = 0
        }
      })));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      conditions.Add((gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom, DoctrineUtils.GetNeedDoctrineString(DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, false)));
    EventCompletionState eventCompletionState;
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Bottom && newVariant.number == 1 || gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.EU || gameState.eventsDone.TryGetValue(316, out eventCompletionState) && eventCompletionState.choice == 0)
      return;
    conditions.Add((gameState.countries[gameState.playerCountry].economyAlliance != 0, string.Format(LanguageManager.inst[nameof (conditions), "StateIsNoMilitaryAlliance"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.EU)) ?? ""));
  }
}

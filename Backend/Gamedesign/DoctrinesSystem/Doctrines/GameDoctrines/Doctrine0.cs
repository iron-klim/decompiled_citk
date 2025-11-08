using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines.GameDoctrines;

[Doctrine(DoctrineType.DiplomacyLine)]
public class Doctrine0 : AbstractDoctrine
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
      2,
      1,
      0
    },
    [AbstractDoctrine.DoctrineBranchType.Central] = new int[1]
    {
      3
    },
    [AbstractDoctrine.DoctrineBranchType.Bottom] = new int[2]
    {
      4,
      5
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
    Country country = gameState.countries[gameState.playerCountry];
    string str1 = "";
    float forSocialStability = CountryUtils.GetDiplomacyLineEffectForSocialStability(gameState, variant.number, variant.branch);
    if ((double) forSocialStability != 0.0)
      textFormatter1.AddSocialStabilityOfThirdWorldPuppets(gameState, gameState.playerCountry, forSocialStability);
    AbstractDoctrine.DoctrineBranchType branch = variant.branch;
    int number = variant.number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          textFormatter1.AddCountryMilitaryAllianceRels(gameState, 1f, Country.MilitaryAllianceType.OfficialNeutrality);
          textFormatter1.AddIncomeSource(gameState, 5f, true, IncomeSource.Trade);
          textFormatter1.AddLibVectorOurIdeology(-1f, true);
          textFormatter1.AddLibVectorOurIdeology(1f, false);
          textFormatter1.AddWarheadsQuantity(-1f);
          for (int faction = 0; faction < 8; ++faction)
          {
            if (faction < 4 || faction == 7)
              str1 = $"{str1} {HighCouncilUtils.GetCurrentFactionName(gameState, (Factions) faction)}{","}";
          }
          string str2 = str1.Remove(str1.Length - 1);
          textFormatter1.AddText($"- 1 {LanguageManager.inst["conditions", "PolPower0"]}: {str2}", "#FF0000");
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            textFormatter1.AddCountryLiberalization(gameState, -1f, Countries.USSR, true);
            textFormatter1.AddPoliticalPower((float) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance)));
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
              textFormatter1.AddEnemiesRelations(gameState, -2f);
            for (int faction = 4; faction < 7; ++faction)
              str1 = $"{str1} {HighCouncilUtils.GetCurrentFactionName(gameState, (Factions) faction)}{","}";
            string str3 = str1.Remove(str1.Length - 1);
            textFormatter1.AddRadicalsPower(1f);
            textFormatter1.AddText($"- 1 {LanguageManager.inst["conditions", "PolPower0"]}: {str3}", "#FF0000");
            break;
          case 1:
            textFormatter1.AddCountryLiberalization(gameState, -1f, Countries.USSR, true);
            textFormatter1.AddLiberalizationLevel(-1f);
            if (gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.zoneType == Country.ZoneType.WestEurope && !CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, cou.Value))) > 0)
              textFormatter1.AddCountryZoneRelationsNoEnemyBlock(1f);
            textFormatter1.AddIntelligentsiaLoyalty(3f);
            textFormatter1.AddPoliticalPower((float) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
            {
              Country.GovernmentType? governmentType1 = c.Value.governmentType;
              Country.GovernmentType? governmentType2 = gameState.countries[gameState.playerCountry].governmentType;
              return governmentType1.GetValueOrDefault() == governmentType2.GetValueOrDefault() & governmentType1.HasValue == governmentType2.HasValue || c.Value.militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance;
            })));
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              textFormatter1.AddFriendsRelations(gameState, -1f);
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
            {
              textFormatter1.AddEnemiesDiplomacyVector(gameState, -1f);
              textFormatter1.AddEnemiesRelations(gameState, -5f);
            }
            for (int faction = 3; faction < 7; ++faction)
              str1 = $"{str1} {HighCouncilUtils.GetCurrentFactionName(gameState, (Factions) faction)}{","}";
            string str4 = str1.Remove(str1.Length - 1);
            textFormatter1.AddExport(-1f);
            textFormatter1.AddRadicalsPower(1f);
            textFormatter1.AddIncomeSource(gameState, -5f, true, IncomeSource.Trade);
            textFormatter1.AddText($"- 1 {LanguageManager.inst["conditions", "PolPower0"]}: {str4}", "#FF0000");
            break;
          case 2:
            textFormatter1.AddCountryLiberalization(gameState, -2f, Countries.USSR, true);
            textFormatter1.AddRadicalsPower(-3f);
            textFormatter1.AddLiberalizationLevel(-3f);
            textFormatter1.AddIntelligentsiaLoyalty(3f);
            textFormatter1.AddPoliticalPower(25f);
            if (CountryUtils.GetStringFriendlyAlliances(gameState) != null)
              textFormatter1.AddFriendsRelations(gameState, -2f);
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
            {
              textFormatter1.AddEnemiesDiplomacyVector(gameState, -1f);
              textFormatter1.AddEnemiesRelations(gameState, -5f);
            }
            textFormatter1.AddIncomeSource(gameState, -25f, true, IncomeSource.Trade);
            textFormatter1.AddExport(-5f);
            for (int faction = 2; faction < 7; ++faction)
              str1 = $"{str1} {HighCouncilUtils.GetCurrentFactionName(gameState, (Factions) faction)}{","}";
            string str5 = str1.Remove(str1.Length - 1);
            textFormatter1.AddText($"- 1 {LanguageManager.inst["conditions", "PolPower0"]}: {str5}", "#FF0000");
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            textFormatter1.AddRadicalsPower(-2f).AddIntelligentsiaLoyalty(3f).AddIncomeSource(gameState, 25f, true, IncomeSource.Trade).AddMilitaryStaffLoyalty(-1f).AddSpecialServicesLoyalty(-1f).AddSpecialServices(-2f).AddCombatability(-4f).AddWarheadsQuantity(-5f);
            textFormatter1.AddLibVectorOurIdeology(3f, false);
            for (int faction = 0; faction < 8; ++faction)
            {
              if (faction != 5 && faction != 6)
                str1 = $"{str1} {HighCouncilUtils.GetCurrentFactionName(gameState, (Factions) faction)}{","}";
            }
            string str6 = str1.Remove(str1.Length - 1);
            textFormatter1.AddText($"- 1 {LanguageManager.inst["conditions", "PolPower0"]}: {str6}", "#FF0000");
            break;
          case 1:
            textFormatter1.AddIntelligentsiaLoyalty(2f);
            textFormatter1.AddIncomeSource(gameState, 50f, true, IncomeSource.Trade);
            if (CountryUtils.GetStringEnemiesAlliances(gameState) != null)
              textFormatter1.AddEnemiesRelations(gameState, 3f);
            textFormatter1.AddRadicalsPower(1f);
            textFormatter1.AddSpecialServices(-1f);
            textFormatter1.AddCombatability(-2f);
            textFormatter1.AddWarheadsQuantity(-3f);
            textFormatter1.AddLibVectorOurIdeology(-1f, true);
            textFormatter1.AddLibVectorOurIdeology(5f, false);
            textFormatter1.AddLibVectorIdeologyCentrism(-4f, true);
            for (int faction = 0; faction < 8; ++faction)
            {
              if (faction != 6)
                str1 = $"{str1} {HighCouncilUtils.GetCurrentFactionName(gameState, (Factions) faction)}{","}";
            }
            string str7 = str1.Remove(str1.Length - 1);
            textFormatter1.AddText($"- 1 {LanguageManager.inst["conditions", "PolPower0"]}: {str7}", "#FF0000");
            break;
        }
        break;
    }
    if (gameState.doctrines[DoctrineType.TradePolicy].branch != AbstractDoctrine.DoctrineBranchType.Top && num < 3)
      textFormatter2.AddUnityLevel(-3f);
    else if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Top && num > 2)
      textFormatter2.AddCompetitivenessLevel(-1f);
    if (gameState.doctrines[DoctrineType.ArmyDoctrine].branch != AbstractDoctrine.DoctrineBranchType.Top && num < 3)
    {
      textFormatter2.AddMilitaryStaffLoyalty((float) (gameState.doctrines[DoctrineType.ArmyDoctrine].number * 2 - 2));
      textFormatter2.AddSpecialServicesLoyalty((float) (gameState.doctrines[DoctrineType.ArmyDoctrine].number * 2 - 2));
    }
    if (gameState.doctrines[DoctrineType.TradePolicy].branch != AbstractDoctrine.DoctrineBranchType.Top && num < 3)
      textFormatter2.AddCompetitivenessLevel(1f);
    return textFormatter2.HasFormattedTexts ? $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num}"]}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter1.NewFinalizeInColor()}\n<align=center><color=blue>{LanguageManager.inst["doctrines_window", "doctrineBad"]}:</color></align>\n{textFormatter2.NewFinalizeInColor()}" : $"<color=blue><align=center>{LanguageManager.inst["doctrines_window", "desc"]}:</color></align>\n{LanguageManager.inst["doctrine_variant_descs", $"var{num}"]}\n<align=center><color=blue>{LanguageManager.inst["conditions", "EveryMonth"]}</color></align>\n{textFormatter1.NewFinalizeInColor()}";
  }

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources)
  {
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.DiplomacyLine].branch;
    int number = gameState.doctrines[DoctrineType.DiplomacyLine].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          break;
        incomeByIncomeSources[IncomeSource.Trade] *= 1.05f;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        if (number != 1)
        {
          if (number != 2)
            break;
          incomeByIncomeSources[IncomeSource.Trade] *= 0.75f;
          break;
        }
        incomeByIncomeSources[IncomeSource.Trade] *= 0.95f;
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        if (number != 0)
        {
          if (number != 1)
            break;
          incomeByIncomeSources[IncomeSource.Trade] *= 1.5f;
          break;
        }
        incomeByIncomeSources[IncomeSource.Trade] *= 1.25f;
        break;
    }
  }

  public override void DoInfluence(GameState gameState)
  {
    float forSocialStability = CountryUtils.GetDiplomacyLineEffectForSocialStability(gameState);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame || !c.Value.isCoupAvailable)
        return false;
      Countries? puppetOf = c.Value.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue;
    })))
      keyValuePair.Value.SocPolStability += forSocialStability;
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.DiplomacyLine].branch;
    int number = gameState.doctrines[DoctrineType.DiplomacyLine].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch => ch.Value.status == CharacterInfo.PoliticStatus.Alive && ch.Key != gameState.gameCharacter && PoliticUtils.GetFactionFromPolitician(ch.Value) != Factions.Moderate && PoliticUtils.GetFactionFromPolitician(ch.Value) != Factions.Reformist && PoliticUtils.GetFactionFromPolitician(ch.Value) != Factions.LiberalDemocracy)))
            --keyValuePair.Value.Power;
          foreach (KeyValuePair<Countries, Country> country in gameState.countries)
          {
            if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value))
              country.Value.RelationshipWithPlayer += 3f;
            else if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
            {
              Country.GovernmentType? governmentType1 = country.Value.governmentType;
              Country.GovernmentType? governmentType2 = gameState.countries[Countries.USSR].governmentType;
              if (governmentType1.GetValueOrDefault() == governmentType2.GetValueOrDefault() & governmentType1.HasValue == governmentType2.HasValue)
                --country.Value.LiberalizationVector;
              else
                ++country.Value.LiberalizationVector;
            }
            if (country.Value.militaryAlliance == Country.MilitaryAllianceType.OfficialNeutrality || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
              ++country.Value.RelationshipWithPlayer;
          }
          --gameState.WarheadsQuantity;
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch => ch.Value.status == CharacterInfo.PoliticStatus.Alive && ch.Key != gameState.gameCharacter && PoliticUtils.IsInFactionRange(ch.Value, Factions.Moderate, Factions.NationalLiberal))))
              --keyValuePair.Value.Power;
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
                country.Value.RelationshipWithPlayer -= 2f;
              else if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
                --country.Value.LiberalizationVector;
            }
            ++gameState.RadicalsPower;
            gameState.PoliticalPower += (float) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance));
            break;
          case 1:
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch => ch.Value.status == CharacterInfo.PoliticStatus.Alive && ch.Key != gameState.gameCharacter && PoliticUtils.IsInFactionRange(ch.Value, Factions.Conservative, Factions.NationalLiberal))))
              --keyValuePair.Value.Power;
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (country.Value.zoneType == Country.ZoneType.WestEurope && !CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value))
                ++country.Value.ForeignPolicyVector;
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
              {
                country.Value.RelationshipWithPlayer -= 5f;
                --country.Value.ForeignPolicyVector;
              }
              else if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
              {
                --country.Value.RelationshipWithPlayer;
                --country.Value.LiberalizationVector;
                ++country.Value.ForeignPolicyVector;
              }
            }
            --gameState.Export;
            ++gameState.RadicalsPower;
            --gameState.LiberalizationLevel;
            gameState.IntelligentsiaLoyalty -= 3f;
            gameState.PoliticalPower += (float) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
            {
              Country.GovernmentType? governmentType3 = c.Value.governmentType;
              Country.GovernmentType? governmentType4 = gameState.countries[gameState.playerCountry].governmentType;
              return governmentType3.GetValueOrDefault() == governmentType4.GetValueOrDefault() & governmentType3.HasValue == governmentType4.HasValue || c.Value.militaryAlliance == gameState.countries[gameState.playerCountry].militaryAlliance;
            }));
            break;
          case 2:
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch => ch.Value.status == CharacterInfo.PoliticStatus.Alive && ch.Key != gameState.gameCharacter && PoliticUtils.IsInFactionRange(ch.Value, Factions.NeoTrotskyist, Factions.NationalLiberal))))
              --keyValuePair.Value.Power;
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
              {
                country.Value.RelationshipWithPlayer -= 5f;
                --country.Value.ForeignPolicyVector;
              }
              else if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
              {
                country.Value.RelationshipWithPlayer -= 2f;
                country.Value.LiberalizationVector -= 2f;
                ++country.Value.ForeignPolicyVector;
              }
            }
            gameState.Export -= 5f;
            gameState.RadicalsPower -= 3f;
            gameState.PoliticalPower += 25f;
            gameState.LiberalizationLevel -= 3f;
            gameState.IntelligentsiaLoyalty += 3f;
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch => ch.Value.status == CharacterInfo.PoliticStatus.Alive && ch.Key != gameState.gameCharacter && PoliticUtils.GetFactionFromPolitician(ch.Value) != Factions.Reformist && PoliticUtils.GetFactionFromPolitician(ch.Value) != Factions.LiberalDemocracy)))
              --keyValuePair.Value.Power;
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
              {
                Country.GovernmentType? governmentType5 = country.Value.governmentType;
                Country.GovernmentType? governmentType6 = gameState.countries[Countries.USSR].governmentType;
                if (!(governmentType5.GetValueOrDefault() == governmentType6.GetValueOrDefault() & governmentType5.HasValue == governmentType6.HasValue))
                  country.Value.LiberalizationVector += 3f;
              }
              else if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
                country.Value.RelationshipWithPlayer += 3f;
            }
            if (!string.IsNullOrEmpty(CountryUtils.GetStringEnemiesAlliances(gameState)))
              gameState.LiberalizationLevel += 3f;
            ++gameState.RadicalsPower;
            gameState.IntelligentsiaLoyalty += 2f;
            gameState.Combatability -= 2f;
            gameState.WarheadsQuantity -= 3f;
            --gameState.SpecialServices;
            break;
          case 1:
            foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (ch => ch.Value.status == CharacterInfo.PoliticStatus.Alive && ch.Key != gameState.gameCharacter && PoliticUtils.GetFactionFromPolitician(ch.Value) != Factions.LiberalDemocracy)))
              --keyValuePair.Value.Power;
            List<Country.GovernmentType> governmentTypeList = new List<Country.GovernmentType>()
            {
              Country.GovernmentType.SocialDemocracy,
              Country.GovernmentType.Centrism,
              Country.GovernmentType.LiberalProgressive,
              Country.GovernmentType.LiberalConservative,
              Country.GovernmentType.ClassicalLiberalism,
              Country.GovernmentType.LiberalCorporativism
            };
            foreach (KeyValuePair<Countries, Country> country in gameState.countries)
            {
              if (CountryUtils.IsCountryInFriendlyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, country.Value))
              {
                Country.GovernmentType? governmentType7 = country.Value.governmentType;
                Country.GovernmentType? governmentType8 = gameState.countries[Countries.USSR].governmentType;
                if (governmentType7.GetValueOrDefault() == governmentType8.GetValueOrDefault() & governmentType7.HasValue == governmentType8.HasValue)
                  --country.Value.LiberalizationVector;
                else
                  country.Value.LiberalizationVector += 5f;
                if (governmentTypeList.Contains(country.Value.governmentType.Value))
                  country.Value.LiberalizationVector -= 4f;
              }
              else if (CountryUtils.IsCountryInEnemyMilitaryAlliance(gameState, country.Value) || CountryUtils.IsCountryInEnemyEconomicAlliance(gameState, country.Value))
                country.Value.RelationshipWithPlayer += 3f;
            }
            if (!string.IsNullOrEmpty(CountryUtils.GetStringEnemiesAlliances(gameState)))
              gameState.LiberalizationLevel += 3f;
            gameState.RadicalsPower -= 2f;
            gameState.IntelligentsiaLoyalty += 3f;
            gameState.Combatability -= 4f;
            gameState.WarheadsQuantity -= 5f;
            gameState.SpecialServices -= 2f;
            --gameState.MilitaryStaffLoyalty;
            --gameState.SpecialServicesLoyalty;
            break;
        }
        break;
    }
    if (gameState.doctrines[DoctrineType.TradePolicy].branch != AbstractDoctrine.DoctrineBranchType.Top)
    {
      if (gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Top)
      {
        ++gameState.CompetitivenessLevel;
        gameState.UnityLevel -= 3f;
      }
    }
    else if (gameState.doctrines[DoctrineType.TradePolicy].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top)
      gameState.CompetitivenessLevel -= 3f;
    if (gameState.doctrines[DoctrineType.ArmyDoctrine].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.ArmyDoctrine].number > 0)
    {
      if (gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Central)
      {
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO || c.Value.militaryAlliance == Country.MilitaryAllianceType.AACS)))
          --keyValuePair.Value.RelationshipWithPlayer;
      }
      else
      {
        if (gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Bottom)
          return;
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO || c.Value.militaryAlliance == Country.MilitaryAllianceType.AACS)))
          keyValuePair.Value.RelationshipWithPlayer -= (float) (2 + gameState.doctrines[DoctrineType.DiplomacyLine].number * 2);
      }
    }
    else
    {
      if (gameState.doctrines[DoctrineType.ArmyDoctrine].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top)
        return;
      gameState.MilitaryStaffLoyalty -= (float) (2 + gameState.doctrines[DoctrineType.ArmyDoctrine].number * 2);
      gameState.SpecialServicesLoyalty -= (float) (2 + gameState.doctrines[DoctrineType.ArmyDoctrine].number * 2);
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
      conditions.Add((gameState.doctrines[DoctrineType.ArmyDoctrine].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.ArmyDoctrine].number >= 1, DoctrineUtils.GetNeedDoctrineString(DoctrineType.ArmyDoctrine, AbstractDoctrine.DoctrineBranchType.Top, 1, true)));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Bottom && newVariant.number == 1)
      conditions.Add((gameState.Defcon > 4, LanguageManager.inst["statistic_values_names", "DEFCON"] + " - 5"));
    if (newVariant.branch != AbstractDoctrine.DoctrineBranchType.Top)
      conditions.Add((gameState.doctrines[DoctrineType.InternationalDepartment].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.InternationalDepartment].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.InternationalDepartment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight, DoctrineUtils.GetNeedDoctrineString(DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.Central, 0, false)));
    else if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Top)
    {
      ModificatorState modificatorState;
      conditions.Add((!gameState.activeModificators.TryGetValue(53, out modificatorState) || modificatorState.level != 2, $"{LanguageManager.inst["notifications_names", "notification27"]}: {LanguageManager.inst["modif_desc", "modif53var2"]}"));
      conditions.Add((!gameState.activeModificators.TryGetValue(53, out ModificatorState _) || modificatorState.level != 7, $"{LanguageManager.inst["notifications_names", "notification27"]}: {LanguageManager.inst["modif_desc", "modif53var7"]}"));
    }
    EventCompletionState eventCompletionState;
    if (newVariant.branch == AbstractDoctrine.DoctrineBranchType.Bottom && newVariant.number == 1 || gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.EU || gameState.eventsDone.TryGetValue(316, out eventCompletionState) && eventCompletionState.choice == 0)
      return;
    conditions.Add((gameState.countries[gameState.playerCountry].economyAlliance != 0, string.Format(LanguageManager.inst[nameof (conditions), "StateIsNoMilitaryAlliance"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.EU)) ?? ""));
  }
}

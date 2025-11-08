using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.TraitsSystem.Traits.GameTraits;

[Backend.Gamedesign.TraitsSystem.Trait(Backend.Gamedesign.Traits.Atlantophile)]
public class Trait1 : AbstractTrait
{
  public override bool CanParticipateInConspiracy(ConspiracyType conspiracyType) => true;

  public override void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources,
    Characters character)
  {
  }

  public override void DoInfluence(GameState gameState, Characters character)
  {
    float negativeTraitEffetcs = MinisterUtils.GetMultiplyOfNegativeTraitEffetcs();
    float multiplierCharacteristics = MinisterUtils.GetMultiplierCharacteristics(gameState, gameState.characters[character].charLevel[CharacterInfo.PoliticCharacteristic.Thrift], gameState.characters[character].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue], gameState.characters[character].charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy], (PoliticPosition) ((int) gameState.politicPositions[character] ?? 10));
    int num = gameState.Defcon - 4;
    bool flag = gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Top;
    PoliticPosition? politicPosition = gameState.politicPositions[character];
    if (!politicPosition.HasValue)
      return;
    switch (politicPosition.GetValueOrDefault())
    {
      case PoliticPosition.SecondSecretary:
      case PoliticPosition.ChairmanOfTheSupremeCouncil:
      case PoliticPosition.President:
        gameState.countries[Countries.USA].RelationshipWithPlayer += multiplierCharacteristics;
        CountryUtils.ChangeZoneRelations(gameState, multiplierCharacteristics);
        gameState.SelfFulfillment += 0.5f * multiplierCharacteristics;
        gameState.LiberalizationLevel += 2f * negativeTraitEffetcs;
        gameState.UnityLevel -= 2f * negativeTraitEffetcs;
        gameState.SpecialServices -= 2f * negativeTraitEffetcs;
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.SocialPatriot, -0.5f * negativeTraitEffetcs);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.NeoTrotskyist, -0.5f * negativeTraitEffetcs);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.NeoStalinist, -0.5f * negativeTraitEffetcs);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Conservative, -0.5f * negativeTraitEffetcs);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Moderate, -0.5f * negativeTraitEffetcs);
        break;
      case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
        gameState.countries[Countries.USA].RelationshipWithPlayer += multiplierCharacteristics;
        CountryUtils.ChangeZoneRelations(gameState, multiplierCharacteristics);
        gameState.SelfFulfillment += 0.5f * multiplierCharacteristics;
        gameState.LiberalizationLevel += (float) (2.0 * (flag ? 0.33000001311302185 : 1.0));
        gameState.UnityLevel -= (float) (-2.0 * (flag ? 0.33000001311302185 : 1.0));
        gameState.SpecialServices -= (float) (-2.0 * (flag ? 0.33000001311302185 : 1.0));
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.SocialPatriot, -0.5f * negativeTraitEffetcs);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.NeoTrotskyist, -0.5f * negativeTraitEffetcs);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.NeoStalinist, -0.5f * negativeTraitEffetcs);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Conservative, -0.5f * negativeTraitEffetcs);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Moderate, -0.5f * negativeTraitEffetcs);
        break;
      case PoliticPosition.ForeignSecretary:
      case PoliticPosition.GRU:
        gameState.countries[Countries.USA].RelationshipWithPlayer += multiplierCharacteristics;
        CountryUtils.ChangeZoneRelations(gameState, multiplierCharacteristics);
        CountryUtils.ChangeLiberalizationVector(gameState, 2f * negativeTraitEffetcs);
        gameState.ArmyLoyalty += multiplierCharacteristics;
        gameState.WarheadsQuantity -= 1f * negativeTraitEffetcs;
        gameState.MilitaryStaffLoyalty -= 2f * negativeTraitEffetcs;
        gameState.Combatability -= 2f * negativeTraitEffetcs;
        break;
      case PoliticPosition.MinisterOfFinance:
      case PoliticPosition.MinisterOfAgriculture:
      case PoliticPosition.MinisterOfIndustry:
        gameState.LightIndustryEffectiveness += num > 0 ? (float) num * multiplierCharacteristics : 0.0f;
        gameState.HeavyIndustryEffectiveness += num > 0 ? (float) num * multiplierCharacteristics : 0.0f;
        gameState.AgroEffectiveness += num > 0 ? (float) num * multiplierCharacteristics : 0.0f;
        gameState.LuxuryGoodsLevel += multiplierCharacteristics;
        gameState.FirstNeedsGoods += multiplierCharacteristics;
        gameState.CompetitivenessLevel -= 1f * negativeTraitEffetcs;
        gameState.Export -= 1f * negativeTraitEffetcs;
        break;
      case PoliticPosition.ChairmanOfTheKGB:
        gameState.countries[Countries.USA].RelationshipWithPlayer += multiplierCharacteristics;
        gameState.IntelligentsiaLoyalty += multiplierCharacteristics;
        gameState.RadicalsPower += 1f * negativeTraitEffetcs;
        gameState.FreedomLevel += 2f * negativeTraitEffetcs;
        gameState.LiberalizationLevel += 2f * negativeTraitEffetcs;
        gameState.SpecialServices -= 2f * negativeTraitEffetcs;
        break;
      case PoliticPosition.MinisterOfEducation:
        gameState.EducationAccess += multiplierCharacteristics;
        gameState.IntelligentsiaLoyalty += multiplierCharacteristics;
        gameState.RadicalsPower += 2f * negativeTraitEffetcs;
        gameState.Education -= 3f * negativeTraitEffetcs;
        gameState.LiberalizationLevel += 3f * negativeTraitEffetcs;
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.LiberalDemocracy, 0.5f * multiplierCharacteristics);
        break;
      case PoliticPosition.MinisterForYouthAffairs:
        gameState.IntelligentsiaLoyalty += multiplierCharacteristics;
        gameState.SpiritualContentment += multiplierCharacteristics;
        gameState.FreedomLevel += 2f * negativeTraitEffetcs;
        gameState.LiberalizationLevel += 3f * negativeTraitEffetcs;
        gameState.UnityLevel -= 2f * negativeTraitEffetcs;
        break;
      case PoliticPosition.MinisterOfInternalAffairs:
        gameState.IntelligentsiaLoyalty += 0.5f * multiplierCharacteristics;
        gameState.RadicalsPower -= -0.5f * multiplierCharacteristics;
        gameState.LiberalizationLevel += 1f * negativeTraitEffetcs;
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.SocialPatriot, -1f * negativeTraitEffetcs);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.NeoTrotskyist, -1f * negativeTraitEffetcs);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.NeoStalinist, -1f * negativeTraitEffetcs);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Conservative, -1f * negativeTraitEffetcs);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Moderate, -1f * negativeTraitEffetcs);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Reformist, 0.5f * multiplierCharacteristics);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.LiberalDemocracy, 0.5f * multiplierCharacteristics);
        break;
      case PoliticPosition.MinisterOfDefense:
        gameState.countries[Countries.USA].RelationshipWithPlayer += multiplierCharacteristics;
        gameState.countries[Countries.China].RelationshipWithPlayer += multiplierCharacteristics;
        CountryUtils.ChangeZoneRelations(gameState, multiplierCharacteristics);
        gameState.ArmyLoyalty += multiplierCharacteristics;
        gameState.IntelligentsiaLoyalty += 0.5f * multiplierCharacteristics;
        gameState.MilitaryStaffLoyalty -= 1f * negativeTraitEffetcs;
        using (IEnumerator<KeyValuePair<Countries, Country>> enumerator = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str => str.Value.economyAlliance == Country.EconomyAllianceType.COMECON && str.Key != gameState.playerCountry)).GetEnumerator())
        {
          while (enumerator.MoveNext())
            enumerator.Current.Value.LiberalizationVector += 5f * negativeTraitEffetcs;
          break;
        }
    }
  }

  public override string GetDescription(
    GameState gameState,
    int thift,
    int intrigue,
    int diplomacy,
    PoliticPosition? position,
    Countries homeland,
    Factions factionTrait = Factions.Conservative)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    int num1 = gameState.Defcon - 4;
    float negativeTraitEffetcs = MinisterUtils.GetMultiplyOfNegativeTraitEffetcs();
    float num2 = !position.HasValue ? 0.0f : MinisterUtils.GetMultiplierCharacteristics(gameState, thift, intrigue, diplomacy, position.Value);
    bool flag = gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Top;
    if (position.HasValue)
    {
      switch (position.GetValueOrDefault())
      {
        case PoliticPosition.SecondSecretary:
        case PoliticPosition.ChairmanOfTheSupremeCouncil:
        case PoliticPosition.President:
          textFormatter.AddCountryRelations(gameState, num2, Countries.USA, change_name: true);
          textFormatter.AddCountryZoneRelations(num2);
          textFormatter.AddSelfFulfillment(0.5f * num2);
          textFormatter.AddLiberalizationLevel(2f * negativeTraitEffetcs);
          textFormatter.AddUnityLevel(-2f * negativeTraitEffetcs);
          textFormatter.AddSpecialServices(-2f * negativeTraitEffetcs);
          textFormatter.AddFiveFactionPowerNum(gameState, -0.5f * negativeTraitEffetcs, Factions.SocialPatriot, Factions.NeoTrotskyist, Factions.NeoStalinist, Factions.Conservative, Factions.Moderate);
          break;
        case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
          textFormatter.AddCountryRelations(gameState, num2, Countries.USA, change_name: true);
          textFormatter.AddCountryZoneRelations(num2);
          textFormatter.AddSelfFulfillment(0.5f * num2);
          textFormatter.AddLiberalizationLevel((float) (2.0 * (flag ? 0.33000001311302185 : 1.0)));
          textFormatter.AddUnityLevel((float) (-2.0 * (flag ? 0.33000001311302185 : 1.0)));
          textFormatter.AddSpecialServices((float) (-2.0 * (flag ? 0.33000001311302185 : 1.0)));
          textFormatter.AddFiveFactionPowerNum(gameState, -0.5f * negativeTraitEffetcs, Factions.SocialPatriot, Factions.NeoTrotskyist, Factions.NeoStalinist, Factions.Conservative, Factions.Moderate);
          break;
        case PoliticPosition.ForeignSecretary:
        case PoliticPosition.GRU:
          textFormatter.AddCountryRelations(gameState, num2, Countries.USA, change_name: true);
          textFormatter.AddCountryZoneRelations(num2);
          textFormatter.AddArmyLoyalty(1f * num2);
          textFormatter.AddWarheadsQuantity(-1f * negativeTraitEffetcs);
          textFormatter.AddCountryLiberalization(gameState, 2f * negativeTraitEffetcs, Countries.USSR, true);
          textFormatter.AddMilitaryStaffLoyalty(-2f * negativeTraitEffetcs);
          textFormatter.AddCombatability(-2f * negativeTraitEffetcs);
          break;
        case PoliticPosition.MinisterOfFinance:
        case PoliticPosition.MinisterOfAgriculture:
        case PoliticPosition.MinisterOfIndustry:
          textFormatter.AddText($"{LanguageManager.inst["statistic_values_names", "AgroEffectiveness"]}: {(ValueType) (float) (num1 > 0 ? (double) num1 * (double) num2 : 0.0)} {LanguageManager.inst["conditions", "Adds8"]}", num1 >= 0 ? "#006400" : "#FF0000");
          textFormatter.AddText($"{LanguageManager.inst["statistic_values_names", "LightIndustryEffectiveness"]}: {(ValueType) (float) (num1 > 0 ? (double) num1 * (double) num2 : 0.0)} {LanguageManager.inst["conditions", "Adds8"]}", num1 >= 0 ? "#006400" : "#FF0000");
          textFormatter.AddText($"{LanguageManager.inst["statistic_values_names", "HeavyIndustryEffectiveness"]}: {(ValueType) (float) (num1 > 0 ? (double) num1 * (double) num2 : 0.0)} {LanguageManager.inst["conditions", "Adds8"]}", num1 >= 0 ? "#006400" : "#FF0000");
          textFormatter.AddLuxuryGoodsLevel(num2);
          textFormatter.AddFirstNeedsGoods(num2);
          textFormatter.AddCompetitivenessLevel(-1f * negativeTraitEffetcs);
          textFormatter.AddExport(-1f * negativeTraitEffetcs);
          break;
        case PoliticPosition.ChairmanOfTheKGB:
          textFormatter.AddCountryRelations(gameState, num2, Countries.USA, change_name: true);
          textFormatter.AddIntelligentsiaLoyalty(1f * num2);
          textFormatter.AddRadicalsPower(1f * negativeTraitEffetcs);
          textFormatter.AddFreedomLevel(2f * negativeTraitEffetcs);
          textFormatter.AddLiberalizationLevel(2f * negativeTraitEffetcs);
          textFormatter.AddSpecialServices(-2f * negativeTraitEffetcs);
          break;
        case PoliticPosition.MinisterOfEducation:
          textFormatter.AddEducationAccess(1f * num2);
          textFormatter.AddIntelligentsiaLoyalty(1f * num2);
          textFormatter.AddRadicalsPower(2f * negativeTraitEffetcs);
          textFormatter.AddEducation(-3f * negativeTraitEffetcs);
          textFormatter.AddLiberalizationLevel(3f * negativeTraitEffetcs);
          textFormatter.AddFactionPoliticalPower(gameState, Factions.LiberalDemocracy, 0.5f * num2);
          break;
        case PoliticPosition.MinisterForYouthAffairs:
          textFormatter.AddIntelligentsiaLoyalty(1f * num2);
          textFormatter.AddSpiritualContentment(0.5f * num2);
          textFormatter.AddFreedomLevel(2f * negativeTraitEffetcs);
          textFormatter.AddLiberalizationLevel(3f * negativeTraitEffetcs);
          textFormatter.AddUnityLevel(-2f * negativeTraitEffetcs);
          break;
        case PoliticPosition.MinisterOfInternalAffairs:
          textFormatter.AddIntelligentsiaLoyalty(0.5f * num2);
          textFormatter.AddTwoFactionLoyalNum(gameState, 0.5f * num2, Factions.Reformist, Factions.NationalLiberal);
          textFormatter.AddRadicalsPower(-0.5f * negativeTraitEffetcs);
          textFormatter.AddLiberalizationLevel(1f * negativeTraitEffetcs);
          textFormatter.AddFiveFactionLoyalNum(gameState, -1f * negativeTraitEffetcs, Factions.SocialPatriot, Factions.NeoTrotskyist, Factions.NeoStalinist, Factions.Conservative, Factions.Moderate);
          break;
        case PoliticPosition.MinisterOfDefense:
          textFormatter.AddCountryRelations(gameState, num2, Countries.USA, change_name: true);
          textFormatter.AddCountryRelations(gameState, num2, Countries.China, change_name: true);
          textFormatter.AddCountryZoneRelations(num2);
          textFormatter.AddArmyLoyalty(1f * num2);
          textFormatter.AddIntelligentsiaLoyalty(0.5f * num2);
          textFormatter.AddCountryLiberalizationAlliance(gameState, 5f * negativeTraitEffetcs, econtype: Country.EconomyAllianceType.COMECON);
          textFormatter.AddMilitaryStaffLoyalty(-1f * negativeTraitEffetcs);
          break;
      }
    }
    return textFormatter.Finalize();
  }
}

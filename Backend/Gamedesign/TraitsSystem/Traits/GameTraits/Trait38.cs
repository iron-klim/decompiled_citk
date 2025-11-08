using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.TraitsSystem.Traits.GameTraits;

[Backend.Gamedesign.TraitsSystem.Trait(Backend.Gamedesign.Traits.Intelligent)]
public class Trait38 : AbstractTrait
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
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    float negativeTraitEffetcs = MinisterUtils.GetMultiplyOfNegativeTraitEffetcs();
    float multiplierCharacteristics = MinisterUtils.GetMultiplierCharacteristics(gameState, gameState.characters[character].charLevel[CharacterInfo.PoliticCharacteristic.Thrift], gameState.characters[character].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue], gameState.characters[character].charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy], (PoliticPosition) ((int) gameState.politicPositions[character] ?? 10));
    bool flag = gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Top;
    float num = (float) gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.economyAlliance == Country.EconomyAllianceType.COMECON)).Count<KeyValuePair<Countries, Country>>();
    PoliticPosition? politicPosition = gameState.politicPositions[character];
    if (!politicPosition.HasValue)
      return;
    switch (politicPosition.GetValueOrDefault())
    {
      case PoliticPosition.SecondSecretary:
      case PoliticPosition.ChairmanOfTheSupremeCouncil:
      case PoliticPosition.President:
        gameState.IntelligentsiaLoyalty += multiplierCharacteristics;
        gameState.SpiritualContentment += multiplierCharacteristics;
        gameState.RadicalsPower -= multiplierCharacteristics;
        gameState.LiberalizationLevel += 2f * negativeTraitEffetcs;
        gameState.ArmyQuantityLevel -= 2f * negativeTraitEffetcs;
        gameState.WarheadsQuantity -= 2f * negativeTraitEffetcs;
        gameState.PoliticalPower -= 40f * negativeTraitEffetcs;
        break;
      case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
        gameState.IntelligentsiaLoyalty += multiplierCharacteristics;
        gameState.SpiritualContentment += multiplierCharacteristics;
        gameState.RadicalsPower -= multiplierCharacteristics;
        gameState.LiberalizationLevel += (float) (2.0 * (flag ? 0.33000001311302185 : 1.0));
        gameState.ArmyQuantityLevel -= (float) (2.0 * (flag ? 0.33000001311302185 : 1.0));
        gameState.WarheadsQuantity -= (float) (2.0 * (flag ? 0.33000001311302185 : 1.0));
        gameState.PoliticalPower -= 20f * negativeTraitEffetcs;
        break;
      case PoliticPosition.ForeignSecretary:
      case PoliticPosition.GRU:
        if (gameState.countries[gameState.playerCountry].economyAlliance < Country.EconomyAllianceType.Trade)
        {
          gameState.countries[Countries.France].RelationshipWithPlayer += num * (0.1f * multiplierCharacteristics);
          gameState.countries[Countries.China].RelationshipWithPlayer += num * (0.1f * multiplierCharacteristics);
        }
        CountryUtils.ChangeLiberalizationVector(gameState, negativeTraitEffetcs);
        break;
      case PoliticPosition.MinisterOfFinance:
      case PoliticPosition.MinisterOfAgriculture:
      case PoliticPosition.MinisterOfIndustry:
        gameState.LuxuryGoodsLevel += multiplierCharacteristics;
        gameState.FirstNeedsGoods += multiplierCharacteristics;
        gameState.Export -= 2f * negativeTraitEffetcs;
        gameState.ArmyIndustryEffectiveness -= 2f * negativeTraitEffetcs;
        gameState.CompetitivenessLevel -= 1f * negativeTraitEffetcs;
        break;
      case PoliticPosition.ChairmanOfTheKGB:
        gameState.SpiritualContentment += multiplierCharacteristics;
        gameState.LuxuryGoodsLevel += multiplierCharacteristics;
        gameState.IntelligentsiaLoyalty += multiplierCharacteristics;
        gameState.LiberalizationLevel += 2f * negativeTraitEffetcs;
        gameState.SpecialServicesLoyalty -= 5f * negativeTraitEffetcs;
        gameState.SpecialServices -= 2f * negativeTraitEffetcs;
        break;
      case PoliticPosition.MinisterOfEducation:
        gameState.SpiritualContentment += multiplierCharacteristics;
        gameState.RadicalsPower -= multiplierCharacteristics;
        gameState.LiberalizationLevel += 2f * negativeTraitEffetcs;
        gameState.PoliticalPower -= 25f * negativeTraitEffetcs;
        break;
      case PoliticPosition.MinisterForYouthAffairs:
        gameState.SpiritualContentment += multiplierCharacteristics;
        gameState.LiberalizationLevel += 2f * negativeTraitEffetcs;
        gameState.RadicalsPower += 1f * negativeTraitEffetcs;
        gameState.PoliticalPower -= 15f * negativeTraitEffetcs;
        break;
      case PoliticPosition.MinisterOfInternalAffairs:
        gameState.PoliticalPower += 15f * negativeTraitEffetcs;
        gameState.SpiritualContentment += multiplierCharacteristics;
        gameState.LiberalizationLevel += 2f * negativeTraitEffetcs;
        gameState.RadicalsPower += 1f * negativeTraitEffetcs;
        break;
      case PoliticPosition.MinisterOfDefense:
        gameState.IntelligentsiaLoyalty += multiplierCharacteristics;
        gameState.ArmyLoyalty += multiplierCharacteristics;
        gameState.RadicalsPower -= multiplierCharacteristics;
        gameState.ArmyIndustryEffectiveness -= 2f * negativeTraitEffetcs;
        gameState.LiberalizationLevel += 2f * negativeTraitEffetcs;
        gameState.ArmyQuantityLevel -= 1f * negativeTraitEffetcs;
        gameState.PoliticalPower -= 25f * negativeTraitEffetcs;
        break;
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
    float negativeTraitEffetcs = MinisterUtils.GetMultiplyOfNegativeTraitEffetcs();
    float num1 = !position.HasValue ? 0.0f : MinisterUtils.GetMultiplierCharacteristics(gameState, thift, intrigue, diplomacy, position.Value);
    bool flag = gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Top;
    float num2 = (float) gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.economyAlliance == Country.EconomyAllianceType.COMECON)).Count<KeyValuePair<Countries, Country>>();
    if (position.HasValue)
    {
      switch (position.GetValueOrDefault())
      {
        case PoliticPosition.SecondSecretary:
        case PoliticPosition.ChairmanOfTheSupremeCouncil:
        case PoliticPosition.President:
          textFormatter.AddIntelligentsiaLoyalty(num1);
          textFormatter.AddSpiritualContentment(num1);
          textFormatter.AddRadicalsPower(-num1);
          textFormatter.AddLiberalizationLevel(2f * negativeTraitEffetcs);
          textFormatter.AddArmyQuantityLevel(-2f * negativeTraitEffetcs);
          textFormatter.AddWarheadsQuantity(-2f * negativeTraitEffetcs);
          textFormatter.AddPoliticalPower(-40f * negativeTraitEffetcs);
          break;
        case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
          textFormatter.AddIntelligentsiaLoyalty(num1);
          textFormatter.AddSpiritualContentment(num1);
          textFormatter.AddRadicalsPower(-num1);
          textFormatter.AddLiberalizationLevel((float) (2.0 * (flag ? 0.33000001311302185 : 1.0)));
          textFormatter.AddArmyQuantityLevel((float) (-2.0 * (flag ? 0.33000001311302185 : 1.0)));
          textFormatter.AddWarheadsQuantity((float) (-2.0 * (flag ? 0.33000001311302185 : 1.0)));
          textFormatter.AddPoliticalPower(-20f * negativeTraitEffetcs);
          break;
        case PoliticPosition.ForeignSecretary:
        case PoliticPosition.GRU:
          if (gameState.countries[gameState.playerCountry].economyAlliance < Country.EconomyAllianceType.Trade)
          {
            textFormatter.AddText($"{LanguageManager.inst["conditions", "RelationsCountry"]} {CountryUtils.GetCountryName(gameState, Countries.France)}: +{(ValueType) (float) ((double) num2 * (0.10000000149011612 * (double) num1)):+0.###;-0.###}% (+{(ValueType) (float) (0.10000000149011612 * (double) num1):+0.###;-0.###}%/{LanguageManager.inst["conditions", "Adds13"]} {CountryUtils.GetEconomicAllianceName(gameState, gameState.countries[gameState.playerCountry].economyAlliance)})", "#006400");
            textFormatter.AddText($"{LanguageManager.inst["conditions", "RelationsCountry"]} {CountryUtils.GetCountryName(gameState, Countries.China)}: +{(ValueType) (float) ((double) num2 * (0.10000000149011612 * (double) num1)):+0.###;-0.###}% (+{(ValueType) (float) (0.10000000149011612 * (double) num1):+0.###;-0.###}%/{LanguageManager.inst["conditions", "Adds13"]} {CountryUtils.GetEconomicAllianceName(gameState, gameState.countries[gameState.playerCountry].economyAlliance)})", "#006400");
          }
          textFormatter.AddCountryLiberalization(gameState, negativeTraitEffetcs, Countries.USSR, true);
          break;
        case PoliticPosition.MinisterOfFinance:
        case PoliticPosition.MinisterOfAgriculture:
        case PoliticPosition.MinisterOfIndustry:
          textFormatter.AddLuxuryGoodsLevel(num1);
          textFormatter.AddFirstNeedsGoods(num1);
          textFormatter.AddExport(-2f * negativeTraitEffetcs);
          textFormatter.AddArmyIndustryEffectiveness(-2f * negativeTraitEffetcs);
          textFormatter.AddCompetitivenessLevel(-1f * negativeTraitEffetcs);
          break;
        case PoliticPosition.ChairmanOfTheKGB:
          textFormatter.AddSpiritualContentment(num1);
          textFormatter.AddLuxuryGoodsLevel(num1);
          textFormatter.AddIntelligentsiaLoyalty(num1);
          textFormatter.AddLiberalizationLevel(2f * negativeTraitEffetcs);
          textFormatter.AddSpecialServicesLoyalty(-5f * negativeTraitEffetcs);
          textFormatter.AddSpecialServices(-2f * negativeTraitEffetcs);
          break;
        case PoliticPosition.MinisterOfEducation:
          textFormatter.AddSpiritualContentment(num1);
          textFormatter.AddRadicalsPower(-num1);
          textFormatter.AddLiberalizationLevel(2f * negativeTraitEffetcs);
          textFormatter.AddPoliticalPower(-25f * negativeTraitEffetcs);
          break;
        case PoliticPosition.MinisterForYouthAffairs:
          textFormatter.AddSpiritualContentment(num1);
          textFormatter.AddLiberalizationLevel(2f * negativeTraitEffetcs);
          textFormatter.AddRadicalsPower(1f * negativeTraitEffetcs);
          textFormatter.AddPoliticalPower(-15f * negativeTraitEffetcs);
          break;
        case PoliticPosition.MinisterOfInternalAffairs:
          textFormatter.AddPoliticalPower(15f * negativeTraitEffetcs);
          textFormatter.AddSpiritualContentment(num1);
          textFormatter.AddLiberalizationLevel(2f * negativeTraitEffetcs);
          textFormatter.AddRadicalsPower(1f * negativeTraitEffetcs);
          break;
        case PoliticPosition.MinisterOfDefense:
          textFormatter.AddIntelligentsiaLoyalty(num1);
          textFormatter.AddArmyLoyalty(num1);
          textFormatter.AddRadicalsPower(-num1);
          textFormatter.AddArmyIndustryEffectiveness(-2f * negativeTraitEffetcs);
          textFormatter.AddLiberalizationLevel(2f * negativeTraitEffetcs);
          textFormatter.AddArmyQuantityLevel(-1f * negativeTraitEffetcs);
          textFormatter.AddPoliticalPower(-25f * negativeTraitEffetcs);
          break;
      }
    }
    textFormatter.AddText(LanguageManager.inst["icon_desc", "icon62"], "#FF0000");
    return textFormatter.Finalize();
  }
}

using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(7)]
public class DiplomacyButton7 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    HashSet<Country.ZoneType> zoneTypeSet = new HashSet<Country.ZoneType>()
    {
      Country.ZoneType.Oceania,
      Country.ZoneType.SouthEastAsia,
      Country.ZoneType.OtherAsia,
      Country.ZoneType.WestEurope,
      Country.ZoneType.EastEurope
    };
    if (country == gameState.playerCountry)
      return false;
    if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
      return true;
    return string.IsNullOrEmpty(CountryUtils.GetStringEnemiesAlliances(gameState)) && zoneTypeSet.Contains(country1.zoneType);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    gameState.PoliticalPower -= 50f;
    gameState.Reserve -= 25;
    gameState.SpecialServices -= 15f;
    country1.puppetType = Country.PuppetType.PuppetOtherState;
    country1.governmentType = gameState.countries[gameState.playerCountry].governmentType;
    country1.rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(country1.governmentType.Value);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    (Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3) = EventUtils.CreateButtonEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateButtonCondition(gameState, country, first, second, third);
    this.CreateButtonDescription(gameState, country, textFormatter1, textFormatter2, textFormatter3);
    return new DiplomacyButtonDrawInfo()
    {
      buttonName = EventUtils.GetButtonName(gameState, this.Id, country, this.ButtonType),
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic,
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      conditionsText = EventUtils.GenerateConditions(first, second, third),
      buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3)
    };
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[gameState.playerCountry];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    bool flag1 = country1.economyAlliance == country2.economyAlliance && country2.economyAlliance != Country.EconomyAllianceType.None || country1.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON && country2.economyAlliance == Country.EconomyAllianceType.COMECON;
    bool flag2 = country1.militaryAlliance == country2.militaryAlliance && country2.militaryAlliance != Country.MilitaryAllianceType.None || (country1.militaryAlliance == Country.MilitaryAllianceType.NATO || country1.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO) && (country2.militaryAlliance == Country.MilitaryAllianceType.NATO || country2.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO);
    conditionFormatter1.AddCheckUnderOurInfl(gameState, country);
    conditionFormatter1.AddCountryPuppetCondition(gameState, country, gameState.playerCountry, Country.PuppetType.UnderInfluence);
    conditionFormatter1.AddCondition(LanguageManager.inst["buttons_desc", "button45var1"], flag1 | flag2);
    switch (country1.zoneType)
    {
      case Country.ZoneType.WestEurope:
      case Country.ZoneType.EastEurope:
        conditionFormatter1.AddSovietMilitaryBaseCondition(gameState, country, true);
        break;
    }
    conditionFormatter1.AddRelationsWithCountryCondition(gameState, country, 95f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
      conditionFormatter1.AddLiberalizationVectorCondition(gameState, country, 0.0f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal);
    else
      conditionFormatter1.AddDiplomacyVectorCondition(gameState, country, 95f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 0, true, true).CheckDoctrine(gameState, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Top, 0, true, true).AddKGBLoyalCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddChangePuppetType(gameState, country, gameState.playerCountry, Country.PuppetType.PuppetOtherState);
    textFormatter1.AddCountryIdeology(gameState, country, gameState.countries[gameState.playerCountry].governmentType.Value).AddSpecialServices(-15f).AddReserveAction(-25f).AddPoliticalPower(-50f);
  }
}

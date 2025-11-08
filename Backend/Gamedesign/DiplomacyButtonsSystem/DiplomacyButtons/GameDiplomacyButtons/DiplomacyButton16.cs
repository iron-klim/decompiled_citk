using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(16 /*0x10*/)]
public class DiplomacyButton16 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country != gameState.playerCountry && CountryUtils.ShouldLibVectorBeDisplayed(gameState, country);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[country];
    bool flag = country2.puppetType != Country.PuppetType.PuppetOtherState;
    gameState.Reserve += flag ? -25 : -5;
    gameState.SpecialServices += flag ? -25f : -5f;
    gameState.PoliticalPower -= (float) this.GetPoliticalPowerCondition(gameState);
    country1.governmentType = gameState.countries[gameState.playerCountry].governmentType;
    country1.rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(gameState.countries[gameState.playerCountry].governmentType.Value);
    if (country2.puppetType != Country.PuppetType.UnderInfluence && country2.puppetType != Country.PuppetType.PuppetOtherState)
    {
      country2.puppetType = Country.PuppetType.UnderInfluence;
      country2.puppetOf = new Countries?(gameState.playerCountry);
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Key != gameState.playerCountry && CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))))
      keyValuePair.Value.LiberalizationVector += 20f;
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    (Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3) = EventUtils.CreateButtonEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateButtonCondition(gameState, country, first, second, third);
    this.CreateButtonDescription(gameState, country, textFormatter1, textFormatter2, textFormatter3);
    return new DiplomacyButtonDrawInfo()
    {
      buttonName = EventUtils.GetButtonName(gameState, this.Id, country, Backend.Gamedesign.DiplomacyButtonType.OneTimeButton),
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Military,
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
    bool flag1 = country1.puppetType != Country.PuppetType.PuppetOtherState;
    bool flag2 = country1.economyAlliance == country2.economyAlliance && country2.economyAlliance != Country.EconomyAllianceType.None || country1.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON && country2.economyAlliance == Country.EconomyAllianceType.COMECON;
    bool flag3 = country1.militaryAlliance == country2.militaryAlliance && country2.militaryAlliance != Country.MilitaryAllianceType.None || (country1.militaryAlliance == Country.MilitaryAllianceType.NATO || country1.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO) && (country2.militaryAlliance == Country.MilitaryAllianceType.NATO || country2.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    if (gameState.doctrines[DoctrineType.COMECON].branch != AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.COMECON].number != 2)
      conditionFormatter2.AddCheckUnderOurInfl(gameState, country);
    conditionFormatter2.AddEconomyAllianceCondition(gameState, country, true, Country.EconomyAllianceType.COMECON);
    conditionFormatter1.AddCondition(LanguageManager.inst["buttons_desc", "button45var1"], flag2 | flag3);
    conditionFormatter1.AddGovernmentTypeCondition(gameState, country, gameState.countries[gameState.playerCountry].governmentType.Value, false);
    conditionFormatter1.AddRelationsWithCountryCondition(gameState, country, (float) this.GetRelationsCondition(gameState), Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 0, true).CheckDoctrine(gameState, DoctrineType.COMECON, AbstractDoctrine.DoctrineBranchType.Top, 0, true).AddPoliticalPowerCondition(gameState, this.GetPoliticalPowerCondition(gameState), Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBLoyalCondition(gameState, flag1 ? 75f : 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, flag1 ? 75f : 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState, flag1 ? 25 : 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[gameState.playerCountry];
    bool flag = country1.puppetType != Country.PuppetType.PuppetOtherState;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddCountryIdeology(gameState, country, gameState.countries[gameState.playerCountry].governmentType.Value).AddSpecialServices(flag ? -25f : -5f).AddReserveAction(flag ? -25f : -5f).AddPoliticalPower((float) -this.GetPoliticalPowerCondition(gameState));
    textFormatter1.AddCountryLiberalization(gameState, 20f, Countries.USSR, true);
    if (country1.puppetType == Country.PuppetType.UnderInfluence || country1.puppetType == Country.PuppetType.PuppetOtherState)
      return;
    textFormatter1.AddChangePuppetType(gameState, country, gameState.playerCountry, Country.PuppetType.UnderInfluence, change_name2: true);
  }

  private int GetRelationsCondition(GameState gameState)
  {
    DoctrineState doctrine = gameState.doctrines[DoctrineType.COMECON];
    if (doctrine.branch != AbstractDoctrine.DoctrineBranchType.Top)
      return 100;
    int relationsCondition;
    switch (doctrine.number)
    {
      case 1:
        relationsCondition = 85;
        break;
      case 2:
        relationsCondition = 70;
        break;
      default:
        relationsCondition = 100;
        break;
    }
    return relationsCondition;
  }

  private int GetLiberalizationLevel(GameState gameState)
  {
    DoctrineState doctrine = gameState.doctrines[DoctrineType.COMECON];
    if (doctrine.branch != AbstractDoctrine.DoctrineBranchType.Top)
      return 100;
    int liberalizationLevel;
    switch (doctrine.number)
    {
      case 1:
        liberalizationLevel = 15;
        break;
      case 2:
        liberalizationLevel = 30;
        break;
      default:
        liberalizationLevel = 0;
        break;
    }
    return liberalizationLevel;
  }

  private int GetPoliticalPowerCondition(GameState gameState)
  {
    DoctrineState doctrine = gameState.doctrines[DoctrineType.COMECON];
    if (doctrine.branch != AbstractDoctrine.DoctrineBranchType.Top)
      return 100;
    int politicalPowerCondition;
    switch (doctrine.number)
    {
      case 1:
        politicalPowerCondition = 75;
        break;
      case 2:
        politicalPowerCondition = 50;
        break;
      default:
        politicalPowerCondition = 100;
        break;
    }
    return politicalPowerCondition;
  }
}

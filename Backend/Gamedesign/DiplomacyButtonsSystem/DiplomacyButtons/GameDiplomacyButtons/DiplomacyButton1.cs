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

[DiplomacyButton(1)]
public class DiplomacyButton1 : AbstractDiplomacyButton
{
  public override int Order => 0;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[Countries.USSR];
    Country country2 = gameState.countries[country];
    Country country3 = gameState.countries[gameState.playerCountry];
    HashSet<Countries> countriesSet = new HashSet<Countries>()
    {
      Countries.BurkinaFaso,
      Countries.Algeria,
      Countries.Angola,
      Countries.Ethiopia,
      Countries.Somali,
      Countries.Libia
    };
    return country2.militaryAlliance != Country.MilitaryAllianceType.WarsawPact && country1.militaryAlliance == Country.MilitaryAllianceType.WarsawPact && country != gameState.playerCountry && country2.puppetType > Country.PuppetType.EqualState && (country2.zoneType < Country.ZoneType.Africa || countriesSet.Contains(country)) && country3.militaryAlliance == Country.MilitaryAllianceType.WarsawPact;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    country1.ForeignPolicyVector += 5f;
    country1.LiberalizationVector = 0.0f;
    country1.militaryAlliance = Country.MilitaryAllianceType.WarsawPact;
    gameState.Reserve -= 25;
    gameState.PoliticalPower -= 100f;
    gameState.Combatability -= 5f;
    if (gameState.countries[Countries.China].activeInGame && gameState.countries[country].economyAlliance != Country.EconomyAllianceType.COMECON)
      gameState.countries[Countries.China].RelationshipWithPlayer -= 10f;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame)
        return false;
      return c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO || c.Value.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO;
    })))
      keyValuePair.Value.RelationshipWithPlayer -= 10f;
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    (Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3) = EventUtils.CreateButtonEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateButtonCondition(gameState, country, first, second, third);
    this.CreateButtonDescription(gameState, country, textFormatter1, textFormatter2, textFormatter3);
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    DiplomacyButtonDrawInfo diplomacyButtonDrawInfo = buttonDrawInfo;
    GameState gameState1 = gameState;
    int id = this.Id;
    int country1 = (int) country;
    int buttonType = (int) this.ButtonType;
    string str = string.Format(LanguageManager.inst["buttons_names", $"button{this.Id}"], (object) CountryUtils.GetMilitaryAllianceName(gameState, Country.MilitaryAllianceType.WarsawPact));
    bool? IsButtonActive = new bool?();
    string unusialText = str;
    string buttonName = EventUtils.GetButtonName(gameState1, id, (Countries) country1, (Backend.Gamedesign.DiplomacyButtonType) buttonType, IsButtonActive, unusialText: unusialText, unusualName: true);
    diplomacyButtonDrawInfo.buttonName = buttonName;
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Military;
    buttonDrawInfo.conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
    buttonDrawInfo.isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
    buttonDrawInfo.conditionsText = EventUtils.GenerateConditions(first, second, third);
    buttonDrawInfo.buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3);
    return buttonDrawInfo;
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    conditionFormatter1.AddCheckUnderOurInfl(gameState, country);
    conditionFormatter1.IsCountryHasWar(gameState, country);
    if (gameState.countries[country].militaryAlliance == Country.MilitaryAllianceType.OfficialNeutrality)
      conditionFormatter1.AddMilitaryAllianceCondition(gameState, country, false, Country.MilitaryAllianceType.OfficialNeutrality);
    else
      conditionFormatter1.AddMilitaryAllianceCondition(gameState, country, false);
    conditionFormatter1.AddEconomyAllianceCondition(gameState, country, true, Country.EconomyAllianceType.COMECON);
    conditionFormatter1.AddReserveCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCombatabilityCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddAllMilitaryAllianceRelationsCondition(gameState, this.GetNeededRelByDoctrines(gameState), Country.MilitaryAllianceType.WarsawPact);
    if (!CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
      conditionFormatter1.AddDiplomacyVectorCondition(gameState, country, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    else
      conditionFormatter1.AddLiberalizationVectorCondition(gameState, country, 5f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
    this.AddCountrySpecificConditionsWarsawPact(gameState, country, conditionFormatter1);
  }

  private void AddCountrySpecificConditionsWarsawPact(
    GameState gameState,
    Countries country,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter usl)
  {
    if (!new HashSet<Countries>()
    {
      Countries.BurkinaFaso,
      Countries.Algeria,
      Countries.Angola,
      Countries.Ethiopia,
      Countries.Somali
    }.Contains(country) || gameState.countries[country].isCoupAvailable)
      return;
    switch (country)
    {
      case Countries.Ethiopia:
        usl.AddCheckEndedWar(gameState, Wars.EthiopianWar);
        break;
      case Countries.Somali:
        usl.AddCheckEndedWar(gameState, Wars.SomaliWar);
        break;
      case Countries.Algeria:
        usl.AddCheckEndedWar(gameState, Wars.AlgerianWar);
        break;
      case Countries.BurkinaFaso:
        usl.AddCheckDateCondition(gameState, 1, 1988, true);
        break;
      case Countries.Angola:
        usl.AddCheckEndedWar(gameState, Wars.AngolanWar);
        break;
    }
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddCountryMilitaryAlliance(true, gameState, country, Country.MilitaryAllianceType.WarsawPact);
    textFormatter1.AddDiplomacyVector(gameState, country, 5f);
    textFormatter1.AddReserveAction(-25f);
    textFormatter1.AddPoliticalPower(-100f);
    textFormatter1.AddCombatability(-5f);
    textFormatter1.AddCountryMilitaryAllianceRels(gameState, -10f, Country.MilitaryAllianceType.NATO);
    textFormatter1.AddCountryMilitaryAllianceRels(gameState, -10f, Country.MilitaryAllianceType.PartnershipNATO);
    if (gameState.countries[Countries.China].activeInGame && gameState.countries[country].economyAlliance != Country.EconomyAllianceType.COMECON)
      textFormatter1.AddCountryRelations(gameState, -10f, Countries.China, change_name: true);
    this.AddMilitaryAllianceEffects(gameState, country, textFormatter2);
  }

  private void AddMilitaryAllianceEffects(
    GameState gameState,
    Countries country,
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter opis)
  {
    if (gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.WarsawPact)
      return;
    (float rel, float lib) = this.GetRelationsAndLiberalization(gameState);
    if ((double) lib < 0.0)
    {
      opis.AddCountryLiberalization(gameState, lib, country, change_name: true);
      opis.AddCountryRelations(gameState, rel, country, change_name: true);
    }
    else
    {
      opis.AddCountryRelations(gameState, rel, country, change_name: true);
      opis.AddCountryLiberalization(gameState, lib, country, change_name: true);
    }
  }

  private int GetNeededRelByDoctrines(GameState gameState)
  {
    DoctrineState doctrine = gameState.doctrines[DoctrineType.COMECON];
    AbstractDoctrine.DoctrineBranchType branch = doctrine.branch;
    int number = doctrine.number;
    int neededRelByDoctrines;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          neededRelByDoctrines = 70;
          break;
        }
        goto default;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            neededRelByDoctrines = 60;
            break;
          case 1:
            neededRelByDoctrines = 50;
            break;
          case 2:
            neededRelByDoctrines = 40;
            break;
          default:
            goto label_10;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            neededRelByDoctrines = 80 /*0x50*/;
            break;
          case 1:
            neededRelByDoctrines = 90;
            break;
          default:
            goto label_10;
        }
        break;
      default:
label_10:
        neededRelByDoctrines = 75;
        break;
    }
    return neededRelByDoctrines;
  }

  private (float rel, float lib) GetRelationsAndLiberalization(GameState gameState)
  {
    DoctrineState doctrine = gameState.doctrines[DoctrineType.COMECON];
    AbstractDoctrine.DoctrineBranchType branch = doctrine.branch;
    int number = doctrine.number;
    (float, float) andLiberalization;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          andLiberalization = (-0.2f, 0.2f);
          break;
        }
        goto default;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            andLiberalization = (-0.2f, -0.2f);
            break;
          case 1:
            andLiberalization = (-0.4f, -0.4f);
            break;
          case 2:
            andLiberalization = (-0.6f, -0.6f);
            break;
          default:
            goto label_10;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            andLiberalization = (-0.4f, 0.4f);
            break;
          case 1:
            andLiberalization = (-0.6f, 0.6f);
            break;
          default:
            goto label_10;
        }
        break;
      default:
label_10:
        andLiberalization = (0.0f, 0.0f);
        break;
    }
    return andLiberalization;
  }
}

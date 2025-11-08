using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.WarButtonsSystem;
using Backend.Managers;
using System;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(60)]
public class DiplomacyButton60 : AbstractDiplomacyButton
{
  private const int POLITPOWER = -100;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.China;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    if (this.IsButtonActive(gameState, country))
    {
      this.DeactivateButton(gameState, country);
    }
    else
    {
      gameState.PoliticalPower += -100f;
      Wars key1 = Wars.AfganWar;
      int num = 5;
      if (gameState.currentWars.ContainsKey(key1))
      {
        DateTime date = gameState.date;
        WarButtonsTypes key2 = WarButtonsTypes.IntroduceTroops;
        gameState.currentWars[Wars.AfganWar].activateButtons.Remove(key2);
        if (key2 == WarButtonsTypes.IntroduceTroops)
        {
          if (gameState.countries[gameState.currentWars[key1].secondSideMapCountry].hasBase == Country.BasesType.Soviet && gameState.playerCountry == Countries.USSR)
            gameState.countries[gameState.currentWars[key1].secondSideMapCountry].hasBase = Country.BasesType.None;
          if (gameState.countries[gameState.currentWars[key1].firstSideMapCountry].hasBase == Country.BasesType.Soviet && gameState.playerCountry == Countries.USSR)
            gameState.countries[gameState.currentWars[key1].firstSideMapCountry].hasBase = Country.BasesType.None;
        }
        if (gameState.currentWars[key1].dateEndButtons.ContainsKey(key2))
          gameState.currentWars[key1].dateEndButtons[key2] = gameState.currentWars[key1].dateEndButtons[key2].AddYears(num);
        else
          gameState.currentWars[key1].dateEndButtons.Add(key2, date.AddYears(num));
      }
      this.ActivateButton(gameState, country);
    }
    base.DoButton(gameState, country);
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    if (country1.activeInGame && (double) country1.RelationshipWithPlayer >= (double) this.GetRelationToLeave(gameState))
      return;
    Countries? puppetOf = country1.puppetOf;
    Countries playerCountry = gameState.playerCountry;
    if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
      return;
    if (country1.militaryAlliance == Country.MilitaryAllianceType.WarsawPact)
      country1.militaryAlliance = Country.MilitaryAllianceType.None;
    else if (country1.economyAlliance == Country.EconomyAllianceType.COMECON || country1.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON)
      country1.economyAlliance = Country.EconomyAllianceType.None;
    this.DeactivateButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    (Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3) = EventUtils.CreateButtonEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateButtonCondition(gameState, country, first, second, third);
    this.CreateButtonDescription(gameState, country, textFormatter1, textFormatter2, textFormatter3);
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    buttonDrawInfo.buttonName = EventUtils.GetButtonName(gameState, this.Id, country, this.ButtonType, new bool?(this.IsButtonActive(gameState, country)), unusialText: $"button{this.Id}");
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic;
    DiplomacyButtonDrawInfo diplomacyButtonDrawInfo1 = buttonDrawInfo;
    int num1;
    if (this.IsButtonActive(gameState, country))
      num1 = 0;
    else
      num1 = EventUtils.CheckConditions(first, second, third) ? 1 : 0;
    diplomacyButtonDrawInfo1.conditionsMet = num1 != 0;
    DiplomacyButtonDrawInfo diplomacyButtonDrawInfo2 = buttonDrawInfo;
    int num2;
    if (this.IsButtonActive(gameState, country))
      num2 = 0;
    else
      num2 = EventUtils.CheckConditions(first, second, third) ? 1 : 0;
    diplomacyButtonDrawInfo2.isActive = num2 != 0;
    buttonDrawInfo.conditionsText = EventUtils.GenerateConditions(first, second, third);
    buttonDrawInfo.buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3, this.IsButtonActive(gameState, country));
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
    conditionFormatter1.AddPoliticalPowerCondition(gameState, Math.Abs(-100), Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddRelationsWithCountryCondition(gameState, country, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (!gameState.endedWars.ContainsKey(Wars.ChineseWar))
    {
      if (gameState.countries[Countries.Mongolia].puppetType > Country.PuppetType.EqualState)
        conditionFormatter1.AddSovietMilitaryBaseCondition(gameState, Countries.Mongolia, false);
      Countries? puppetOf = gameState.countries[Countries.Kampuchia].puppetOf;
      Countries countries = Countries.Vietnam;
      if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
        conditionFormatter1.AddCheckUnderInfl(gameState, Countries.Kampuchia, Countries.Vietnam, false);
      else
        conditionFormatter1.AddCheckUnderInfl(gameState, Countries.Kampuchia, Countries.USSR, false);
      WarInfo warInfo;
      conditionFormatter1.AddCondition(LanguageManager.inst["modif_desc", "modif15var2"], !gameState.currentWars.ContainsKey(Wars.AfganWar) || !gameState.currentWars.TryGetValue(Wars.AfganWar, out warInfo) || !warInfo.activateButtons.Contains(WarButtonsTypes.IntroduceTroops));
      conditionFormatter1.AddCheckDateCondition(gameState, 1, 1989, true);
      conditionFormatter1.CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, false, true);
      conditionFormatter1.GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.Top, 1, false, true);
      conditionFormatter1.GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1, false, true);
    }
    conditionFormatter1.HasDiplomacyButtonActive(gameState, country, this.Id, false);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    Country country1 = gameState.countries[country];
    int tradeValue = country1.TradeValue;
    textFormatter1.AddPoliticalPower(-100f);
    textFormatter1.AddBlockWarButton(gameState, Wars.AfganWar, WarButtonsTypes.IntroduceTroops, 5);
    textFormatter1.AddCountryModifies(Countries.China, 1, false);
    Countries? puppetOf = country1.puppetOf;
    Countries playerCountry = gameState.playerCountry;
    if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
      return;
    textFormatter3.AddText(string.Format(LanguageManager.inst["buttons_desc", "button60var0"], (object) this.GetRelationToLeave(gameState)));
  }

  private int GetRelationToLeave(GameState gameState)
  {
    Country country = gameState.countries[Countries.China];
    int relationToLeave = 25;
    if (country.militaryAlliance == Country.MilitaryAllianceType.WarsawPact)
      relationToLeave -= 5;
    else if (country.economyAlliance == Country.EconomyAllianceType.COMECON || country.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON)
      relationToLeave -= 5;
    return relationToLeave;
  }
}

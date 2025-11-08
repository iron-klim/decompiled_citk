using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(138)]
public class DiplomacyButton138 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.Albania && !gameState.eventsDone.ContainsKey(321);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    gameState.countries[Countries.Albania].puppetType = Country.PuppetType.UnderInfluence;
    gameState.countries[Countries.Albania].puppetOf = new Countries?(Countries.USSR);
    this.ToggleButton(gameState, country);
    base.DoButton(gameState, country);
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    if (DoctrineUtils.IsPlannedEconomy(gameState) && DoctrineUtils.IsOneParty(gameState) || gameState.countries[Countries.Albania].economyAlliance == gameState.countries[Countries.USSR].economyAlliance)
      return;
    gameState.countries[Countries.Albania].puppetOf = new Countries?();
    gameState.countries[Countries.Albania].puppetType = Country.PuppetType.None;
    this.DeactivateButton(gameState, country);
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
    string str = $"button{this.Id}";
    bool? IsButtonActive = new bool?();
    string unusialText = str;
    string buttonName = EventUtils.GetButtonName(gameState1, id, (Countries) country1, (Backend.Gamedesign.DiplomacyButtonType) buttonType, IsButtonActive, unusialText: unusialText);
    diplomacyButtonDrawInfo.buttonName = buttonName;
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic;
    buttonDrawInfo.conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
    buttonDrawInfo.isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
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
    conditionFormatter1.AddPlannedEconomyCondition(gameState, true);
    conditionFormatter1.AddOnePartySystemCondition(gameState, true);
    conditionFormatter1.AddDiplomacyButtonActive(gameState, this.Id, Countries.Albania, false);
    conditionFormatter1.AddRelationsWithCountryCondition(gameState, Countries.Albania, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddDiplomacyVectorCondition(gameState, Countries.Albania, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter3.HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter3.HasCountryAuthoritarianLeft(gameState, Countries.USSR, true);
    conditionFormatter2.AddModifiesActiveCondition(gameState, 46, true);
    conditionFormatter2.AddEconomyAllianceCondition(gameState, Countries.Yugoslavia, true, Country.EconomyAllianceType.COMECON);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddCountryModifies(Countries.Albania, 0, false);
    string first_text = LanguageManager.inst["buttons_desc", "button138"];
    textFormatter3.AddText(first_text);
  }
}

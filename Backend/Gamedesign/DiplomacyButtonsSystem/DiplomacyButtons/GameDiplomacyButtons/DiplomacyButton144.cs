using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(144 /*0x90*/)]
public class DiplomacyButton144 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.Taiwan;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    gameState.countries[Countries.China].RelationshipWithPlayer += 25f;
    gameState.countries[Countries.China].ForeignPolicyVector += 25f;
    gameState.PoliticalPower -= 250f;
    CountryUtils.DeleteCountry(gameState, Countries.Taiwan);
    Countries? puppetOf = gameState.countries[Countries.China].puppetOf;
    Countries playerCountry = gameState.playerCountry;
    if (!(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue))
    {
      gameState.countries[Countries.China].puppetOf = new Countries?(gameState.playerCountry);
      gameState.countries[Countries.China].puppetType = Country.PuppetType.UnderInfluence;
    }
    CountryUtils.TransferRegion(gameState, Regions.MainTaiwan, Countries.China);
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
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCheckUnderOurInfl(gameState, country);
    conditionFormatter1.AddMilitaryAllianceCount(gameState, 0, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal, Country.MilitaryAllianceType.NATO);
    conditionFormatter1.AddDiplomacyButtonActive(gameState, 28, country, false, button_name: LanguageManager.inst["buttons_names", "button28var0"]);
    conditionFormatter1.AddCheckCountry(gameState, Countries.Taiwan, true);
    conditionFormatter1.AddCheckCountry(gameState, Countries.China, true);
    conditionFormatter1.AddEconomyAllianceCondition(gameState, Countries.China, true, Country.EconomyAllianceType.COMECON);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddPoliticalPower(-250f);
    textFormatter1.AddCountryOnMap(gameState, Countries.Taiwan, false);
    textFormatter1.AddRegionsCountryToCountry(gameState, Regions.MainTaiwan, Countries.China);
    textFormatter1.AddCountryRelations(gameState, 25f, Countries.China, change_name: true);
    textFormatter1.AddDiplomacyVector(gameState, 25f, Countries.China, change_name: true);
    Countries? puppetOf = gameState.countries[Countries.China].puppetOf;
    Countries playerCountry = gameState.playerCountry;
    if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
      return;
    textFormatter1.AddChangePuppetType(gameState, Countries.China, gameState.playerCountry, Country.PuppetType.UnderInfluence, change_name2: true);
  }
}

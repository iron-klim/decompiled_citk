using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(104)]
public class DiplomacyButton104 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.TurkCyprus || country == Countries.Cyprus;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    gameState.PoliticalPower -= 250f;
    CountryUtils.TransferRegion(gameState, Regions.Cyprus, Countries.Greece);
    CountryUtils.TransferRegion(gameState, Regions.TurkCyprus, Countries.Greece);
    gameState.countries[Countries.Greece].ForeignPolicyVector += 50f;
    gameState.countries[Countries.Greece].RelationshipWithPlayer += 50f;
    gameState.countries[Countries.Turkey].ForeignPolicyVector -= 50f;
    gameState.countries[Countries.Turkey].RelationshipWithPlayer -= 50f;
    CountryUtils.DeleteCountry(gameState, Countries.TurkCyprus);
    CountryUtils.DeleteCountry(gameState, Countries.Cyprus);
    this.AccepteButton(gameState, Countries.Cyprus);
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
    conditionFormatter1.AddMilitaryAllianceCondition(gameState, Countries.USA, false, Country.MilitaryAllianceType.NATO);
    conditionFormatter1.AddCheckCountry(gameState, Countries.Greece, true);
    conditionFormatter1.AddCheckUnderOurInfl(gameState, Countries.Cyprus);
    conditionFormatter1.AddCheckUnderOurInfl(gameState, Countries.TurkCyprus);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    for (int num = 104; num < 108; ++num)
      conditionFormatter1.AddDiplomacyButtonAccepted(gameState, num, Countries.Cyprus, false);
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
    textFormatter1.AddRegionsCountryToCountry(gameState, Regions.TurkCyprus, Countries.Greece);
    textFormatter1.AddRegionsCountryToCountry(gameState, Regions.Cyprus, Countries.Greece);
    textFormatter1.AddCountryRelations(gameState, 50f, Countries.Greece);
    textFormatter1.AddDiplomacyVector(gameState, 50f, Countries.Greece);
    textFormatter1.AddCountryRelations(gameState, -50f, Countries.Turkey);
    textFormatter1.AddDiplomacyVector(gameState, -50f, Countries.Turkey);
  }
}

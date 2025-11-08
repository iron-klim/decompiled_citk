using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(68)]
public class DiplomacyButton68 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == gameState.regionsStorage[Regions.PanamaCanal] && country != Countries.Panama & gameState.playerCountry != country;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Countries key = gameState.countries[Countries.USA].activeInGame ? Countries.USA : Countries.California;
    GameState gameState1 = gameState;
    int reserve = gameState1.Reserve;
    Countries? puppetOf = gameState.countries[key].puppetOf;
    Countries countries = Countries.USSR;
    int num = !(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) ? -250 : -100;
    gameState1.Reserve = reserve + num;
    gameState.PoliticalPower -= 100f;
    gameState.countries[key].RelationshipWithPlayer += 50f;
    gameState.AmericanEconomyLevel += 20f;
    CountryUtils.TransferRegion(gameState, Regions.PanamaCanal, gameState.regionsStorage[Regions.MainRussia]);
    if (!gameState.activeModificators.ContainsKey(44))
      gameState.activeModificators.Add(44, new ModificatorState()
      {
        level = 1,
        progressToNextLevel = 0.0f
      });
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
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Economic,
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
    Countries countries1 = gameState.countries[Countries.USA].activeInGame ? Countries.USA : Countries.California;
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    GameState gameState1 = gameState;
    Countries? puppetOf = gameState.countries[countries1].puppetOf;
    Countries countries2 = Countries.USSR;
    int num = !(puppetOf.GetValueOrDefault() == countries2 & puppetOf.HasValue) ? 250 : 100;
    conditionFormatter1.AddReserveCondition(gameState1, num, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCountryHasRegionCondition(gameState, countries1, Regions.PanamaCanal, true, true);
    conditionFormatter2.AddAmericanEconomyLevelCondition(gameState, 20f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
    conditionFormatter2.AddMilitaryAllianceCondition(gameState, Countries.USA, false, Country.MilitaryAllianceType.NATO);
    conditionFormatter2.AddCheckUnderInfl(gameState, countries1, Countries.USSR, change_name: true);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Countries countries1 = gameState.countries[Countries.USA].activeInGame ? Countries.USA : Countries.California;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    Countries? puppetOf = gameState.countries[countries1].puppetOf;
    Countries countries2 = Countries.USSR;
    textFormatter1.AddReserveAction(!(puppetOf.GetValueOrDefault() == countries2 & puppetOf.HasValue) ? -250f : -100f);
    textFormatter1.AddPoliticalPower(-100f);
    textFormatter1.AddAmericanEconomyLevel(gameState, 20f);
    textFormatter1.AddRegionsCountryToCountry(gameState, Regions.PanamaCanal, gameState.regionsStorage[Regions.MainRussia]);
    textFormatter1.AddCountryRelations(gameState, 50f, countries1);
  }
}

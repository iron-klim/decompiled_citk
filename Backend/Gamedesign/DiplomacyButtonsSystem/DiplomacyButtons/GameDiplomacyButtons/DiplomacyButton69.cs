using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(69)]
public class DiplomacyButton69 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.Panama & gameState.playerCountry != country;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[Countries.Panama];
    country1.RelationshipWithPlayer = 100f;
    country1.ForeignPolicyVector = 100f;
    Countries? puppetOf = country1.puppetOf;
    Countries countries = Countries.USSR;
    country1.puppetType = puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue ? Country.PuppetType.PuppetOtherState : Country.PuppetType.UnderInfluence;
    country1.puppetOf = new Countries?(Countries.USSR);
    CountryUtils.TransferRegion(gameState, Regions.PanamaCanal, Countries.Panama);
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
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic,
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      conditionsText = EventUtils.GenerateConditions(first, second, third),
      buttonDescription = $"{EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3)}\n{this.AddModifesDescription(gameState)}"
    };
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    int num = gameState.countries[Countries.USA].activeInGame ? 1 : 0;
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    GameState gameState1 = gameState;
    conditionFormatter1.AddCountryHasRegionCondition(gameState1, Countries.USSR, Regions.PanamaCanal, true, true);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddCountryRelations(gameState, 100f, Countries.Panama, equal: true);
    textFormatter1.AddDiplomacyVector(gameState, Countries.Panama, 100f, equal: true);
    textFormatter1.AddRegionsCountryToCountry(gameState, Regions.PanamaCanal, Countries.Panama);
    GameState gameState1 = gameState;
    Countries? puppetOf = gameState.countries[Countries.Panama].puppetOf;
    Countries countries = Countries.USSR;
    int puppet = puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue ? 3 : 5;
    textFormatter1.AddChangePuppetType(gameState1, Countries.Panama, Countries.USSR, (Country.PuppetType) puppet);
  }

  private string AddModifesDescription(GameState gameState)
  {
    if (gameState.activeModificators.ContainsKey(44))
      return string.Empty;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddActiveModifies(gameState, 44, true);
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue");
    textFormatter.AddIncomeSource(gameState, 15f);
    if (gameState.countries[Countries.USA].activeInGame)
    {
      textFormatter.AddAmericanArmyLevel(gameState, -2f);
      textFormatter.AddAmericanPopularHappiness(gameState, -2f);
      textFormatter.AddAmericanEconomyLevel(gameState, -2f);
    }
    return textFormatter.Finalize();
  }
}

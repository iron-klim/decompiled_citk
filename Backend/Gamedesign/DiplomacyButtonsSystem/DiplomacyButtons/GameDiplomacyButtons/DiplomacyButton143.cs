using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(143)]
public class DiplomacyButton143 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return new HashSet<Countries>()
    {
      Countries.Finland,
      Countries.Bulgaria,
      Countries.Mongolia,
      Countries.IranAzerbaijan,
      Countries.Poland
    }.Contains(country) && gameState.countries[country].puppetType > Country.PuppetType.EqualState;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    ModificatorState modificatorState;
    if (gameState.activeModificators.TryGetValue(97, out modificatorState) && modificatorState.level > 2 && modificatorState.level < 5)
    {
      foreach (Regions region in gameState.regionsStorage[country].ToList<Regions>())
        CountryUtils.TransferRegion(gameState, region, Countries.USSR);
    }
    else
    {
      Country country1 = gameState.countries[country];
      Countries playerCountry = gameState.playerCountry;
      country1.economyAlliance = Country.EconomyAllianceType.None;
      country1.leaderType = Country.LeaderType.Loyal;
      country1.governmentType = gameState.countries[playerCountry].governmentType;
      country1.rulingPartyName = gameState.countries[playerCountry].rulingPartyName;
      country1.militaryAlliance = Country.MilitaryAllianceType.None;
      country1.hasBase = Country.BasesType.None;
      country1.trade = false;
      country1.RelationshipWithPlayer = 100f;
      country1.ForeignPolicyVector = 100f;
      country1.LiberalizationVector = 0.0f;
      country1.puppetOf = new Countries?(playerCountry);
      country1.puppetType = gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom ? (gameState.doctrines[DoctrineType.StateStructure].number != 2 ? Country.PuppetType.InnerState : Country.PuppetType.Autonomy) : Country.PuppetType.EqualState;
      CountryUtils.ClearDiplomacyButtonsForCountry(gameState, country);
    }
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
    string str = string.Format(LanguageManager.inst["buttons_names", "button143"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
    bool? IsButtonActive = new bool?();
    string unusialText = str;
    string buttonName = EventUtils.GetButtonName(gameState1, id, (Countries) country1, (Backend.Gamedesign.DiplomacyButtonType) buttonType, IsButtonActive, unusialText: unusialText, unusualName: true);
    diplomacyButtonDrawInfo.buttonName = buttonName;
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic;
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
    conditionFormatter1.AddCountryIsInOurCountryCondition(gameState, country, false);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCheckUnderOurInfl(gameState, country);
    if (country != Countries.Mongolia)
    {
      conditionFormatter1.AddMilitaryAllianceCount(gameState, 0, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal, Country.MilitaryAllianceType.NATO);
    }
    else
    {
      conditionFormatter2.AddMilitaryAllianceCount(gameState, 0, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal, Country.MilitaryAllianceType.NATO);
      conditionFormatter2.CheckWarActive(gameState, Wars.ChineseWar, true);
      conditionFormatter2.AddCheckEndedWar(gameState, Wars.ChineseWar);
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
    textFormatter1.AddPoliticalPower(-250f);
    textFormatter1.AddCountryInCountry(gameState, country, Countries.USSR, true);
  }
}

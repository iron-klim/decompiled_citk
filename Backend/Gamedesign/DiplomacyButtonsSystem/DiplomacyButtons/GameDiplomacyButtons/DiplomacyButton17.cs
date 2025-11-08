using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(17)]
public class DiplomacyButton17 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country != gameState.playerCountry && gameState.countries[country].puppetType > Country.PuppetType.EqualState && gameState.countries[country].zoneType == Country.ZoneType.SovietZone;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[gameState.playerCountry];
    gameState.PoliticalPower -= 100f;
    gameState.Combatability -= 15f;
    gameState.SpecialServices -= 15f;
    gameState.SpecialServicesLoyalty -= 10f;
    gameState.Reserve -= 25;
    country1.governmentType = country2.governmentType;
    country1.rulingPartyName = country2.rulingPartyName;
    country1.hasBase = Country.BasesType.None;
    country1.trade = false;
    country1.puppetOf = new Countries?(gameState.playerCountry);
    country1.puppetType = gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom ? (gameState.countries[Countries.Russia].puppetType != Country.PuppetType.Autonomy ? Country.PuppetType.InnerState : Country.PuppetType.Autonomy) : Country.PuppetType.EqualState;
    country1.militaryAlliance = Country.MilitaryAllianceType.None;
    country1.economyAlliance = Country.EconomyAllianceType.None;
    CountryUtils.ClearDiplomacyButtonsForCountry(gameState, country);
    ModificatorState modificatorState;
    if (gameState.activeModificators.TryGetValue(97, out modificatorState))
    {
      switch (modificatorState.level)
      {
        case 3:
        case 4:
          using (List<Regions>.Enumerator enumerator = gameState.regionsStorage[country].ToList<Regions>().GetEnumerator())
          {
            while (enumerator.MoveNext())
            {
              Regions current = enumerator.Current;
              CountryUtils.TransferRegion(gameState, current, Countries.USSR, false);
            }
            break;
          }
      }
    }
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
    GameState gameState1 = gameState;
    int country1 = (int) country;
    conditionFormatter1.AddCheckUnderOurInfl(gameState1, (Countries) country1).AddSovietMilitaryBaseCondition(gameState, country, true).AddLeaderTypeCondition(gameState, country, Country.LeaderType.Loyal, true).AddRelationsWithCountryCondition(gameState, country, 99f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddDiplomacyVectorCondition(gameState, country, 99f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCombatabilityCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    GameState gameState1 = gameState;
    int cou1 = (int) country;
    int playerCountry = (int) gameState.playerCountry;
    textFormatter1.AddCountryInCountry(gameState1, (Countries) cou1, (Countries) playerCountry, true).AddCombatability(-15f).AddSpecialServices(-15f).AddSpecialServicesLoyalty(-10f).AddReserveAction(-25f);
  }
}

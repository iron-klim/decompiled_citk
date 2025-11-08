using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(5)]
public class DiplomacyButton5 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    return country != gameState.playerCountry && !republicsOfPlayerKeys.Contains(country) && CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, gameState.countries[country]) && gameState.countries[country].economyAlliance != Country.EconomyAllianceType.AssociativeCOMECON;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    if (this.IsButtonActive(gameState, country))
    {
      this.DeactivateButton(gameState, country);
    }
    else
    {
      this.ActivateButton(gameState, country);
      gameState.PoliticalPower -= 25f;
      gameState.Reserve -= 5;
    }
    base.DoButton(gameState, country);
  }

  public override int GetExpenses(GameState gameState, Countries country)
  {
    return this.GetExpensesNumber(gameState, country);
  }

  private int GetExpensesNumber(GameState gameState, Countries country)
  {
    int num = 0;
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.COMECON].branch;
    int number = gameState.doctrines[DoctrineType.COMECON].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number == 0)
        {
          num = 4;
          break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        switch (number)
        {
          case 0:
            num = 3;
            break;
          case 1:
            num = 2;
            break;
          case 2:
            num = 1;
            break;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        switch (number)
        {
          case 0:
            num = 5;
            break;
          case 1:
            num = 6;
            break;
        }
        break;
    }
    return 2 * num;
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    if (!CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
      gameState.countries[country].ForeignPolicyVector += 0.5f;
    else
      gameState.countries[country].LiberalizationVector -= 0.5f;
    ++gameState.countries[country].RelationshipWithPlayer;
    if (CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, gameState.countries[country]) && gameState.countries[country].economyAlliance != Country.EconomyAllianceType.AssociativeCOMECON)
      return;
    this.DeactivateButton(gameState, country);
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
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Economic,
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      conditionsText = EventUtils.GenerateConditions(first, second, third),
      buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3, this.IsButtonActive(gameState, country))
    };
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    if (this.IsButtonActive(gameState, country))
      return;
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    conditionFormatter1.AddReserveCondition(gameState, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    if (!this.IsButtonActive(gameState, country))
    {
      textFormatter1.AddReserveAction(-5f);
      textFormatter1.AddPoliticalPower(-25f);
    }
    textFormatter2.AddCountryRelations(gameState, 1f, country);
    if (!CountryUtils.ShouldLibVectorBeDisplayed(gameState, country))
      textFormatter2.AddDiplomacyVector(gameState, country, 0.5f);
    else
      textFormatter2.AddCountryLiberalization(gameState, -0.5f, country);
    textFormatter2.AddDiplomacyExpences((float) this.GetExpensesNumber(gameState, country));
  }
}

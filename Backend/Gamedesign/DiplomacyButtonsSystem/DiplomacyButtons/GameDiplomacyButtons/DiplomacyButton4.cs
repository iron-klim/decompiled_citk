using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(4)]
public class DiplomacyButton4 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return gameState.playerCountry != country && CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country);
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
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.StateStructure].branch;
    int number = gameState.doctrines[DoctrineType.StateStructure].number;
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
        if (number == 0)
        {
          num = 5;
          break;
        }
        break;
    }
    return gameState.countries[country].economyAlliance != Country.EconomyAllianceType.TiesDisruption ? 2 * num : 10;
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    gameState.countries[country].RelationshipWithPlayer += 2f;
    gameState.countries[country].ForeignPolicyVector += 2f;
    if (CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country))
    {
      Countries? puppetOf = gameState.countries[country].puppetOf;
      Countries countries = Countries.USA;
      if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
        return;
    }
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
    textFormatter2.AddCountryRelations(gameState, 2f, country, change_name: true);
    textFormatter2.AddDiplomacyVector(gameState, country, 2f, change_name: true);
    textFormatter2.AddDiplomacyExpences(gameState.countries[country].economyAlliance != Country.EconomyAllianceType.TiesDisruption ? (float) this.GetExpensesNumber(gameState, country) : 10f);
  }
}

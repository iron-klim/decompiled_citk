using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(28)]
public class DiplomacyButton28 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.SouthKorea || country == Countries.Taiwan;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    if (this.IsButtonActive(gameState, country))
    {
      if (country == Countries.SouthKorea || country == Countries.Taiwan)
      {
        country1.RelationshipWithPlayer -= 50f;
        if (gameState.countries[Countries.USA].activeInGame)
          gameState.countries[Countries.USA].RelationshipWithPlayer -= 35f;
      }
      this.DeactivateButton(gameState, country);
    }
    else
    {
      switch (country)
      {
        case Countries.SouthKorea:
          country1.RelationshipWithPlayer += 20f;
          if (gameState.countries[Countries.USA].activeInGame)
            gameState.countries[Countries.USA].RelationshipWithPlayer += 10f;
          if (gameState.countries[Countries.NorthKorea].activeInGame)
          {
            gameState.countries[Countries.NorthKorea].RelationshipWithPlayer -= 20f;
            gameState.countries[Countries.NorthKorea].ForeignPolicyVector -= 25f;
            gameState.countries[Countries.NorthKorea].economyAlliance = Country.EconomyAllianceType.None;
            gameState.countries[Countries.NorthKorea].militaryAlliance = Country.MilitaryAllianceType.None;
            break;
          }
          break;
        case Countries.Taiwan:
          country1.RelationshipWithPlayer += 20f;
          if (gameState.countries[Countries.USA].activeInGame)
            gameState.countries[Countries.USA].RelationshipWithPlayer += 10f;
          gameState.countries[Countries.China].RelationshipWithPlayer -= 100f;
          break;
      }
      this.ActivateButton(gameState, country);
    }
    gameState.PoliticalPower -= (float) this.GetPoliticalPower(gameState);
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
      buttonName = EventUtils.GetButtonName(gameState, this.Id, country, this.ButtonType, new bool?(this.IsButtonActive(gameState, country))),
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic,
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
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    conditionFormatter1.AddPoliticalPowerCondition(gameState, this.GetPoliticalPower(gameState), Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (this.IsButtonActive(gameState, country))
      return;
    EventUtils.AddTypeOfGovernmentCondition(gameState, conditionFormatter1, 200);
    conditionFormatter1.AddCheckDateCondition(gameState, 1, 1989, true);
    if (country != Countries.Taiwan)
      return;
    conditionFormatter2.AddDiplomacyButtonActive(gameState, 60, Countries.China, false);
    conditionFormatter2.AddCheckCountry(gameState, Countries.China, false);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    if (this.IsButtonActive(gameState, country))
    {
      if (country == Countries.SouthKorea || country == Countries.Taiwan)
      {
        textFormatter1.AddCountryRelations(gameState, -50f, country);
        if (gameState.countries[Countries.USA].activeInGame)
          textFormatter1.AddCountryRelations(gameState, -35f, Countries.USA, change_name: true);
      }
    }
    else
    {
      switch (country)
      {
        case Countries.SouthKorea:
          textFormatter1.AddCountryRelations(gameState, 20f, Countries.SouthKorea);
          if (gameState.countries[Countries.USA].activeInGame)
            textFormatter1.AddCountryRelations(gameState, 10f, Countries.USA, change_name: true);
          if (gameState.countries[Countries.NorthKorea].activeInGame)
          {
            textFormatter1.AddCountryRelations(gameState, -20f, Countries.NorthKorea);
            textFormatter1.AddDiplomacyVector(gameState, Countries.NorthKorea, -25f);
            if (gameState.countries[Countries.NorthKorea].militaryAlliance == Country.MilitaryAllianceType.WarsawPact)
              textFormatter1.AddCountryMilitaryAlliance(false, gameState, Countries.NorthKorea, Country.MilitaryAllianceType.WarsawPact);
            if (gameState.countries[Countries.NorthKorea].economyAlliance == Country.EconomyAllianceType.COMECON)
            {
              textFormatter1.AddCountryEconomyAlliance(false, gameState, Countries.NorthKorea, Country.EconomyAllianceType.AssociativeCOMECON);
              break;
            }
            if (gameState.countries[Countries.NorthKorea].economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON)
            {
              textFormatter1.AddCountryEconomyAlliance(false, gameState, Countries.NorthKorea, Country.EconomyAllianceType.AssociativeCOMECON);
              break;
            }
            break;
          }
          break;
        case Countries.Taiwan:
          textFormatter1.AddCountryRelations(gameState, 25f, country);
          if (gameState.countries[Countries.USA].activeInGame)
            textFormatter1.AddCountryRelations(gameState, 10f, Countries.USA, change_name: true);
          if (gameState.countries[Countries.China].activeInGame)
          {
            textFormatter1.AddCountryRelations(gameState, -100f, Countries.China, change_name: true);
            break;
          }
          break;
      }
    }
    textFormatter1.AddPoliticalPower((float) -this.GetPoliticalPower(gameState));
  }

  private int GetPoliticalPower(GameState gameState)
  {
    return gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopLeft && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 2 ? 50 : 25;
  }
}

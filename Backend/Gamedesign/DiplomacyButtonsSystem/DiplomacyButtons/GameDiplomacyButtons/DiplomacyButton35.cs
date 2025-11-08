using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(35)]
public class DiplomacyButton35 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return (country == Countries.Pakistan || country == Countries.India) && gameState.currentWars.ContainsKey(Wars.AfganWar);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    WarInfo warInfo1 = new WarInfo();
    warInfo1.region = WarRegions.Kashmir;
    warInfo1.FirstSideBalance = 70;
    warInfo1.firstSideSupporters.Add(Countries.USSR);
    warInfo1.secondSideSupporters.Add(Countries.China);
    warInfo1.secondSideSupporters.Add(Countries.USA);
    warInfo1.secondSideSupporters.Add(Countries.Britain);
    warInfo1.firstSideMapCountry = Countries.India;
    warInfo1.secondSideMapCountry = Countries.Pakistan;
    warInfo1.sectors = new WarInfo.WarSectorInfo[7]
    {
      new WarInfo.WarSectorInfo()
      {
        Control = 100f,
        FirstSideMorale = 20f,
        SecondSideMorale = 80f
      },
      new WarInfo.WarSectorInfo()
      {
        Control = 80f,
        FirstSideMorale = 60f,
        SecondSideMorale = 60f
      },
      new WarInfo.WarSectorInfo()
      {
        Control = 100f,
        FirstSideMorale = 100f,
        SecondSideMorale = 0.0f
      },
      new WarInfo.WarSectorInfo()
      {
        Control = 100f,
        FirstSideMorale = 20f,
        SecondSideMorale = 80f
      },
      new WarInfo.WarSectorInfo()
      {
        Control = 0.0f,
        FirstSideMorale = 80f,
        SecondSideMorale = 20f
      },
      new WarInfo.WarSectorInfo()
      {
        Control = 0.0f,
        FirstSideMorale = 80f,
        SecondSideMorale = 20f
      },
      new WarInfo.WarSectorInfo()
      {
        Control = 0.0f,
        FirstSideMorale = 80f,
        SecondSideMorale = 20f
      }
    };
    WarInfo warInfo2 = warInfo1;
    gameState.currentWars.Add(Wars.KashmirWar, warInfo2);
    if (gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.NATO)
      gameState.currentWars[Wars.KashmirWar].secondSideSupporters.Remove(Countries.USA);
    if (gameState.countries[Countries.Britain].militaryAlliance != Country.MilitaryAllianceType.NATO)
      gameState.currentWars[Wars.KashmirWar].secondSideSupporters.Remove(Countries.Britain);
    if (gameState.countries[Countries.China].militaryAlliance == Country.MilitaryAllianceType.WarsawPact || !gameState.countries[Countries.China].activeInGame || gameState.currentWars.ContainsKey(Wars.ChineseWar) || gameState.endedWars.ContainsKey(Wars.ChineseWar))
      gameState.currentWars[Wars.KashmirWar].secondSideSupporters.Remove(Countries.China);
    if (gameState.currentWars.ContainsKey(Wars.AfganWar))
    {
      WarInfo currentWar = gameState.currentWars[Wars.AfganWar];
      currentWar.AddEnemySideSectorsMorale(gameState, -5f);
      int num = 2;
      foreach (WarInfo.WarSectorInfo sector in currentWar.sectors)
        sector.Control += num == 1 ? 5f : -5f;
    }
    gameState.PoliticalPower -= 250f;
    gameState.Reserve -= 100;
    if (gameState.countries[Countries.USA].activeInGame)
      gameState.countries[Countries.USA].RelationshipWithPlayer -= 50f;
    if (gameState.countries[Countries.China].activeInGame)
      gameState.countries[Countries.China].RelationshipWithPlayer -= 35f;
    Countries? puppetOf = gameState.countries[Countries.Britain].puppetOf;
    Countries countries = Countries.USSR;
    if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
      gameState.countries[Countries.Britain].RelationshipWithPlayer -= 35f;
    base.DoButton(gameState, country);
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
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
    string str = $"button{this.Id}var{(country == Countries.India ? 1 : 0)}";
    bool? IsButtonActive = new bool?();
    string unusialText = str;
    string buttonName = EventUtils.GetButtonName(gameState1, id, (Countries) country1, (Backend.Gamedesign.DiplomacyButtonType) buttonType, IsButtonActive, unusialText: unusialText);
    diplomacyButtonDrawInfo.buttonName = buttonName;
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Military;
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
    conditionFormatter1.AddReserveCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (gameState.countries[Countries.USA].activeInGame)
      conditionFormatter1.AddDefconCondition(gameState, 4, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
    conditionFormatter1.CheckWarActive(gameState, Wars.AfganWar, true);
    conditionFormatter1.CheckWarActive(gameState, Wars.KashmirWar, false);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO || c.Value.militaryAlliance == Country.MilitaryAllianceType.AACS)))
      conditionFormatter1.CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 0, true, true);
    conditionFormatter2.CheckDoctrine(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.Top, 0, true, true);
    conditionFormatter2.GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1, true, true);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.StartWar(Wars.KashmirWar, true);
    textFormatter1.AddWarSide(gameState, Countries.USSR, Wars.KashmirWar, 1, true, true);
    if (gameState.currentWars.ContainsKey(Wars.AfganWar))
    {
      textFormatter1.AddWarMoraleToEnemySide(gameState, -5f, Wars.AfganWar);
      textFormatter1.AddWarControlToAllRegions(gameState, -5f, Wars.AfganWar, 2);
    }
    textFormatter1.AddPoliticalPower(-250f);
    textFormatter1.AddReserveAction(-100f);
    if (gameState.countries[Countries.USA].activeInGame)
      textFormatter1.AddCountryRelations(gameState, -50f, Countries.USA, change_name: true);
    if (gameState.countries[Countries.China].activeInGame)
      textFormatter1.AddCountryRelations(gameState, -35f, Countries.China);
    Countries? puppetOf = gameState.countries[Countries.Britain].puppetOf;
    Countries countries = Countries.USSR;
    if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
      return;
    textFormatter1.AddCountryRelations(gameState, -35f, Countries.Britain);
  }
}

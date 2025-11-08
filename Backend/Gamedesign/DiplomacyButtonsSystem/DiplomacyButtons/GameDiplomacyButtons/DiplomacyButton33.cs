using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(33)]
public class DiplomacyButton33 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.Nicaragua && gameState.currentWars.ContainsKey(Wars.NicaraguanWar);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    gameState.PoliticalPower -= 100f;
    EventManager.inst.ProccessEventImmediately(gameState, 197, true);
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
    {
      if (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.TypeOfGovernment].number != 2)
        conditionsFormatter.HasFactionsDominateByList(gameState, new HashSet<Factions>()
        {
          Factions.NeoTrotskyist,
          Factions.Reformist,
          Factions.LiberalDemocracy
        }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      conditionsFormatter.CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
      conditionsFormatter.AddDefconCondition(gameState, 4, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      conditionsFormatter.AddWarOurSideControl(gameState, Wars.NicaraguanWar, 1, 30, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    }
    conditionsFormatter.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatter.AddCheckAllMinisterCondition(gameState);
    textFormatter.AddActiveEvent("events197Title");
    textFormatter.AddPoliticalPower(-100f);
    buttonDrawInfo.buttonName = string.Format(LanguageManager.inst["buttons_names", $"button{this.Id}"]);
    buttonDrawInfo.conditionsMet = conditionsFormatter.Finalize().Item1;
    buttonDrawInfo.conditionsText = conditionsFormatter.Finalize().Item2;
    string str1;
    string str2 = str1 = $"<color=blue>{LanguageManager.inst["buttons_names", "buttons_infl"]}</color>\n{textFormatter.Finalize()}";
    buttonDrawInfo.buttonDescription = str1;
    buttonDrawInfo.buttonDescription = str2;
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic;
    buttonDrawInfo.isActive = buttonDrawInfo.conditionsMet;
    return buttonDrawInfo;
  }
}

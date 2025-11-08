using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(110)]
public class Event110 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 180,
    startDate = new DateTime(1992, 10, 5),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopLeft && DoctrineUtils.IsOneParty(gameState) && gameState.doctrines[DoctrineType.TypeOfGovernment].number > 0 && !gameState.activeModificators.ContainsKey(91) && gameState.doctrines[DoctrineType.JudicialPower].branch != AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.LawEnforcement].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.LawEnforcement].branch != AbstractDoctrine.DoctrineBranchType.BottomRight;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    List<Factions> fac1 = new List<Factions>();
    foreach (KeyValuePair<Factions, FactionState> keyValuePair in gameState.factionsStates.Where<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (fac => PoliticUtils.IsFactionHasAlivePolicitian(gameState, fac.Key))))
      fac1.Add(keyValuePair.Key);
    int index1 = gameState.factionsStates.Where<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (fac => PoliticUtils.IsFactionHasAlivePolicitian(gameState, fac.Key))).Count<KeyValuePair<Factions, FactionState>>();
    eventDrawInfo.optionsCount = index1 + 3;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatterArray = new Backend.Gamedesign.Utils.TextFormatter.TextFormatter[eventDrawInfo.optionsCount];
    for (int i = 0; i < index1; i++)
    {
      string str = "";
      List<Characters> charactersList = new List<Characters>();
      unitOfWorkArray[i] = UnitOfWork.StartCreation();
      textFormatterArray[i] = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
      conditionsFormatterArray[i] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Key != gameState.gameCharacter && p.Value.status == CharacterInfo.PoliticStatus.Alive && PoliticUtils.GetFactionFromPolitician(gameState, p.Key) == fac[i])))
        charactersList.Add(keyValuePair.Key);
      foreach (Characters character in charactersList)
        str = $"{str} {PoliticUtils.GetPoliticFullName(gameState, character)}{","}";
      str.Remove(str.Length - 1);
      eventDrawInfo.optionsEnabled[i] = true;
      eventDrawInfo.optionsNames[i] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer0"], (object) HighCouncilUtils.GetCurrentFactionName(gameState, fac[i]));
      conditionsFormatterArray[i].AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).HasFactionPoliticCondition(gameState, fac[i], 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
      textFormatterArray[i].AddActiveModifies(gameState, 92, true, true, 12).AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue").AddFactionPoliticalPower(gameState, fac[i], -10f, true).AddPoliticPower(5, gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, true).AddPoliticLoyality(-5, gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, true).AddFactionLoyalNum(gameState, fac[i], -5f, true).AddSpecialServicesLoyalty(-5f, true).AddSpecialServices(-5f, true).AddPoliticalPower(-25f);
    }
    unitOfWorkArray[index1] = UnitOfWork.StartCreation();
    conditionsFormatterArray[index1] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND).AddKGBLoyalCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatterArray[index1] = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    conditionsFormatterArray[index1].AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).HasNazMenCondition(gameState, 0, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    textFormatterArray[index1].AddActiveModifies(gameState, 92, true, true, 12).AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue").AddAllSubjectPoliticPower(gameState, -10f, Countries.USSR, true, cou2: Countries.Russia).AddSubjectRels(gameState, Countries.USSR, 5f, true, change_name: true, cou2: Countries.Russia).AddSubjectDipVector(gameState, Countries.USSR, 5f, true, change_name: true, cou2: Countries.Russia).AddPoliticPower(5, gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, true).AddPoliticLoyality(-5, gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, true).AddAllSubjectPoliticLoyality(gameState, -10f, Countries.USSR, true, cou2: Countries.Russia).AddSpecialServicesLoyalty(-5f, true).AddSpecialServices(-5f, true).AddPoliticalPower(-25f);
    eventDrawInfo.optionsEnabled[index1] = true;
    eventDrawInfo.optionsNames[index1] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer1"], (object) HighCouncilUtils.GetCurrentFactionName(gameState, PoliticUtils.GetFactionFromPolitician(gameState.characters[gameState.gameCharacter])));
    unitOfWorkArray[index1 + 1] = UnitOfWork.StartCreation();
    textFormatterArray[index1 + 1] = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    conditionsFormatterArray[index1 + 1] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatterArray[index1 + 1].AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatterArray[index1 + 1].AddActiveModifies(gameState, 92, true, true, 12).AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue").AddText(LanguageManager.inst["events", "events110Adds2"] + ": -10", "#C71585", true);
    Characters? politicPosition = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
    int character1 = (int) politicPosition.Value;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatter1.AddPoliticPower(5, (Characters) character1, true);
    politicPosition = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
    int character2 = (int) politicPosition.Value;
    textFormatter2.AddPoliticLoyality(-5, (Characters) character2, true).AddText(LanguageManager.inst["events", "events110Adds3"] + ": -5", "#FF0000", true).AddSpecialServicesLoyalty(-5f, true).AddSpecialServices(-5f, true).AddPoliticalPower(-25f);
    eventDrawInfo.optionsEnabled[index1 + 1] = true;
    eventDrawInfo.optionsNames[index1 + 1] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer2"], (object) HighCouncilUtils.GetCurrentFactionName(gameState, PoliticUtils.GetFactionFromPolitician(gameState.characters[gameState.gameCharacter])));
    unitOfWorkArray[index1 + 2] = UnitOfWork.StartCreation();
    unitOfWorkArray[index1 + 2].AddDecisionAvailable(120);
    eventDrawInfo.optionsEnabled[index1 + 2] = true;
    eventDrawInfo.optionsNames[index1 + 2] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer3"], (object) HighCouncilUtils.GetCurrentFactionName(gameState, PoliticUtils.GetFactionFromPolitician(gameState.characters[gameState.gameCharacter])));
    for (int index2 = 0; index2 < eventDrawInfo.optionsCount; ++index2)
    {
      if (index2 != eventDrawInfo.optionsCount - 1)
      {
        conditionsFormatterArray[index2].AddPoliticRankCondition(gameState, gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 10);
        textFormatterArray[index2].AddText(LanguageManager.inst["events", "events110Adds0"]);
        textFormatterArray[index2].AddText(LanguageManager.inst["events", "events110Adds1"]);
        unitOfWorkArray[index2].AddPoliticalPower(-250f);
        if (gameState.doctrines[DoctrineType.JudicialPower].number != 1)
          unitOfWorkArray[index2].AddChangeDoctrine(gameState, DoctrineType.JudicialPower, AbstractDoctrine.DoctrineBranchType.TopLeft, 1);
        if (gameState.doctrines[DoctrineType.LawEnforcement].number != 1 || gameState.doctrines[DoctrineType.LawEnforcement].branch != AbstractDoctrine.DoctrineBranchType.Top)
          unitOfWorkArray[index2].AddChangeDoctrine(gameState, DoctrineType.LawEnforcement, AbstractDoctrine.DoctrineBranchType.Top, 1);
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index2] += conditionsFormatterArray[index2].Finalize().Item2;
        if (!conditionsFormatterArray[index2].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index2] = false;
        ref string local = ref eventDrawInfo.optionsNamesAlt[index2];
        local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{textFormatterArray[index2].Finalize()}<color=blue>{LanguageManager.inst["buttons_names", "buttons_infl"]}</color>\n{unitOfWorkArray[index2].FinalizeInColor()}";
      }
      else
      {
        ref string local = ref eventDrawInfo.optionsNamesAlt[index2];
        local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index2].Finalize()}";
      }
      eventDrawInfo.optionsEnabled[index2] = true;
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    List<Factions> factionsList = new List<Factions>();
    foreach (KeyValuePair<Factions, FactionState> keyValuePair in gameState.factionsStates.Where<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (fac => PoliticUtils.IsFactionHasAlivePolicitian(gameState, fac.Key))))
      factionsList.Add(keyValuePair.Key);
    int num = gameState.factionsStates.Where<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (fac => PoliticUtils.IsFactionHasAlivePolicitian(gameState, fac.Key))).Count<KeyValuePair<Factions, FactionState>>();
    if (choice < num)
    {
      gameState.acceptedDecisions.Add(120);
      ModificatorState modificatorState = new ModificatorState()
      {
        level = (int) factionsList[choice]
      };
      gameState.activeModificators.Add(92, modificatorState);
      gameState.activeModificators[92].progressToNextLevel = 13f;
      choice = 0;
    }
    else if (choice == num)
    {
      choice = 1;
      gameState.acceptedDecisions.Add(120);
      ModificatorState modificatorState = new ModificatorState()
      {
        level = 8
      };
      gameState.activeModificators.Add(92, modificatorState);
      gameState.activeModificators[92].progressToNextLevel = 13f;
    }
    else if (choice == num + 1)
    {
      choice = 2;
      gameState.acceptedDecisions.Add(120);
      ModificatorState modificatorState = new ModificatorState()
      {
        level = 9
      };
      gameState.activeModificators.Add(92, modificatorState);
      gameState.activeModificators[92].progressToNextLevel = 13f;
    }
    if (choice > 2)
      choice = 3;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1, (object) PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true));
  }
}

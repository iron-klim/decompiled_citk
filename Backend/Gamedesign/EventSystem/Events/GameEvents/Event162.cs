using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EndingsSystem.Utils;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(162)]
public class Event162 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 245,
    startDate = new DateTime(1985, 3, 11),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    isCrisis = true,
    eventType = EventType.Default
  };
  private string post_ru = "";
  private string post_name = "";
  private string leader = "";
  private string countryName = "";
  private string partyName = "";
  private int num;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.Central && gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.Top && gameState.date.Year - gameState.lastElectionsDate.Year < 4 && gameState.date.Month == 1 && !this.IfThisEventWasEverDone(gameState) && !gameState.eventsDone.ContainsKey(31 /*0x1F*/) && !gameState.eventsDone.ContainsKey(161);
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.post_name = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President);
    this.leader = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    string str = $"events31_pos{10}_{PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(PoliticPosition.President))}_{gameState.playerCountry}";
    string officialParliamentName1 = HighCouncilUtils.GetOfficialParliamentName(gameState, includeCountryName: true);
    string officialParliamentName2 = HighCouncilUtils.GetOfficialParliamentName(gameState, 1, true);
    string officialParliamentName3 = HighCouncilUtils.GetOfficialParliamentName(gameState, 5, true);
    this.countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    this.partyName = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    this.post_ru = string.Format(LanguageManager.inst["events", str], (object) officialParliamentName2, (object) this.countryName, (object) this.partyName);
    eventDrawInfo.eventTitle = string.Format(LanguageManager.inst["events", $"events{this.Id}Title{(PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(PoliticPosition.President)) > 0 ? 1 : 0)}"], (object) this.post_ru);
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc{(PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(PoliticPosition.President)) > 0 ? 1 : 0)}"], (object) this.post_ru, (object) this.leader, (object) this.partyName, (object) this.countryName, (object) officialParliamentName2, (object) officialParliamentName1, (object) officialParliamentName3, (object) this.post_name);
    if (PoliticUtils.CalculateELections(gameState, GameStateManager.inst.GameRules))
    {
      eventDrawInfo.optionsCount = 1;
      eventDrawInfo.eventDesc += string.Format(LanguageManager.inst["events", $"events{this.Id}Info0var{(PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(PoliticPosition.President)) > 0 ? 1 : 0)}"], (object) this.post_name, (object) this.leader);
    }
    else
    {
      eventDrawInfo.optionsCount = 5;
      eventDrawInfo.eventDesc += string.Format(LanguageManager.inst["events", $"events{this.Id}Info1var{(PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(PoliticPosition.President)) > 0 ? 1 : 0)}"], (object) this.post_name, (object) this.leader);
    }
    eventDrawInfo.image = 30;
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}var{(eventDrawInfo.optionsCount == 1 ? 1 : 2)}"];
    }
    switch (eventDrawInfo.optionsCount)
    {
      case 1:
        unitOfWorkArray[0].AddPoliticalPower(100f);
        break;
      case 5:
        conditionsFormatterArray[0].AddReserveCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        conditionsFormatterArray[1].AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.MinisterOfDefense].Value, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        conditionsFormatterArray[1].AddGeneralsLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        conditionsFormatterArray[2].AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        conditionsFormatterArray[2].AddKGBLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        conditionsFormatterArray[3].AddUnityLevelCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        unitOfWorkArray[0].AddReserveAction(-50).AddPoliticalPower(-100f);
        UnitOfWork unitOfWork1 = unitOfWorkArray[1];
        Characters? politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfDefense];
        int character1 = (int) politicPosition.Value;
        UnitOfWork unitOfWork2 = unitOfWork1.AddPoliticPower(5, (Characters) character1);
        politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfDefense];
        int character2 = (int) politicPosition.Value;
        unitOfWork2.AddPoliticLoyalty(-25, (Characters) character2).AddMilitaryStaffLoyalty(-30f).AddPoliticalPower(-100f);
        unitOfWorkArray[2].AddPoliticPower(5, gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value).AddPoliticLoyalty(-25, gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value).AddSpecialServicesLoyalty(-30f).AddPoliticalPower(-100f);
        unitOfWorkArray[3].AddUnityLevel(-30f).AddSubjectRels(gameState, Countries.USSR, -25f).AddPoliticalPower(-100f);
        unitOfWorkArray[0].AddText(LanguageManager.inst["events", "events31Adds0"]);
        unitOfWorkArray[1].AddText(LanguageManager.inst["events", "events31Adds0"]);
        unitOfWorkArray[2].AddText(LanguageManager.inst["events", "events31Adds0"]);
        unitOfWorkArray[3].AddText(LanguageManager.inst["events", "events31Adds0"]);
        break;
    }
    this.num = eventDrawInfo.optionsCount;
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index < 4 && eventDrawInfo.optionsCount != 1)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].NewFinalizeInColor()}";
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    gameState.lastElectionsDate = gameState.date;
    gameState.eventsDone[this.Id].expirationDate = gameState.date.AddYears(1);
    int num = PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(PoliticPosition.President)) != 0 ? 1 : 0;
    if (!PoliticUtils.CalculateELections(gameState, GameStateManager.inst.GameRules, 1.4f) || choice == 4)
      EndingsManager.inst.ExecuteEnding(6, gameState);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    string str1 = "";
    List<Characters> charactersList = new List<Characters>();
    if (gameState.membersOfPolitBuro - gameState.politBuro.Count > 0)
    {
      Factions leading_faction = HighCouncilUtils.GetLeadingFaction(gameState);
      int count1 = gameState.membersOfPolitBuro - gameState.politBuro.Count;
      IEnumerable<KeyValuePair<Characters, CharacterInfo>> source = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter && !gameState.politBuro.Contains(pol.Key)));
      List<Characters> list_powerfullByfaction = source.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.traits.Contains((Traits) (30 + leading_faction)))).OrderByDescending<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Value.Power)).Take<KeyValuePair<Characters, CharacterInfo>>(count1).Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key)).ToList<Characters>();
      if (list_powerfullByfaction.Count < count1)
      {
        int count2 = count1 - list_powerfullByfaction.Count;
        List<Characters> list = source.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => !list_powerfullByfaction.Contains(pol.Key))).OrderByDescending<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Value.Power)).Take<KeyValuePair<Characters, CharacterInfo>>(count2).Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key)).ToList<Characters>();
        charactersList.AddRange((IEnumerable<Characters>) list);
      }
      charactersList.AddRange((IEnumerable<Characters>) list_powerfullByfaction);
      if (charactersList.Count > 0)
      {
        string str2 = string.Join(", ", charactersList.Select<Characters, string>((Func<Characters, string>) (member => PoliticUtils.GetPoliticFullName(gameState, member, true))));
        str1 = $"{LanguageManager.inst["events", $"events31Politburo{(DoctrineUtils.IsOneParty(gameState) ? 0 : 1)}"]} {str2}.";
        gameState.politBuro.UnionWith((IEnumerable<Characters>) charactersList);
      }
    }
    return charactersList.Count > 0 ? string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}var{this.num}_{num}"], (object) this.post_ru, (object) this.post_name, (object) this.leader, (object) 3, (object) 4, (object) 5, (object) 6, (object) this.partyName) + str1 : string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}var{this.num}_{num}"], (object) this.post_ru, (object) this.post_name, (object) this.leader, (object) 3, (object) 4, (object) 5, (object) 6, (object) this.partyName);
  }
}

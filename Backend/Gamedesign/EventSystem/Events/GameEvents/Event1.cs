using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(1)]
public class Event1 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 200,
    startDate = new DateTime(1985, 3, 28),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private List<Characters> powerful_politics;
  private List<Characters> loyal_politics;
  private Traits old_trait;
  private Characters character;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState) => false;

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.character = gameState.gameCharacter;
    string placeOfBurial = this.GetPlaceOfBurial(gameState, this.character);
    string str1 = LanguageManager.inst["events", "events1nation0"];
    string politicFullName = PoliticUtils.GetPoliticFullName(gameState, this.character, true);
    string str2 = gameState.countries[Countries.USSR].governmentType.Value >= Country.GovernmentType.SocialDemocracy || gameState.countries[Countries.USSR].governmentType.Value == Country.GovernmentType.LeftNationalism ? LanguageManager.inst["events", "events1Citizens"] : LanguageManager.inst["events", "events1Comrades"];
    string str3 = string.Format(LanguageManager.inst["politics_window", "years_old"], (object) gameState.characters[this.character].Age(gameState.date));
    (string, string) partyName = CountryUtils.GetPartyName(gameState, Countries.USSR, gameState.countries[Countries.USSR].rulingPartyName);
    string positionStringName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    int positionNameVariant = PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(PoliticPosition.President));
    string str4 = string.Format(LanguageManager.inst["events", $"event1Plenum{positionNameVariant}"], (object) partyName.Item1, (object) PoliticUtils.GetPoliticFullName(gameState, gameState.politicPositions[PoliticPosition.SecondSecretary].Value), (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) HighCouncilUtils.GetOfficialParliamentName(gameState, 1, true));
    this.old_trait = (Traits) (30 + PoliticUtils.GetFactionFromPolitician(gameState, this.character));
    gameState.politBuro.Remove(this.character);
    PoliticUtils.RemovePolitician(gameState, this.character);
    this.powerful_politics = PoliticUtils.GetPowerfulPoliticians(GameStateManager.inst.GameState, 3);
    this.loyal_politics = PoliticUtils.GetLoyalPoliticians(GameStateManager.inst.GameState, 3);
    switch (positionNameVariant)
    {
      case 0:
        int length = this.character == Characters.Chernenko ? 4 : 3;
        eventDrawInfo.optionsCount = length;
        eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
        eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
        eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
        eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
        string[] strArray1 = new string[length];
        if (length == 4)
        {
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
          conditionsFormatter.AddCondition(LanguageManager.inst["events", "events1Who2"], false);
          this.powerful_politics.Add(Characters.Molotov);
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[3] += conditionsFormatter.Finalize().Item2;
        }
        for (int index = 0; index < length; ++index)
        {
          eventDrawInfo.optionsEnabled[index] = index != 3;
          eventDrawInfo.optionsNames[index] = $"{PoliticUtils.GetPoliticFullName(gameState, this.powerful_politics[index])} {LanguageManager.inst["events", "events1Answer0"]}";
          eventDrawInfo.optionsNamesAlt[index] = $"<b>{LanguageManager.inst["events", "events1Who0"]} {PoliticUtils.GetPoliticFullName(gameState, this.powerful_politics[index])}</b>\n{LanguageManager.inst["events", "events1Who1"]}:\n{this.GetCharacterInfo(gameState, this.powerful_politics[index])}";
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsNamesAlt[index] += CharacterUtils.GetEffectByPerson(gameState, this.powerful_politics[index], PoliticPosition.President);
        }
        break;
      case 1:
      case 3:
      case 6:
        Characters characters = gameState.politicPositions[PoliticPosition.SecondSecretary].Value;
        eventDrawInfo.optionsCount = 1;
        eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
        eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
        eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
        eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
        eventDrawInfo.optionsEnabled[0] = true;
        eventDrawInfo.optionsNames[0] = $" {PoliticUtils.GetPoliticFullName(gameState, characters)} {LanguageManager.inst["events", "events1Answer0"]}";
        eventDrawInfo.optionsNamesAlt[0] = $"<b>{LanguageManager.inst["events", "events1Who0"]} {PoliticUtils.GetPoliticFullName(gameState, characters)}</b>\n{LanguageManager.inst["events", "events1Who1"]}:\n{this.GetCharacterInfo(gameState, characters)}";
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsNamesAlt[0] += CharacterUtils.GetEffectByPerson(gameState, characters, PoliticPosition.President);
        break;
      case 2:
      case 4:
        string[] strArray2 = new string[3];
        eventDrawInfo.optionsCount = 3;
        eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
        eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
        eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
        eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
        for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
        {
          eventDrawInfo.optionsEnabled[index] = true;
          eventDrawInfo.optionsNames[index] = $"{PoliticUtils.GetPoliticFullName(gameState, this.loyal_politics[index])} {LanguageManager.inst["events", "events1Answer0"]}";
          eventDrawInfo.optionsNamesAlt[index] = $"<b>{LanguageManager.inst["events", "events1Who0"]} {PoliticUtils.GetPoliticFullName(gameState, this.loyal_politics[index])}</b>\n{LanguageManager.inst["events", "events1Who1"]}:\n{this.GetCharacterInfo(gameState, this.loyal_politics[index])}";
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsNamesAlt[index] += CharacterUtils.GetEffectByPerson(gameState, this.loyal_politics[index], PoliticPosition.President);
        }
        break;
    }
    eventDrawInfo.eventTitle = LanguageManager.inst["events", "events1Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", "events1Desc"], (object) str2, DoctrineUtils.IsOneParty(gameState) ? (object) partyName.Item2 : (object) LanguageManager.inst["events", "events1RulingParty"], (object) str1, (object) str3, (object) positionStringName, (object) politicFullName, (object) placeOfBurial, (object) str4);
    eventDrawInfo.image = 1;
    return new UnitOfWork[eventDrawInfo.optionsCount];
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    AchievmentUtils.AddAchievementCondition(gameState, 29, gameState.characters[this.character].Age(gameState.date), true);
    gameState.PoliticalPower = 100f;
    int positionNameVariant = PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(PoliticPosition.President));
    string positionStringName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    (string, string) partyName = CountryUtils.GetPartyName(gameState, Countries.USSR, gameState.countries[Countries.USSR].rulingPartyName);
    gameState.presidencyYears = 0;
    if (gameState.activeModificators.ContainsKey(92))
      gameState.activeModificators.Remove(92);
    if (!gameState.activeModificators.ContainsKey(91))
    {
      ModificatorState modificatorState = new ModificatorState()
      {
        endingDate = new DateTime?(gameState.date.AddMonths(12)),
        level = 1
      };
      gameState.activeModificators.Add(91, modificatorState);
    }
    else
    {
      gameState.activeModificators.Remove(91);
      ModificatorState modificatorState = new ModificatorState()
      {
        endingDate = new DateTime?(gameState.date.AddMonths(12)),
        level = 1
      };
      gameState.activeModificators.Add(91, modificatorState);
    }
    Characters? politicPosition;
    switch (positionNameVariant)
    {
      case 0:
        gameState.politicPositions[this.powerful_politics[choice]] = new PoliticPosition?(PoliticPosition.President);
        break;
      case 1:
      case 3:
      case 6:
        PoliticPositionsState politicPositions = gameState.politicPositions;
        politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
        int character = (int) politicPosition.Value;
        PoliticPosition? nullable = new PoliticPosition?(PoliticPosition.President);
        politicPositions[(Characters) character] = nullable;
        break;
      case 2:
      case 4:
        gameState.politicPositions[this.loyal_politics[choice]] = new PoliticPosition?(PoliticPosition.President);
        break;
    }
    GameState gameState1 = gameState;
    politicPosition = gameState.politicPositions[PoliticPosition.President];
    int num = (int) politicPosition.Value;
    gameState1.gameCharacter = (Characters) num;
    gameState.politBuro.Add(gameState.gameCharacter);
    Traits traits = (Traits) (30 + PoliticUtils.GetFactionFromPolitician(gameState, gameState.gameCharacter));
    string politicFullName = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    if (!DoctrineUtils.IsOneParty(gameState) && this.old_trait != traits)
    {
      foreach (Factions factions in (Factions[]) Enum.GetValues(typeof (Factions)))
      {
        gameState.partyStates[factions].playersAlly = false;
        if (gameState.partyStates[factions].type == 3)
        {
          gameState.partyStates[factions].type = HighCouncilUtils.GetLeadingWing(gameState, factions);
          gameState.partyStates[factions].nameType = HighCouncilUtils.GetLeadingWing(gameState, factions);
        }
        if (PoliticUtils.GetFactionFromPolitician(gameState, gameState.gameCharacter) == factions)
          gameState.partyStates[factions].playersAlly = true;
      }
    }
    this.DeleteCharacterFromAllPostinions(gameState, gameState.gameCharacter);
    CountryUtils.RealizeFederalStatesAI(gameState);
    List<ConspiracyInfo> list = gameState.conspiracies.Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (s =>
    {
      Characters? leader = s.leader;
      Characters gameCharacter = gameState.gameCharacter;
      return leader.GetValueOrDefault() == gameCharacter & leader.HasValue;
    })).ToList<ConspiracyInfo>();
    gameState.characters[this.character].status = CharacterInfo.PoliticStatus.Dead;
    foreach (ConspiracyInfo conspiracyInfo in list)
      ConspiracyUtils.EndConspiracy(gameState, conspiracyInfo, false);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events1Result{positionNameVariant}"], (object) politicFullName, (object) positionStringName, (object) partyName.Item1, (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) HighCouncilUtils.GetOfficialParliamentName(gameState, 1, true), (object) HighCouncilUtils.GetOfficialParliamentName(gameState, 4, true));
  }

  private string GetCharacterInfo(GameState gameState, Characters characterIndex)
  {
    string characterInfo = CharacterUtils.GetPoliticDescriptionForLink(gameState, characterIndex).description;
    Traits traits = (Traits) (30 + PoliticUtils.GetFactionFromPolitician(gameState, characterIndex));
    if (!DoctrineUtils.IsOneParty(gameState) && this.old_trait != traits)
      characterInfo = $"{characterInfo}\n{LanguageManager.inst["events", "eventsNewRulingParty"]} {HighCouncilUtils.GetCurrentFactionName(gameState, PoliticUtils.GetFactionFromPolitician(gameState, characterIndex), short_name: true)}";
    return characterInfo;
  }

  private void DeleteCharacterFromAllPostinions(GameState gameState, Characters character)
  {
    for (int position = 0; position < 14 && position != 10; ++position)
    {
      PoliticPosition? politicPosition1 = gameState.politicPositions[character];
      PoliticPosition politicPosition2 = (PoliticPosition) position;
      if (politicPosition1.GetValueOrDefault() == politicPosition2 & politicPosition1.HasValue)
        gameState.politicPositions[(PoliticPosition) position] = new Characters?();
    }
  }

  private string GetPlaceOfBurial(GameState gameState, Characters character)
  {
    EventCompletionState eventCompletionState;
    if (gameState.eventsDone.TryGetValue(88, out eventCompletionState) && eventCompletionState.choice == 1)
      return LanguageManager.inst["events", "events1cemetery_Panteon"];
    if (gameState.doctrines[DoctrineType.CultOfPersonality].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.CultOfPersonality].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.CultOfPersonality].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.TypeOfGovernment].number > 0)
      return LanguageManager.inst["events", "events1cemetery_Kremlin"];
    if (gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.CultOfPersonality].branch == AbstractDoctrine.DoctrineBranchType.BottomRight)
    {
      Countries? puppetOf = gameState.countries[gameState.characters[character].homeLand].puppetOf;
      Countries countries = Countries.USSR;
      if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
        return LanguageManager.inst["events", "events1cemetery_" + gameState.characters[character].homeLand.ToString()];
    }
    return LanguageManager.inst["events", "events1cemetery_Russia"];
  }
}

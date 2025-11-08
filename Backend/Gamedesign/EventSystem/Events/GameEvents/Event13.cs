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

[Event(13)]
public class Event13 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 201,
    startDate = new DateTime(1985, 3, 11),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Dialog
  };
  private string postCall = string.Empty;
  private int[] result_number;
  private ConspiracyInfo conspiracyInfo;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CanBeAddedOnlyManually => true;

  public override bool CheckConditions(GameState gameState)
  {
    ConspiracyInfo conspiracyInfo = gameState.conspiracies.FirstOrDefault<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (cons => cons.status == ConspiracyInfo.ConspiracyStatus.NeedEvent && cons.type == ConspiracyType.ExclusionFromPolitics));
    if (conspiracyInfo != null && conspiracyInfo.leader.HasValue && conspiracyInfo.conspiracyPoliticTarget.HasValue && gameState.characters[conspiracyInfo.leader.Value].status == CharacterInfo.PoliticStatus.Alive && gameState.characters[conspiracyInfo.conspiracyPoliticTarget.Value].status == CharacterInfo.PoliticStatus.Alive)
    {
      Characters? leader = conspiracyInfo.leader;
      Characters gameCharacter1 = gameState.gameCharacter;
      if (!(leader.GetValueOrDefault() == gameCharacter1 & leader.HasValue))
      {
        Characters? conspiracyPoliticTarget = conspiracyInfo.conspiracyPoliticTarget;
        Characters gameCharacter2 = gameState.gameCharacter;
        return !(conspiracyPoliticTarget.GetValueOrDefault() == gameCharacter2 & conspiracyPoliticTarget.HasValue);
      }
    }
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.conspiracyInfo = gameState.conspiracies.FirstOrDefault<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (cons => cons.status == ConspiracyInfo.ConspiracyStatus.NeedEvent && cons.type == ConspiracyType.ExclusionFromPolitics));
    this.postCall = MinisterUtils.GetLeaderCallName(gameState, true);
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.character = this.conspiracyInfo.leader;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title{(DoctrineUtils.IsOneParty(gameState) ? 0 : 1)}"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc{(DoctrineUtils.IsOneParty(gameState) ? 0 : 1)}"], (object) this.postCall, (object) PoliticUtils.GetPoliticFullName(gameState, this.conspiracyInfo.conspiracyPoliticTarget.Value, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    for (int answer = 0; answer < eventDrawInfo.optionsCount; ++answer)
    {
      unitOfWorkArray1[answer] = UnitOfWork.StartCreation();
      unitOfWorkArray2[answer] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter thirdCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
      eventDrawInfo.optionsNames[answer] = this.GetAnswerName(gameState, answer);
      PoliticPosition? politicPosition;
      switch (answer)
      {
        case 0:
          conditionsFormatter.AddPoliticalPowerCondition(gameState, 90, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          textFormatter.AddText(CharacterUtils.GetPoliticDescriptionForLink(gameState, this.conspiracyInfo.conspiracyPoliticTarget.Value).description);
          unitOfWorkArray1[answer].AddPoliticalPower(-90f);
          unitOfWorkArray1[answer].AddFactionLoyalNum(gameState, PoliticUtils.GetFactionFromPolitician(gameState, this.conspiracyInfo.conspiracyPoliticTarget.Value), -10f);
          unitOfWorkArray1[answer].AddDeleteCharacter(gameState, this.conspiracyInfo.conspiracyPoliticTarget.Value, true);
          this.GetConsipracyEffect(gameState, 0, 5, unitOfWorkArray1[answer]);
          this.GetConsipracyEffect(gameState, 1, 8, unitOfWorkArray1[answer]);
          this.GetConsipracyEffect(gameState, 2, -10, unitOfWorkArray1[answer]);
          politicPosition = gameState.politicPositions[this.conspiracyInfo.conspiracyPoliticTarget.Value];
          if (politicPosition.HasValue)
          {
            UnitOfWork unitOfWork = unitOfWorkArray1[answer];
            GameState gameState1 = gameState;
            int character = (int) this.conspiracyInfo.conspiracyPoliticTarget.Value;
            politicPosition = gameState.politicPositions[this.conspiracyInfo.conspiracyPoliticTarget.Value];
            int num = (int) politicPosition.Value;
            string effectByPerson = CharacterUtils.GetEffectByPerson(gameState1, (Characters) character, (PoliticPosition) num);
            unitOfWork.AddText(effectByPerson);
            break;
          }
          break;
        case 1:
          textFormatter.AddText(CharacterUtils.GetPoliticDescriptionForLink(gameState, this.conspiracyInfo.conspiracyPoliticTarget.Value).description);
          unitOfWorkArray1[answer].AddPoliticalPower(-60f);
          unitOfWorkArray1[answer].AddFactionLoyalNum(gameState, PoliticUtils.GetFactionFromPolitician(gameState, this.conspiracyInfo.conspiracyPoliticTarget.Value), -10f);
          unitOfWorkArray1[answer].AddDeleteCharacter(gameState, this.conspiracyInfo.conspiracyPoliticTarget.Value, false);
          this.GetConsipracyEffect(gameState, 0, 5, unitOfWorkArray1[answer]);
          this.GetConsipracyEffect(gameState, 1, 5, unitOfWorkArray1[answer]);
          this.GetConsipracyEffect(gameState, 2, -5, unitOfWorkArray1[answer]);
          break;
        case 2:
          conditionsFormatter.AddPoliticalPowerCondition(gameState, 90, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[answer].AddPoliticLoyalty(10, this.conspiracyInfo.conspiracyPoliticTarget.Value);
          unitOfWorkArray1[answer].AddPoliticalPower(-90f);
          unitOfWorkArray1[answer].AddDeleteCharacter(gameState, this.conspiracyInfo.leader.Value, true);
          textFormatter.AddText(CharacterUtils.GetPoliticDescriptionForLink(gameState, this.conspiracyInfo.leader.Value).description);
          this.GetConsipracyEffect(gameState, 0, -5, unitOfWorkArray1[answer]);
          this.GetConsipracyEffect(gameState, 1, -15, unitOfWorkArray1[answer]);
          break;
        case 3:
          unitOfWorkArray1[answer].AddPoliticalPower(-30f);
          unitOfWorkArray1[answer].AddPoliticLoyalty(5, this.conspiracyInfo.conspiracyPoliticTarget.Value);
          unitOfWorkArray1[answer].AddPoliticPower(-10, this.conspiracyInfo.leader.Value);
          this.GetConsipracyEffect(gameState, 0, -1, unitOfWorkArray1[answer]);
          this.GetConsipracyEffect(gameState, 1, -15, unitOfWorkArray1[answer]);
          break;
      }
      this.EndConspiracy(gameState, unitOfWorkArray1[answer]);
      string.Join("\n", ((IEnumerable<string>) textFormatter.Finalize().Split(new char[1]
      {
        '\n'
      }, StringSplitOptions.RemoveEmptyEntries)).Skip<string>(1));
      eventDrawInfo.optionsConditions[answer] = this.GenerateConditions(conditionsFormatter, secondCondition, thirdCondition);
      eventDrawInfo.optionsEnabled[answer] = this.CheckConditions(conditionsFormatter, secondCondition, thirdCondition);
      eventDrawInfo.optionsNamesAlt[answer] = $"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{EventUtils.FormatColorText(this.GenerateOptionsNamesAlt(unitOfWorkArray1[answer], unitOfWorkArray2[answer]))}";
      if (answer != 3)
      {
        Characters character1 = answer != 2 ? this.conspiracyInfo.conspiracyPoliticTarget.Value : this.conspiracyInfo.leader.Value;
        politicPosition = gameState.politicPositions[character1];
        if (politicPosition.HasValue)
        {
          ref string local = ref eventDrawInfo.optionsNamesAlt[answer];
          string str = local;
          GameState gameState2 = gameState;
          int character2 = (int) character1;
          politicPosition = gameState.politicPositions[character1];
          int num = (int) politicPosition.Value;
          string effectByPerson = CharacterUtils.GetEffectByPerson(gameState2, (Characters) character2, (PoliticPosition) num);
          local = str + effectByPerson;
        }
      }
      unitOfWorkArray1[answer] = this.ConvertDesctiptinonResult(gameState, this.result_number[answer], unitOfWorkArray1[answer], unitOfWorkArray2[answer]);
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) MinisterUtils.GetLeaderCallName(gameState), (object) MinisterUtils.GetLeaderCallName(gameState, true));
  }

  private void EndConspiracy(GameState gameState1, UnitOfWork desc)
  {
    desc.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      this.conspiracyInfo.status = ConspiracyInfo.ConspiracyStatus.EventDone;
      ConspiracyUtils.EndConspiracy(gameState2, this.conspiracyInfo, false);
    }));
  }

  private void GetConsipracyEffect(GameState gameState1, int num, int value, UnitOfWork desc)
  {
    desc.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      string color = num == 0 || num == 3 ? "#C71585" : (value >= 0 ? "#006400" : "#FF0000");
      textFormatter.AddText($"{LanguageManager.inst["events", $"events13Adds{num}"]}: {value:+0.##;-0.##}", color);
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      switch (num)
      {
        case 0:
          using (IEnumerator<KeyValuePair<Characters, CharacterInfo>> enumerator = gameState2.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => this.conspiracyInfo.members.Contains(pol.Key))).GetEnumerator())
          {
            while (enumerator.MoveNext())
              enumerator.Current.Value.Power += (float) value;
            break;
          }
        case 1:
          using (IEnumerator<KeyValuePair<Characters, CharacterInfo>> enumerator = gameState2.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => this.conspiracyInfo.members.Contains(pol.Key))).GetEnumerator())
          {
            while (enumerator.MoveNext())
              enumerator.Current.Value.RelationsToPlayer += (float) value;
            break;
          }
        case 2:
          using (IEnumerator<Characters> enumerator = PoliticUtils.GetPowerfulPoliticians(gameState2, 10).Where<Characters>((Func<Characters, bool>) (pol => !this.conspiracyInfo.members.Contains(pol))).GetEnumerator())
          {
            while (enumerator.MoveNext())
            {
              Characters current = enumerator.Current;
              gameState2.characters[current].RelationsToPlayer += (float) value;
            }
            break;
          }
      }
    }));
  }

  private string GetAnswerName(GameState gameState, int answer)
  {
    switch (answer)
    {
      case 0:
        if (gameState.characters[this.conspiracyInfo.conspiracyPoliticTarget.Value].Age(gameState.date) >= 60 && DoctrineUtils.IsOneParty(gameState))
          return LanguageManager.inst["events", "events13Answer0var0"];
        return gameState.characters[this.conspiracyInfo.conspiracyPoliticTarget.Value].Age(gameState.date) < 60 && DoctrineUtils.IsOneParty(gameState) ? string.Format(LanguageManager.inst["events", "events13Answer0var1"], (object) CountryUtils.GetPartyName(gameState, Countries.USSR, gameState.countries[Countries.USSR].rulingPartyName).Item1) : LanguageManager.inst["events", "events13Answer0var2"];
      case 1:
        return gameState.characters[this.conspiracyInfo.conspiracyPoliticTarget.Value].charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy] > gameState.characters[this.conspiracyInfo.conspiracyPoliticTarget.Value].charLevel[CharacterInfo.PoliticCharacteristic.Thrift] ? LanguageManager.inst["events", "events13Answer1var1"] : LanguageManager.inst["events", "events13Answer1var0"];
      case 2:
        if (gameState.characters[this.conspiracyInfo.leader.Value].Age(gameState.date) >= 60 && DoctrineUtils.IsOneParty(gameState))
          return LanguageManager.inst["events", "events13Answer2var0"];
        return gameState.characters[this.conspiracyInfo.leader.Value].Age(gameState.date) < 60 && DoctrineUtils.IsOneParty(gameState) ? string.Format(LanguageManager.inst["events", "events13Answer2var1"], (object) CountryUtils.GetPartyName(gameState, Countries.USSR, gameState.countries[Countries.USSR].rulingPartyName).Item1) : LanguageManager.inst["events", "events13Answer2var2"];
      case 3:
        return LanguageManager.inst["events", "events13Answer3"];
      default:
        return (string) null;
    }
  }

  private UnitOfWork ConvertDesctiptinonResult(
    GameState gameState,
    int number,
    UnitOfWork desc,
    UnitOfWork desc2,
    bool yes = true)
  {
    if (number > 0 & yes)
      desc = number == 1 ? desc : desc2;
    return desc;
  }

  private string GenerateConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter thirdCondition)
  {
    string conditions = (string) null;
    if (firstCondition.HasConditions && secondCondition.HasConditions && thirdCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2 + secondCondition.Finalize().Item2 + thirdCondition.Finalize().Item2;
    else if (firstCondition.HasConditions && secondCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2 + secondCondition.Finalize().Item2;
    else if (firstCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2;
    else if (secondCondition.HasConditions)
      conditions = secondCondition.Finalize().Item2;
    return conditions;
  }

  private bool CheckConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter thirdCondition)
  {
    if (firstCondition.HasConditions && secondCondition.HasConditions && thirdCondition.HasConditions)
      return firstCondition.Finalize().Item1 && secondCondition.Finalize().Item1 && thirdCondition.Finalize().Item1;
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      return firstCondition.Finalize().Item1 && secondCondition.Finalize().Item1;
    if (firstCondition.HasConditions)
      return firstCondition.Finalize().Item1;
    return !secondCondition.HasConditions || secondCondition.Finalize().Item1;
  }

  private void DoEvent(GameState gameState, int choice)
  {
    if (!this.IfThisEventWasEverDone(gameState))
      this.MarkEventAsDone(gameState, choice);
    else
      gameState.eventsDone[this.Id].choice = choice;
  }

  private string GenerateOptionsNamesAlt(UnitOfWork desc, UnitOfWork desc2)
  {
    string optionsNamesAlt = string.Empty;
    if (desc.HasFormattedTexts && desc2.HasFormattedTexts)
      optionsNamesAlt = $"{optionsNamesAlt}\n<color=blue>{LanguageManager.inst["events", "events77Adds0"]}</color>\n{desc.FinalizeInColor()}\n<color=blue>{LanguageManager.inst["events", "events77Adds1"]}</color>\n{desc2.FinalizeInColor()}\n";
    else if (desc.HasFormattedTexts)
      optionsNamesAlt = $"{optionsNamesAlt}\n{desc.FinalizeInColor()}";
    else if (desc2.HasFormattedTexts)
      optionsNamesAlt = $"{optionsNamesAlt}\n{desc2.FinalizeInColor()}";
    return optionsNamesAlt;
  }
}

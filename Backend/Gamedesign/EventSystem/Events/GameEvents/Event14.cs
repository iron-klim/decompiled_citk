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

[Event(14)]
public class Event14 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 202,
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
    ConspiracyInfo conspiracyInfo = gameState.conspiracies.FirstOrDefault<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (cons => cons.status == ConspiracyInfo.ConspiracyStatus.NeedEvent && cons.type == ConspiracyType.Murder));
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
    this.postCall = MinisterUtils.GetLeaderCallName(gameState, true);
    this.conspiracyInfo = gameState.conspiracies.FirstOrDefault<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (cons => cons.status == ConspiracyInfo.ConspiracyStatus.NeedEvent && cons.type == ConspiracyType.Murder));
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
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter thirdCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"]);
      switch (index)
      {
        case 0:
          conditionsFormatter.AddModifiesActiveCondition(gameState, 82, false);
          textFormatter.AddText(CharacterUtils.GetPoliticDescriptionForLink(gameState, this.conspiracyInfo.conspiracyPoliticTarget.Value).description);
          unitOfWorkArray1[index].AddDeleteCharacter(gameState, this.conspiracyInfo.conspiracyPoliticTarget.Value, true);
          unitOfWorkArray1[index].AddFactionLoyalNum(gameState, PoliticUtils.GetFactionFromPolitician(gameState, this.conspiracyInfo.conspiracyPoliticTarget.Value), -15f);
          if (this.conspiracyInfo.conspiracyPoliticTarget.Value == Characters.Yeltsin)
            unitOfWorkArray1[index].AddAchievementCondition(gameState, 30, 1);
          this.GetConsipracyEffect(gameState, 0, 5, unitOfWorkArray1[index]);
          this.GetConsipracyEffect(gameState, 1, 5, unitOfWorkArray1[index]);
          this.GetConsipracyEffect(gameState, 2, -10, unitOfWorkArray1[index]);
          break;
        case 1:
          conditionsFormatter.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          textFormatter.AddText(CharacterUtils.GetPoliticDescriptionForLink(gameState, this.conspiracyInfo.conspiracyPoliticTarget.Value).description);
          unitOfWorkArray1[index].AddDeleteCharacter(gameState, this.conspiracyInfo.conspiracyPoliticTarget.Value, false);
          unitOfWorkArray1[index].AddPoliticalPower(-100f);
          unitOfWorkArray1[index].AddFactionLoyalNum(gameState, PoliticUtils.GetFactionFromPolitician(gameState, this.conspiracyInfo.conspiracyPoliticTarget.Value), -10f);
          this.GetConsipracyEffect(gameState, 0, -5, unitOfWorkArray1[index]);
          this.GetConsipracyEffect(gameState, 1, -5, unitOfWorkArray1[index]);
          this.GetConsipracyEffect(gameState, 2, -10, unitOfWorkArray1[index]);
          break;
        case 2:
          conditionsFormatter.AddPoliticalPowerCondition(gameState, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          textFormatter.AddText(CharacterUtils.GetPoliticDescriptionForLink(gameState, this.conspiracyInfo.leader.Value).description);
          unitOfWorkArray1[index].AddDeleteCharacter(gameState, this.conspiracyInfo.leader.Value, true);
          unitOfWorkArray1[index].AddPoliticLoyalty(10, this.conspiracyInfo.conspiracyPoliticTarget.Value);
          unitOfWorkArray1[index].AddPoliticalPower(-150f);
          this.GetConsipracyEffect(gameState, 0, -5, unitOfWorkArray1[index]);
          this.GetConsipracyEffect(gameState, 1, -15, unitOfWorkArray1[index]);
          break;
        case 3:
          unitOfWorkArray1[index].AddPoliticLoyalty(5, this.conspiracyInfo.conspiracyPoliticTarget.Value);
          unitOfWorkArray1[index].AddPoliticalPower(-30f);
          unitOfWorkArray1[index].AddPoliticPower(-10, this.conspiracyInfo.leader.Value);
          this.GetConsipracyEffect(gameState, 0, -1, unitOfWorkArray1[index]);
          this.GetConsipracyEffect(gameState, 1, -15, unitOfWorkArray1[index]);
          break;
      }
      this.EndConspiracy(gameState, unitOfWorkArray1[index]);
      string.Join("\n", ((IEnumerable<string>) textFormatter.Finalize().Split(new char[1]
      {
        '\n'
      }, StringSplitOptions.RemoveEmptyEntries)).Skip<string>(1));
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(conditionsFormatter, secondCondition, thirdCondition);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(conditionsFormatter, secondCondition, thirdCondition);
      eventDrawInfo.optionsNamesAlt[index] = $"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{EventUtils.FormatColorText(this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]))}";
      if (index != 3)
      {
        Characters character1 = index != 2 ? this.conspiracyInfo.conspiracyPoliticTarget.Value : this.conspiracyInfo.leader.Value;
        PoliticPosition? politicPosition = gameState.politicPositions[character1];
        if (politicPosition.HasValue)
        {
          ref string local = ref eventDrawInfo.optionsNamesAlt[index];
          string str = local;
          GameState gameState1 = gameState;
          int character2 = (int) character1;
          politicPosition = gameState.politicPositions[character1];
          int num = (int) politicPosition.Value;
          string effectByPerson = CharacterUtils.GetEffectByPerson(gameState1, (Characters) character2, (PoliticPosition) num);
          local = str + effectByPerson;
        }
      }
      unitOfWorkArray1[index] = this.ConvertDesctiptinonResult(gameState, this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray2[index]);
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events14Result{choice}"], (object) MinisterUtils.GetLeaderCallName(gameState), (object) MinisterUtils.GetLeaderCallName(gameState, true));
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

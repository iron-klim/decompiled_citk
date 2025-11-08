using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(191)]
public class Event191 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1989, 5, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private string countryName = string.Empty;
  private string parliamentName = string.Empty;
  private string leaderName = string.Empty;
  private string postName = string.Empty;
  private string rulingPartyName = string.Empty;
  private string postCall = string.Empty;
  private int[] result_number = Array.Empty<int>();

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    EventCompletionState eventCompletionState;
    return PoliticUtils.CheckAllMinisters(gameState) && !this.IfThisEventWasEverDone(gameState) && gameState.currentWars.ContainsKey(Wars.AfganWar) && WarsUtils.GetTotalWarControl(gameState, Wars.AfganWar) > 40 && gameState.eventsDone.TryGetValue(153, out eventCompletionState) && eventCompletionState.choice != 5 && !gameState.eventsDone.ContainsKey(192 /*0xC0*/);
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState1, 4, true);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState1, gameState1.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState1, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState1, gameState1.playerCountry, gameState1.countries[gameState1.playerCountry].rulingPartyName).Item1;
    this.postCall = MinisterUtils.GetLeaderCallName(gameState1, true);
    eventDrawInfo.optionsCount = 3;
    eventDrawInfo.image = this.Id;
    if (!gameState1.eventsDone.ContainsKey(153))
      gameState1.eventsDone.Add(153, new EventCompletionState(1, 0, DateTime.MaxValue, gameState1.date));
    int choice = gameState1.eventsDone[153].choice;
    string str = LanguageManager.inst["events", $"events{this.Id}AfganLeaderName{choice}"];
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall, (object) str);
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
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall, (object) ((IEnumerable<string>) str.Split(new char[2]
      {
        ' ',
        '\t'
      }, StringSplitOptions.RemoveEmptyEntries)).LastOrDefault<string>());
      switch (index)
      {
        case 1:
          unitOfWorkArray1[index].AddIntelligentsiaLoyalty(5f);
          unitOfWorkArray1[index].AddSpecialServicesLoyalty(-5f).AddMilitaryStaffLoyalty(-5f);
          unitOfWorkArray1[index].AddWarMoraleToOurSide(gameState1, 10, Wars.AfganWar);
          unitOfWorkArray1[index].AddWarMoraleToEnemySide(gameState1, -10, Wars.AfganWar);
          unitOfWorkArray1[index].AddPoliticalPower(-50f);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(5f, new List<Traits>()
          {
            Traits.Compromise,
            Traits.Dissident,
            Traits.Intelligent,
            Traits.Atlantophile
          });
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.Uncompromising,
            Traits.StrongArm,
            Traits.Voluntarist
          });
          if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState1, 5f, Country.MilitaryAllianceType.NATO);
          unitOfWorkArray1[index].AddCountryIdeology(gameState1, Countries.Afghanistan, Country.GovernmentType.DemocraticSocialism);
          unitOfWorkArray1[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.countries[Countries.Afghanistan].rulingPartyName = Country.PartyName.None));
          break;
        case 2:
          unitOfWorkArray1[index].AddIntelligentsiaLoyalty(-5f);
          unitOfWorkArray1[index].AddSpecialServicesLoyalty(5f).AddMilitaryStaffLoyalty(5f);
          unitOfWorkArray1[index].AddWarControlToAllRegions(gameState1, 10, Wars.AfganWar, 1);
          unitOfWorkArray1[index].AddWarFactionLoyalty(gameState1, 35, Wars.AfganWar, 2);
          unitOfWorkArray1[index].AddPoliticalPower(-50f);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(5f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.Uncompromising,
            Traits.StrongArm,
            Traits.Voluntarist
          });
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
          {
            Traits.Compromise,
            Traits.Dissident,
            Traits.Intelligent,
            Traits.Atlantophile
          });
          if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState1, -5f, Country.MilitaryAllianceType.NATO);
          unitOfWorkArray1[index].AddCountryIdeology(gameState1, Countries.Afghanistan, Country.GovernmentType.LeftNationalism);
          break;
      }
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(firstCondition, secondCondition);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(firstCondition, secondCondition);
      eventDrawInfo.optionsNamesAlt[index] = this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]);
      unitOfWorkArray1[index] = this.ConvertDesctiptinonResult(gameState1, this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray2[index]);
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    if (choice > 0)
      gameState.eventsDone[153].choice = 3 + choice;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
  }

  private UnitOfWork ConvertDesctiptinonResult(
    GameState gameState,
    int number,
    UnitOfWork desc,
    UnitOfWork desc2)
  {
    if (number > 0)
      desc = number == 1 ? desc : desc2;
    return desc;
  }

  private string GenerateConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    string conditions = (string) null;
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2 + secondCondition.Finalize().Item2;
    else if (firstCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2;
    else if (secondCondition.HasConditions)
      conditions = secondCondition.Finalize().Item2;
    return conditions;
  }

  private bool CheckConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      return firstCondition.Finalize().Item1 && secondCondition.Finalize().Item1;
    if (firstCondition.HasConditions)
      return firstCondition.Finalize().Item1;
    return !secondCondition.HasConditions || secondCondition.Finalize().Item1;
  }

  private string GenerateOptionsNamesAlt(UnitOfWork desc, UnitOfWork desc2)
  {
    string optionsNamesAlt = string.Empty;
    if (desc.HasFormattedTexts && desc2.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n<color=blue>{LanguageManager.inst["events", "events77Adds0"]}</color>\n{desc.FinalizeInColor()}\n<color=blue>{LanguageManager.inst["events", "events77Adds1"]}</color>\n{desc2.FinalizeInColor()}\n";
    else if (desc.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n{desc.FinalizeInColor()}";
    else if (desc2.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n{desc2.FinalizeInColor()}";
    return optionsNamesAlt;
  }
}

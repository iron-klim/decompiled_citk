using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EndingsSystem.Utils;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(121)]
public class Event121 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1987, 10, 21),
    endDate = new DateTime(1991, 10, 1),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Dialog
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState) => false;

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 2;
    eventDrawInfo.character = gameState.politicPositions[PoliticPosition.SecondSecretary];
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) PoliticUtils.GetPoliticFullName(gameState, gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, true));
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
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) PoliticUtils.GetSurname(gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value));
    }
    unitOfWorkArray[0].AddText(LanguageManager.inst["events", $"events{this.Id}Adds0"]);
    unitOfWorkArray[1].AddText(LanguageManager.inst["events", $"events{this.Id}Adds1"]);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].Finalize()}";
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    float num1 = 0.0f;
    float num2 = 0.0f;
    List<Characters> charactersList1 = new List<Characters>();
    List<Characters> charactersList2 = new List<Characters>();
    gameState.activeModificators.Remove(92);
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p =>
    {
      if (p.Key != gameState.gameCharacter)
      {
        int key1 = (int) p.Key;
        Characters? politicPosition = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
        int num3 = (int) politicPosition.Value;
        if (key1 != num3)
        {
          int key2 = (int) p.Key;
          politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
          int num4 = (int) politicPosition.Value;
          if (key2 != num4)
            return p.Value.status == CharacterInfo.PoliticStatus.Alive;
        }
      }
      return false;
    })))
    {
      if ((double) keyValuePair.Key.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules) >= (double) keyValuePair.Key.GetRelationsTo(gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, gameState, GameStateManager.inst.GameRules))
      {
        num1 += keyValuePair.Value.RelationsToPlayer;
        charactersList2.Add(keyValuePair.Key);
      }
      else
      {
        charactersList1.Add(keyValuePair.Key);
        num2 += keyValuePair.Key.GetRelationsTo(gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, gameState, GameStateManager.inst.GameRules);
      }
    }
    List<Characters> powerfulPoliticians = PoliticUtils.GetPowerfulPoliticians(gameState, 15);
    Characters? politicPosition1 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
    int num5 = (int) politicPosition1.Value;
    bool flag = powerfulPoliticians.Contains((Characters) num5) || (double) num1 >= (double) num2;
    int num6 = 0;
    GameState gameState1 = gameState;
    politicPosition1 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
    int character1 = (int) politicPosition1.Value;
    string politicFullName1 = PoliticUtils.GetPoliticFullName(gameState1, (Characters) character1);
    switch (choice)
    {
      case 0:
        if (flag)
        {
          gameState.SpecialServices = 25f;
          gameState.SpecialServicesLoyalty = 25f;
          GameState gameState2 = gameState;
          politicPosition1 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
          int character2 = (int) politicPosition1.Value;
          PoliticUtils.RemovePolitician(gameState2, (Characters) character2);
          if (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopLeft || gameState.doctrines[DoctrineType.TypeOfGovernment].number != 2)
          {
            DoctrineUtils.ChangeDoctrine(gameState, DoctrineType.TypeOfGovernment, 2, AbstractDoctrine.DoctrineBranchType.TopLeft);
            break;
          }
          break;
        }
        num6 = 1;
        EndingsManager.inst.ExecuteEnding(13, gameState);
        break;
      case 1:
        IEnumerable<Characters> powerfullPol = PoliticUtils.GetPowerfulPoliticians(gameState, 15).Where<Characters>((Func<Characters, bool>) (p => p != gameState.gameCharacter));
        float num7 = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => powerfullPol.Contains<Characters>(p.Key))).Average<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (c => c.Value.Power));
        Dictionary<Characters, CharacterInfo> characters = gameState.characters;
        politicPosition1 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
        int key = (int) politicPosition1.Value;
        characters[(Characters) key].Power += 100f;
        gameState.PoliticalPower -= 200f;
        using (List<Characters>.Enumerator enumerator = charactersList1.GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            Characters current = enumerator.Current;
            gameState.characters[current].RelationsToPlayer -= 70f;
            gameState.characters[current].Power += num7 * 0.25f;
          }
          break;
        }
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    string politicFullName2 = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    return string.Format(LanguageManager.inst["events", choice == 0 ? $"events{this.Id}Result{choice}var{num6}" : $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) politicFullName2, (object) politicFullName1);
  }
}

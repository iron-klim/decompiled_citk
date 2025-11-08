using Backend.Gamedesign.ScenarioSettings.Utils;
using Backend.Managers;
using System;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class GameStartUtils
{
  public static ScenarioType ScenarioFromYearAndCountry(Countries country, int year)
  {
    if (country != Countries.USSR)
      throw new NotImplementedException();
    return year == 1985 ? ScenarioType.USSR1985 : ScenarioType.USSR1991;
  }

  public static void LoadGameStateAndGameRulesFromStartSettings(
    ScenarioType scenarioType,
    Difficulty difficulty,
    Characters character,
    bool lastHeroMode,
    Countries country,
    List<Cheats> activatedCheats)
  {
    GameStateManager.inst.LoadStartGameState(scenarioType);
    GameState gameState = GameStateManager.inst.GameState;
    gameState.playerCountry = country;
    gameState.difficulty = difficulty;
    gameState.lastHeroMode = lastHeroMode;
    gameState.guid = Guid.NewGuid();
    gameState.gameCharacter = character;
    gameState.politicPositions[character] = new PoliticPosition?(PoliticPosition.President);
    gameState.activatedCheats = activatedCheats;
  }

  public static void FillInfoAboutCustomCharacter(
    Characters character,
    bool isWoman,
    CharacterInfo.PoliticStatus status,
    string name,
    string surname,
    int pictureNumber,
    HashSet<Traits> traits,
    Dictionary<CharacterInfo.PoliticCharacteristic, int> characteristics,
    int age,
    bool wasEnoughPoints,
    Countries homeland)
  {
    CustomCharacterInfo customCharacterInfo = new CustomCharacterInfo()
    {
      politicName = name,
      politicSurname = surname,
      pictureNumber = pictureNumber,
      wasEnoughPoints = wasEnoughPoints
    };
    GameStateManager.inst.GameState.characters[character] = new CharacterInfo()
    {
      birthDay = GameStateManager.inst.GameState.date.AddYears(-age),
      status = status,
      traits = traits,
      charLevel = characteristics,
      homeLand = homeland,
      customCharacterInfo = customCharacterInfo,
      isWoman = isWoman
    };
  }

  public static void MakeFinalScenarioPreparations()
  {
    GameState gameState = GameStateManager.inst.GameState;
    GameScenario gameScenario = GameStateManager.inst.GameScenario;
    GameRules gameRules = GameStateManager.inst.GameRules;
    ScenarioSettingsManager.inst.GetScenarioSettings(gameState.scenarioType).SetUpScenario(gameState, gameScenario, gameRules);
  }
}

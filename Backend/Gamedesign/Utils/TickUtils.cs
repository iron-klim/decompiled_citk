using Backend.Gamedesign.DecisionsSystem.Utils;
using Backend.Gamedesign.EndingsSystem.Utils;
using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.PseudoModifsSystem.Utils;
using Backend.Managers;
using Backend.Managers.Steam;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class TickUtils
{
  public static bool ProcessTick(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    gameState.date = gameState.date.AddDays(1.0);
    bool flag = false;
    EventUtils.TickEventCompletionsExpirationDates(gameState);
    DoctrineUtils.TickDoctrineTransitions(gameState, gameRules);
    DecisionsManager.TickDecisionTransitions(gameState, gameRules);
    if (gameState.date.Day == 1)
    {
      flag = true;
      StatisticUtils.WriteStatisticBeforeTurn(gameState, gameRules);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Modifs);
      ModifsUtils.TickModifs(gameState);
      PseudoModifsManager.inst.TickPseudoModifs(gameState, gameRules);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Modifs);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Wars);
      WarsUtils.TickWars(gameState, gameRules);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Wars);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.InterInfluence);
      VariablesInfluenceUtils.TickVariablesInfluence(gameState);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.InterInfluence);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.QoL);
      VariablesInfluenceUtils.SetOnQoLInfluence(gameState);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.QoL);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Siloviki);
      VariablesInfluenceUtils.SetSilovikiInfluence(gameState);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Siloviki);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.IPI);
      VariablesInfluenceUtils.SetIPIInfluences(gameState);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.IPI);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Corruption);
      VariablesInfluenceUtils.SetCorruptionInfluences(gameState);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Corruption);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Industry);
      VariablesInfluenceUtils.SetIndustryInfluences(gameState);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Industry);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Boundaries);
      VariablesInfluenceUtils.SetBoundariesInfluences(gameState);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Boundaries);
      DoctrineUtils.TickDoctrines(gameState, gameRules);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Ministers);
      MinisterUtils.TickMinisters(gameState);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Ministers);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Conspiracies);
      ConspiracyUtils.TickConspiracies(gameState);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Conspiracies);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Diplomacy);
      CountryUtils.TickCountries(gameRules, gameState);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Diplomacy);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Factions);
      HighCouncilUtils.TickHighCouncilUtils(gameState);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Factions);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Economy);
      EconomyUtils.TickEconomy(gameState, gameScenario, gameRules);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Economy);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Politics);
      PoliticUtils.TickPolitics(gameState, gameScenario);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Politics);
      StatisticUtils.PrepareStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Science);
      ResearchUtils.TickResearch(gameState);
      StatisticUtils.WriteStatisticValuesChangesSources(gameState, gameRules, StatisticImpactSourceType.Science);
      StatisticUtils.WriteStatisticAfterTurn(gameState, gameRules);
      if ((double) gameState.countries[Countries.USA].RelationshipWithPlayer >= 95.0 && gameState.Defcon < 5)
      {
        ++gameState.Defcon;
        gameState.countries[Countries.USA].RelationshipWithPlayer = 50f;
      }
      int? newEvent = EventManager.inst.GetNewEvent(gameState);
      if (newEvent.HasValue)
        gameState.currentEventsIds.Push((newEvent.Value, false));
    }
    else if (gameState.date.Day == 7 || gameState.date.Day == 15 || gameState.date.Day == 21 || gameState.date.Day == 28)
    {
      if ((double) gameState.countries[Countries.USA].RelationshipWithPlayer >= 95.0 && gameState.Defcon < 5)
      {
        ++gameState.Defcon;
        gameState.countries[Countries.USA].RelationshipWithPlayer = 50f;
      }
      flag = true;
      int? newEvent = EventManager.inst.GetNewEvent(gameState);
      if (newEvent.HasValue)
        gameState.currentEventsIds.Push((newEvent.Value, false));
    }
    int? newCrisisEvent = EventManager.inst.GetNewCrisisEvent(gameState);
    if (newCrisisEvent.HasValue)
    {
      gameState.currentEventsIds.Push((newCrisisEvent.Value, false));
      flag = true;
    }
    int? activeEnding = EndingsManager.inst.GetActiveEnding(gameState);
    if (activeEnding.HasValue)
      EndingsManager.inst.ExecuteEnding(activeEnding.Value, gameState);
    AutoSaveManager.inst.HandleAutoSave(gameState);
    AchievmentsManager.inst.TickGameAchievements(gameState, gameScenario, gameRules);
    return flag;
  }
}

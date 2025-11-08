using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.TraitsSystem.Utils;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class CharacterUtils
{
  public static (string description, string header) GetCharacteristicsDescription(
    CharacterInfo.PoliticCharacteristic characteristic)
  {
    return (LanguageManager.inst["character_creation", characteristic.ToString() + "Desc"], LanguageManager.inst["character_characteristics", characteristic.ToString().ToLower()]);
  }

  public static (string description, string header) GetPoliticDescriptionForLink(
    GameState gameState,
    Characters character)
  {
    CharacterInfo character1 = gameState.characters[character];
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine($"<b>{LanguageManager.inst["events", "Characteristic"]}</b>");
    stringBuilder.AppendLine($"<b>{LanguageManager.inst["events", "events50Adds0"]}:</b> {character1.Age(gameState.date)}");
    if (gameState.politBuro.Contains(character))
    {
      if (DoctrineUtils.IsOneParty(gameState))
        stringBuilder.AppendLine($"<sprite=119><b>{LanguageManager.inst["politics_window", "member_of_politburo"]} {CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1}</b>");
      else
        stringBuilder.AppendLine($"<sprite=119><b>{LanguageManager.inst["politics_window", "member_of_SovBez"]} {CountryUtils.GetCountryName(gameState, gameState.playerCountry, true)}</b>");
    }
    if (gameState.gameCharacter != character)
      stringBuilder.AppendLine($"<b>{LanguageManager.inst["map_type_name", "type4"]}:</b> {character.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules)}/100");
    stringBuilder.AppendLine($"<b>{LanguageManager.inst["conspiracy_desc", "power"]}:</b> {(int) character1.Power} (<sprite=118> {LanguageManager.inst["politics_window", "ranking"]}: {PoliticUtils.GetRankOfPoliticianByPower(gameState, character)})");
    if (character1.desiredPosition.HasValue)
    {
      PoliticPosition? desiredPosition = character1.desiredPosition;
      PoliticPosition? politicPosition = gameState.politicPositions[character];
      if (!(desiredPosition.GetValueOrDefault() == politicPosition.GetValueOrDefault() & desiredPosition.HasValue == politicPosition.HasValue) && character != gameState.gameCharacter)
        stringBuilder.AppendLine($"<b>{LanguageManager.inst["politics_window", "desired_position"]}</b> {PoliticUtils.GetPositionStringName(GameStateManager.inst.GameState, character1.desiredPosition.Value, true)}");
    }
    if (gameState.politicPositions[character].HasValue)
      stringBuilder.AppendLine($"<b>{LanguageManager.inst["politics_window", "current_position"]}</b> {PoliticUtils.GetPositionStringName(gameState, gameState.politicPositions[character].Value, true)}");
    stringBuilder.AppendLine($"<b><sprite=15>{LanguageManager.inst["conditions", "diplomacy"]}</b>: {character1.charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy]}");
    stringBuilder.AppendLine($"<b><sprite=16>{LanguageManager.inst["conditions", "intrigue"]}</b>: {character1.charLevel[CharacterInfo.PoliticCharacteristic.Intrigue]}");
    stringBuilder.AppendLine($"<b><sprite=17>{LanguageManager.inst["conditions", "thrift"]}</b>: {character1.charLevel[CharacterInfo.PoliticCharacteristic.Thrift]}");
    foreach (Traits trait in character1.traits)
      stringBuilder.AppendLine($"<b><sprite={(int) (18 + trait)}>{LanguageManager.inst["trait_titles", $"trait{(int) trait}"]}</b>");
    return (stringBuilder.ToString(), PoliticUtils.GetPoliticFullName(gameState, character));
  }

  public static List<Countries> GetPossibleHomeLands(ScenarioType scenarioType)
  {
    if (scenarioType != ScenarioType.USSR1985 && scenarioType != ScenarioType.USSR1991)
      throw new NotImplementedException();
    return new List<Countries>()
    {
      Countries.Russia,
      Countries.Ukraine,
      Countries.Belorussia,
      Countries.Latvia,
      Countries.Litva,
      Countries.Estonia,
      Countries.Moldavia,
      Countries.Azerbaijan,
      Countries.Georgia,
      Countries.Armenia,
      Countries.Kazakhstan,
      Countries.Kyrgizia,
      Countries.Uzbekistan,
      Countries.Turkmenia,
      Countries.Tajikistan
    };
  }

  public static bool CheckTraitAvaliability(Traits newTrait, HashSet<Traits> selectedTraits)
  {
    return selectedTraits.Count < 4 && !selectedTraits.Any<Traits>((Func<Traits, bool>) (trait => GameStateManager.inst.GameRules.traitsMutualExclusion[trait].Contains(newTrait)));
  }

  public static bool CheckTraitChangeCondition(
    GameState gameState,
    CharacterInfo characterInfo,
    PoliticTraitChangeDescription description,
    Characters character)
  {
    foreach (PoliticTraitChangeDescription.PoliticTraitChangeCondition condition in description.conditions)
    {
      PoliticPosition? politicPosition1 = gameState.politicPositions[character];
      PoliticPosition politicPosition2 = PoliticPosition.President;
      if (!(politicPosition1.GetValueOrDefault() == politicPosition2 & politicPosition1.HasValue))
      {
        if (condition.conditionType == PoliticTraitChangeConditionType.MarketEconomy)
        {
          if (!DoctrineUtils.IsPlannedEconomy(gameState))
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.MultiPartySystem)
        {
          if (!DoctrineUtils.IsOneParty(gameState))
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.HomeCountrySeparated)
        {
          if (gameState.countries[characterInfo.homeLand].puppetType >= Country.PuppetType.PuppetOtherState)
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.Confederated)
        {
          if (gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.StateStructure].number == 0)
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.WeakEconomy)
        {
          if (EconomyUtils.IsPlayersEconomyWeak(gameState))
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.HasPosition)
        {
          politicPosition1 = gameState.politicPositions[character];
          if (politicPosition1.HasValue)
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.HasNoPosition)
        {
          politicPosition1 = gameState.politicPositions[character];
          if (!politicPosition1.HasValue)
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.MarketWeakEconomy)
        {
          if (!DoctrineUtils.IsPlannedEconomy(gameState) && (double) StatisticUtils.GetIPI(gameState) <= 6.0)
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.WeakEconomyAndHasNoPosition)
        {
          if (EconomyUtils.IsPlayersEconomyWeak(gameState))
          {
            politicPosition1 = gameState.politicPositions[character];
            if (!politicPosition1.HasValue)
              return true;
          }
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.MultiParyMarketWeakEconomy)
        {
          if (EconomyUtils.IsPlayersEconomyWeak(gameState) && !DoctrineUtils.IsPlannedEconomy(gameState) && !DoctrineUtils.IsOneParty(gameState))
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.LiberalPresidentAndMajority)
        {
          if (PoliticUtils.GetFactionFromPolitician(gameState, gameState.gameCharacter) == Factions.LiberalDemocracy && HighCouncilUtils.GetLeadingFaction(gameState) == Factions.LiberalDemocracy)
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.NationalPresidentAndMajority)
        {
          if (PoliticUtils.GetFactionFromPolitician(gameState, gameState.gameCharacter) == Factions.NationalLiberal && HighCouncilUtils.GetLeadingFaction(gameState) == Factions.NationalLiberal)
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.StalinistPresidentAndMajority)
        {
          if (PoliticUtils.GetFactionFromPolitician(gameState, gameState.gameCharacter) == Factions.NeoStalinist && HighCouncilUtils.GetLeadingFaction(gameState) == Factions.NeoStalinist)
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.PatriotsPresidentAndMajority)
        {
          if (PoliticUtils.GetFactionFromPolitician(gameState, gameState.gameCharacter) == Factions.SocialPatriot && HighCouncilUtils.GetLeadingFaction(gameState) == Factions.SocialPatriot)
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.ProWesternAndWeakEconomy)
        {
          if (EconomyUtils.IsPlayersEconomyWeak(gameState) && (gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.InternationalTreaties].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.InternationalTreaties].number == 1 || gameState.doctrines[DoctrineType.InternationalDepartment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.doctrines[DoctrineType.InternationalDepartment].number == 1))
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.ProWesternAndAuth)
        {
          if ((double) gameState.FreedomLevel < 50.0 && (gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.InternationalTreaties].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.InternationalTreaties].number == 1 || gameState.doctrines[DoctrineType.InternationalDepartment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.doctrines[DoctrineType.InternationalDepartment].number == 1))
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.AntiWesternAndAuthAndWeakEconomy)
        {
          if (EconomyUtils.IsPlayersEconomyWeak(gameState) && (double) gameState.FreedomLevel < 50.0 && gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Bottom && (gameState.doctrines[DoctrineType.InternationalTreaties].branch != AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.InternationalTreaties].number != 1) && (gameState.doctrines[DoctrineType.InternationalDepartment].branch != AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.InternationalDepartment].number != 1))
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.MultiParyMarketEconomyHasPosition)
        {
          if (EconomyUtils.IsPlayersEconomyWeak(gameState))
          {
            politicPosition1 = gameState.politicPositions[character];
            if (politicPosition1.HasValue && !DoctrineUtils.IsPlannedEconomy(gameState) && !DoctrineUtils.IsOneParty(gameState))
              return true;
          }
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.EventNumberAndVariantNumber)
        {
          EventCompletionState eventCompletionState;
          if (gameState.eventsDone.TryGetValue(condition.parameter, out eventCompletionState) && condition.parameter1 == eventCompletionState.choice)
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.EventNumberAndVariantNumberAndModif)
        {
          EventCompletionState eventCompletionState;
          if (gameState.eventsDone.TryGetValue(condition.parameter, out eventCompletionState) && condition.parameter1 != eventCompletionState.choice && !gameState.activeModificators.ContainsKey(condition.parameter2))
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.ProWesternAndHasNoPosition)
        {
          politicPosition1 = gameState.politicPositions[character];
          if (politicPosition1.HasValue && (gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.InternationalTreaties].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.InternationalTreaties].number == 1 || gameState.doctrines[DoctrineType.InternationalDepartment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.doctrines[DoctrineType.InternationalDepartment].number == 1))
            return true;
        }
        else if (condition.conditionType == PoliticTraitChangeConditionType.ConfederatedAndHasNoPosition)
        {
          politicPosition1 = gameState.politicPositions[character];
          if (politicPosition1.HasValue && gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.StateStructure].number == 0)
            return true;
        }
      }
      else if (condition.conditionType == PoliticTraitChangeConditionType.WeakEconomyAndHDIAndPresident && (double) StatisticUtils.GetHDI(gameState) < 65.0 && EconomyUtils.IsPlayersEconomyWeak(gameState))
        return true;
    }
    return false;
  }

  public static void ChangePoliticsTraits(GameState gameState, GameScenario gameScenario)
  {
    foreach ((CharacterInfo, PoliticTraitChangeDescription, Characters) tuple in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive)).Join<KeyValuePair<Characters, CharacterInfo>, (Characters, PoliticTraitChangeDescription), Characters, (CharacterInfo, PoliticTraitChangeDescription, Characters)>(gameScenario.politicTraitsChangeDescription.SelectMany<KeyValuePair<Characters, List<PoliticTraitChangeDescription>>, (Characters, PoliticTraitChangeDescription)>((Func<KeyValuePair<Characters, List<PoliticTraitChangeDescription>>, IEnumerable<(Characters, PoliticTraitChangeDescription)>>) (descriptors => descriptors.Value.Select<PoliticTraitChangeDescription, (Characters, PoliticTraitChangeDescription)>((Func<PoliticTraitChangeDescription, (Characters, PoliticTraitChangeDescription)>) (list => (descriptors.Key, list))))), (Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key), (Func<(Characters, PoliticTraitChangeDescription), Characters>) (descriptor => descriptor.Key), (Func<KeyValuePair<Characters, CharacterInfo>, (Characters, PoliticTraitChangeDescription), (CharacterInfo, PoliticTraitChangeDescription, Characters)>) ((pol, descriptor) => (pol.Value, descriptor.list, pol.Key))).Where<(CharacterInfo, PoliticTraitChangeDescription, Characters)>((Func<(CharacterInfo, PoliticTraitChangeDescription, Characters), bool>) (items => items.Value.traits.Contains(items.list.oldTrait) && CharacterUtils.CheckTraitChangeCondition(gameState, items.Value, items.list, items.Key))))
    {
      tuple.Item1.traits.Remove(tuple.Item2.oldTrait);
      tuple.Item1.traits.Add(tuple.Item2.newTrait);
    }
  }

  public static string GetEffectByPerson(
    GameState gameState,
    Characters character,
    PoliticPosition politicPosition)
  {
    HashSet<PoliticPosition> politicPositionSet = new HashSet<PoliticPosition>()
    {
      PoliticPosition.SecondSecretary,
      PoliticPosition.ChairmanOfTheCouncilOfMinisters,
      PoliticPosition.ChairmanOfTheSupremeCouncil,
      PoliticPosition.President,
      PoliticPosition.ChairmanOfTheKGB,
      PoliticPosition.MinisterForYouthAffairs
    };
    string empty = string.Empty;
    CharacterInfo character1 = gameState.characters[character];
    foreach (Traits trait in character1.traits)
    {
      switch (trait)
      {
        case Traits.ProSocialPatriot:
        case Traits.ProNeotrotskist:
        case Traits.ProNeostalinist:
        case Traits.ProConservative:
        case Traits.ProModerate:
        case Traits.ProReformist:
        case Traits.ProLiberalDemocrat:
        case Traits.ProNationalDemocrat:
          if (!politicPositionSet.Contains(politicPosition))
            continue;
          break;
      }
      empty += TraitsManager.inst.GetTrait(trait).GetDescription(gameState, character1.charLevel[CharacterInfo.PoliticCharacteristic.Thrift], character1.charLevel[CharacterInfo.PoliticCharacteristic.Intrigue], character1.charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy], new PoliticPosition?(politicPosition), character1.homeLand, PoliticUtils.GetFactionFromPolitician(character1));
    }
    return $"<color=blue>{LanguageManager.inst["trait_titles", "trait_all"]}:</color>\n{EventUtils.ParseAndSortStrings(empty, true)}";
  }
}

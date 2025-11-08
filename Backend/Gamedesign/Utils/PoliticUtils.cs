using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class PoliticUtils
{
  public static string GetPositionURLWiki(
    GameState gameState,
    PoliticPosition position,
    Countries country)
  {
    string str = $"{position}_{country}";
    if (!LanguageManager.inst.CheckItemAvailabilityInCategory("positions_wiki", str))
      return (string) null;
    if (position != PoliticPosition.President || position == PoliticPosition.SecondSecretary && DoctrineUtils.IsOneParty(gameState) || !DoctrineUtils.IsOneParty(gameState))
      return LanguageManager.inst["positions_wiki", str];
    return position == PoliticPosition.President ? LanguageManager.inst["positions_wiki", "GeneralSecretary_USSR"] : LanguageManager.inst["positions_wiki", "VicePresident_USSR"];
  }

  public static (bool isDisplayed, bool isInteractable, string description) GetStopConspiracyButtonStatus(
    GameState gameState,
    Characters character)
  {
    int num = gameState.conspiracies.Any<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (conspiracy =>
    {
      Characters? leader = conspiracy.leader;
      Characters gameCharacter = gameState.gameCharacter;
      if (!(leader.GetValueOrDefault() == gameCharacter & leader.HasValue))
        return false;
      Characters? conspiracyPoliticTarget = conspiracy.conspiracyPoliticTarget;
      Characters characters = character;
      return conspiracyPoliticTarget.GetValueOrDefault() == characters & conspiracyPoliticTarget.HasValue;
    })) ? 1 : 0;
    return (num != 0, num != 0, string.Empty);
  }

  public static (bool isDisplayed, bool isInteractable, string description) GetStartConspiracyButtonStatus(
    GameState gameState,
    Characters character)
  {
    bool flag = gameState.conspiracies.Any<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (conspiracy =>
    {
      Characters? leader = conspiracy.leader;
      Characters gameCharacter = gameState.gameCharacter;
      if (!(leader.GetValueOrDefault() == gameCharacter & leader.HasValue))
        return false;
      Characters? conspiracyPoliticTarget = conspiracy.conspiracyPoliticTarget;
      Characters characters = character;
      return conspiracyPoliticTarget.GetValueOrDefault() == characters & conspiracyPoliticTarget.HasValue;
    }));
    int num = gameState.characters[gameState.gameCharacter].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue] * (gameState.activeModificators.ContainsKey(37) ? 2 : 1);
    return gameState.conspiracies.Count<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (conspiracy =>
    {
      Characters? leader = conspiracy.leader;
      Characters gameCharacter = gameState.gameCharacter;
      return leader.GetValueOrDefault() == gameCharacter & leader.HasValue;
    })) < num ? (!flag, true, string.Empty) : (!flag, false, LanguageManager.inst["conspiracy_desc", "max_conspiracies"]);
  }

  public static (string description, string title) GetPoliticianPolitburoText(
    GameState gameState,
    Characters character)
  {
    string str1 = "#C71585";
    string str2 = "blue";
    string str3 = string.Format(LanguageManager.inst["politics_window", "has_in_politburo"], (object) gameState.politBuro.Count, (object) gameState.membersOfPolitBuro);
    StringBuilder stringBuilder1 = new StringBuilder();
    StringBuilder stringBuilder2 = stringBuilder1.Append("(").Append(str3).Append(")\n<color=").Append(str2).Append(">").Append(LanguageManager.inst["politics_window", "politBuroEffect1"]).Append(":</color>\n<color=").Append(str1).Append(">").Append(LanguageManager.inst["conspiracy_desc", "power"]).Append(": +3\n– ").Append(LanguageManager.inst["politics_window", "politBuroEffect"]).Append("</color>\n<color=").Append(str1).Append(">");
    string format1 = LanguageManager.inst["conditions", "CharLevel"];
    LanguageManager inst1 = LanguageManager.inst;
    CharacterInfo.PoliticCharacteristic politicCharacteristic = CharacterInfo.PoliticCharacteristic.Diplomacy;
    string str4 = politicCharacteristic.ToString().ToLower() ?? "";
    string str5 = inst1["character_characteristics", str4];
    string str6 = string.Format(format1, (object) str5) + ": +0.4\n";
    StringBuilder stringBuilder3 = stringBuilder2.Append(str6);
    string format2 = LanguageManager.inst["conditions", "CharLevel"];
    LanguageManager inst2 = LanguageManager.inst;
    politicCharacteristic = CharacterInfo.PoliticCharacteristic.Thrift;
    string str7 = politicCharacteristic.ToString().ToLower() ?? "";
    string str8 = inst2["character_characteristics", str7];
    string str9 = string.Format(format2, (object) str8) + ": +0.4\n";
    StringBuilder stringBuilder4 = stringBuilder3.Append(str9);
    string format3 = LanguageManager.inst["conditions", "CharLevel"];
    LanguageManager inst3 = LanguageManager.inst;
    politicCharacteristic = CharacterInfo.PoliticCharacteristic.Intrigue;
    string str10 = politicCharacteristic.ToString().ToLower() ?? "";
    string str11 = inst3["character_characteristics", str10];
    string str12 = string.Format(format3, (object) str11) + ": +0.4";
    stringBuilder4.Append(str12).Append("</color>");
    string str13 = stringBuilder1.ToString();
    string str14;
    if (DoctrineUtils.IsOneParty(gameState))
    {
      string str15 = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
      str14 = $"{LanguageManager.inst["politics_window", "member_of_politburo"]} {str15}";
    }
    else
    {
      string countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
      str14 = $"{LanguageManager.inst["politics_window", "member_of_SovBez"]} {countryName}";
    }
    string str16 = str14;
    return (str13, str16);
  }

  public static void TeachButtonPressed(GameState gameState, Characters character)
  {
    gameState.characters[character].teachDayStart = gameState.date;
    gameState.Reserve -= 25;
  }

  public static (bool isEnabled, string description) GetEnterPolitburoButtonStatus(
    GameState gameState,
    Characters character)
  {
    (bool status, string text) = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR).AddAveragePolitburoRelationsToCharacterCondition(gameState, gameState.gameCharacter, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater).AddAverageRelationsToCharacterCondition(gameState, gameState.gameCharacter, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater).AddMinimumPolitburoMembers(gameState, (float) gameState.membersOfPolitBuro / 2f).AddModifiesActiveCondition(gameState, 91, false).Finalize();
    (bool flag, string str1) = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND).AddCondition($"{LanguageManager.inst["politics_window", "has_free_place"]}\n({string.Format(LanguageManager.inst["politics_window", "has_in_politburo"], (object) gameState.politBuro.Count, (object) gameState.membersOfPolitBuro)})", gameState.membersOfPolitBuro > gameState.politBuro.Count).AddCondition(LanguageManager.inst["politics_window", "not_in_politburo"], !gameState.politBuro.Contains(character)).AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCondition(text, status).Finalize();
    string str2 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation().AddPoliticalPower(-100f).AddPoliticLoyality(5, character).Finalize();
    return (flag, $"{str1}{LanguageManager.inst["politics_window", "result"]}\n{str2}");
  }

  public static (bool isEnabled, string description) GetExitPolitburoButtonStatus(
    GameState gameState,
    Characters character)
  {
    (bool status, string text) = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR).AddAveragePolitburoRelationsToCharacterCondition(gameState, character, 40f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less).AddAverageRelationsToCharacterCondition(gameState, character, 40f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less).AddMinimumPolitburoMembers(gameState, (float) gameState.membersOfPolitBuro / 2f).Finalize();
    (bool flag, string str1) = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND).AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddModifiesActiveCondition(gameState, 91, false).AddCondition(text, status).Finalize();
    string str2 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation().AddPoliticalPower(-100f).AddPoliticLoyality(-15, character).Finalize();
    return (flag, $"{str1}{LanguageManager.inst["politics_window", "result"]}\n{str2}");
  }

  public static void EnterPolitburo(GameState gameState, Characters character)
  {
    gameState.PoliticalPower -= 100f;
    gameState.characters[character].RelationsToPlayer += 5f;
    gameState.politBuro.Add(character);
  }

  public static void ExitPolitburo(GameState gameState, Characters character)
  {
    gameState.PoliticalPower -= 100f;
    gameState.characters[character].RelationsToPlayer -= 15f;
    gameState.politBuro.Remove(character);
  }

  public static (string header, string description) GetPositionPopUpText(
    PoliticPosition currentPosition)
  {
    string str1 = LanguageManager.inst["politics_window", "effects"] + ":";
    string str2 = "<sprite=15>" + LanguageManager.inst["character_characteristics", "diplomacy"];
    string str3 = "<sprite=16>" + LanguageManager.inst["character_characteristics", "intrigue"];
    string str4 = "<sprite=17>" + LanguageManager.inst["character_characteristics", "thrift"];
    switch (currentPosition)
    {
      case PoliticPosition.SecondSecretary:
        str1 = $"{str1}\n{str3}\n{str4}";
        break;
      case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
        str1 = $"{str1}\n{str3}\n{str4}\n{LanguageManager.inst["politics_window", "effectsPremierMinister"]}";
        break;
      case PoliticPosition.ForeignSecretary:
      case PoliticPosition.ChairmanOfTheKGB:
      case PoliticPosition.GRU:
        str1 = $"{str1}\n{str2}\n{str3}";
        break;
      case PoliticPosition.MinisterOfFinance:
      case PoliticPosition.MinisterOfAgriculture:
      case PoliticPosition.MinisterOfIndustry:
      case PoliticPosition.MinisterOfEducation:
        str1 = $"{str1}\n{str4}";
        break;
      case PoliticPosition.ChairmanOfTheSupremeCouncil:
        str1 = $"{str1}\n{str2}\n{str3}";
        break;
      case PoliticPosition.MinisterForYouthAffairs:
      case PoliticPosition.MinisterOfInternalAffairs:
      case PoliticPosition.MinisterOfDefense:
        str1 = $"{str1}\n{str3}\n{str4}";
        break;
      case PoliticPosition.President:
        str1 = $"{str1}\n{str2}\n{str3}\n{str4}";
        break;
    }
    return (PoliticUtils.GetPositionStringName(GameStateManager.inst.GameState, currentPosition, true), str1);
  }

  public static string GetSurname(Characters character, bool viceVersa = false, bool addHyperText = false)
  {
    string[] strArray = LanguageManager.inst["politics_names", $"pol{(int) character}"].Split(' ', StringSplitOptions.None);
    return viceVersa ? (!addHyperText ? strArray[0] : $"<link=pol.{character}><sprite=108><b>{strArray[0]}</b></link>") : (!addHyperText ? (strArray.Length > 1 ? strArray[1] : strArray[0]) : $"<link=pol.{character}><sprite=108><b>{$"{(strArray.Length > 1 ? (object) strArray[1] : (object) strArray[0])}"}</b></link>");
  }

  public static string GetPoliticFullName(
    GameState gameState,
    Characters character,
    bool addHyperText = false)
  {
    CharacterInfo character1 = gameState.characters[character];
    return character1.customCharacterInfo == null ? (!addHyperText ? LanguageManager.inst["politics_names", $"pol{(int) character}"] : $"<link=pol.{character}><sprite=108><b>{LanguageManager.inst["politics_names", $"pol{(int) character}"]}</b></link>") : (!addHyperText ? $"{character1.customCharacterInfo.politicName} {character1.customCharacterInfo.politicSurname}" : $"<link=pol.{character}><sprite=108><b>{$"{character1.customCharacterInfo.politicName} {character1.customCharacterInfo.politicSurname}"}</b></link>");
  }

  public static bool IfPositionPossible(this GameState gameState, PoliticPosition position)
  {
    return position != PoliticPosition.ChairmanOfTheSupremeCouncil || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch != AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch != AbstractDoctrine.DoctrineBranchType.Central;
  }

  public static bool AreAllPoliticalPositionsFilled(GameState gameState)
  {
    foreach (PoliticPosition position in Enum.GetValues(typeof (PoliticPosition)).Cast<PoliticPosition>())
    {
      if (gameState.IfPositionPossible(position) && !gameState.politicPositions[position].HasValue)
        return false;
    }
    return true;
  }

  public static string GetAdditionalPoliticianPositions(
    this GameState gameState,
    Characters character)
  {
    StringBuilder stringBuilder = new StringBuilder();
    string str = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    string officialParliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState, 1, true);
    string countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    int positionNameVariant = PoliticUtils.GetPositionNameVariant(gameState, gameState.politicPositions[character]);
    DoctrineState doctrine = gameState.doctrines[DoctrineType.ChambersOfParliament];
    PoliticPosition? politicPosition = gameState.politicPositions[character];
    if (politicPosition.HasValue && politicPosition.GetValueOrDefault() == PoliticPosition.President)
    {
      switch (positionNameVariant)
      {
        case 0:
          if (gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Central)
          {
            if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine.number == 1)
            {
              stringBuilder.Append(string.Format(LanguageManager.inst["politic_position_name", "pos10_3_USSR"], (object) countryName, (object) officialParliamentName, (object) str) ?? "");
              break;
            }
            stringBuilder.Append(string.Format(LanguageManager.inst["politic_position_name", "pos10_2_USSR"], (object) countryName, (object) officialParliamentName, (object) str) ?? "");
            break;
          }
          break;
        case 1:
        case 4:
          stringBuilder.Append(string.Format(LanguageManager.inst["politic_position_name", "pos10_0_USSR"], (object) countryName, (object) officialParliamentName, (object) str));
          if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine.number == 1)
          {
            stringBuilder.Append(", " + string.Format(LanguageManager.inst["politic_position_name", "pos10_3_USSR"], (object) countryName, (object) officialParliamentName, (object) str));
            break;
          }
          stringBuilder.Append(", " + string.Format(LanguageManager.inst["politic_position_name", "pos10_2_USSR"], (object) countryName, (object) officialParliamentName, (object) str));
          break;
        case 2:
        case 3:
          stringBuilder.Append(string.Format(LanguageManager.inst["politic_position_name", "pos10_0_USSR"], (object) countryName, (object) officialParliamentName, (object) str));
          break;
        case 6:
          stringBuilder.Append(string.Format(LanguageManager.inst["politic_position_name", "pos10_0_USSR"], (object) countryName, (object) officialParliamentName, (object) str));
          if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine.number == 1)
          {
            stringBuilder.Append(", " + string.Format(LanguageManager.inst["politic_position_name", "pos10_3_USSR"], (object) countryName, (object) officialParliamentName, (object) str));
            break;
          }
          stringBuilder.Append(", " + string.Format(LanguageManager.inst["politic_position_name", "pos10_2_USSR"], (object) countryName, (object) officialParliamentName, (object) str));
          break;
      }
    }
    return stringBuilder.ToString();
  }

  public static int GetPositionNameVariant(GameState gameState, PoliticPosition? position)
  {
    PoliticPosition? nullable1 = position;
    PoliticPosition politicPosition1 = PoliticPosition.SecondSecretary;
    if (nullable1.GetValueOrDefault() == politicPosition1 & nullable1.HasValue)
    {
      if (gameState.activeModificators.ContainsKey(53))
        return 6;
      if (DoctrineUtils.IsOneParty(gameState))
      {
        if (gameState.doctrines[DoctrineType.LegislationLaw].number > 0 || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch != AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch != AbstractDoctrine.DoctrineBranchType.Central)
          return 0;
        return gameState.doctrines[DoctrineType.ChambersOfParliament].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.ChambersOfParliament].number == 1 ? 3 : 2;
      }
      return gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom ? 4 : 1;
    }
    PoliticPosition? nullable2 = position;
    PoliticPosition politicPosition2 = PoliticPosition.ChairmanOfTheCouncilOfMinisters;
    if (nullable2.GetValueOrDefault() == politicPosition2 & nullable2.HasValue)
    {
      if (DoctrineUtils.IsOneParty(gameState))
        return 0;
      return gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Central ? 2 : 1;
    }
    PoliticPosition? nullable3 = position;
    PoliticPosition politicPosition3 = PoliticPosition.ChairmanOfTheSupremeCouncil;
    if (nullable3.GetValueOrDefault() == politicPosition3 & nullable3.HasValue)
    {
      if (gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 1)
        return 1;
      return gameState.doctrines[DoctrineType.ChambersOfParliament].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.ChambersOfParliament].number == 1 || !DoctrineUtils.IsOneParty(gameState) ? 2 : 0;
    }
    PoliticPosition? nullable4 = position;
    PoliticPosition politicPosition4 = PoliticPosition.ChairmanOfTheKGB;
    if (nullable4.GetValueOrDefault() == politicPosition4 & nullable4.HasValue)
      return gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Central ? 2 : 0;
    PoliticPosition? nullable5 = position;
    PoliticPosition politicPosition5 = PoliticPosition.MinisterForYouthAffairs;
    if (nullable5.GetValueOrDefault() == politicPosition5 & nullable5.HasValue)
    {
      if (DoctrineUtils.IsOneParty(gameState) && gameState.partyStates.Any<KeyValuePair<Factions, MultiPartyClass>>((Func<KeyValuePair<Factions, MultiPartyClass>, bool>) (f => f.Value.nameType == 3)))
        return 0;
      return gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopRight && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 1 || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.doctrines[DoctrineType.TypeOfGovernment].number == 0 ? 2 : 1;
    }
    PoliticPosition? nullable6 = position;
    PoliticPosition politicPosition6 = PoliticPosition.President;
    if (nullable6.GetValueOrDefault() == politicPosition6 & nullable6.HasValue)
    {
      if (gameState.activeModificators.ContainsKey(53))
        return 6;
      if (DoctrineUtils.IsOneParty(gameState))
      {
        if (gameState.doctrines[DoctrineType.LegislationLaw].number > 0 || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch != AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch != AbstractDoctrine.DoctrineBranchType.Central)
          return 0;
        return gameState.doctrines[DoctrineType.ChambersOfParliament].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.ChambersOfParliament].number == 1 ? 3 : 2;
      }
      return gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom ? 4 : 1;
    }
    PoliticPosition? nullable7 = position;
    PoliticPosition politicPosition7 = PoliticPosition.MinisterOfFinance;
    if (!(nullable7.GetValueOrDefault() == politicPosition7 & nullable7.HasValue))
      return 0;
    return DoctrineUtils.IsPlannedEconomy(gameState) ? 3 : 4;
  }

  public static string GetPositionStringName(
    GameState gameState,
    PoliticPosition position,
    bool addCountryPosition = false)
  {
    return LanguageManager.inst.CheckItemAvailabilityInCategory("politic_position_name", $"pos{(int) position}_{PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(position))}_{gameState.playerCountry}") & addCountryPosition ? string.Format(LanguageManager.inst["politic_position_name", $"pos{(int) position}_{PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(position))}_{gameState.playerCountry}"], (object) HighCouncilUtils.GetOfficialParliamentName(gameState, 1, true), (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1) : LanguageManager.inst["politic_position_name", $"pos{(int) position}_{PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(position))}"];
  }

  public static void TickPolitics(GameState gameState, GameScenario gameScenario)
  {
    PoliticUtils.DeathOfPoliticians(gameState);
    CharacterUtils.ChangePoliticsTraits(gameState, gameScenario);
    PoliticUtils.RemovePoliticsFromImpossiblePositions(gameState);
    float avgPowOf25 = PoliticUtils.GetPowerfulPoliticians(gameState, 25).Average<Characters>((Func<Characters, float>) (c => gameState.characters[c].Power));
    foreach (KeyValuePair<Characters, CharacterInfo> character in gameState.characters)
    {
      PoliticUtils.TickSupport(gameState, character.Value);
      PoliticUtils.AddPolitburoCharactersSupport(gameState, character.Key, avgPowOf25);
      PoliticUtils.TickSuppress(gameState, character.Value);
      PoliticUtils.TickSurveillance(gameState, character.Value);
      PoliticUtils.TickTeachButton(gameState, character.Value);
      PoliticUtils.ChangeNumberofIlnessMonths(character.Value);
      PoliticUtils.ChangeStress(character.Value);
      PoliticPosition? politicPosition1 = gameState.politicPositions[character.Key];
      PoliticPosition politicPosition2 = PoliticPosition.President;
      if (politicPosition1.GetValueOrDefault() == politicPosition2 & politicPosition1.HasValue)
      {
        character.Value.underSurveillance = false;
        character.Value.underSuppress = false;
        character.Value.underSupport = false;
      }
    }
    PoliticUtils.TickExp(gameState);
    PoliticUtils.SetBotsPolitPower(gameState);
    if (gameState.date.Month != 1)
      return;
    ++gameState.presidencyYears;
  }

  public static void ChangeStress(CharacterInfo charInfo)
  {
    int num = charInfo.traits.Count<Traits>((Func<Traits, bool>) (t => t == Traits.Compromise || t == Traits.Partocrat || t == Traits.ConspiracyTheorist || t == Traits.Maoist || t == Traits.Dissident || t == Traits.Schemer || t == Traits.Hedonist));
    charInfo.Stress -= (float) (charInfo.charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy] + charInfo.charLevel[CharacterInfo.PoliticCharacteristic.Intrigue] + num + 1) * 2f;
    if (!charInfo.underSurveillance)
      return;
    charInfo.Stress += 10f;
  }

  private static void ChangeNumberofIlnessMonths(CharacterInfo charInfo)
  {
    --charInfo.monthsOfIllness;
  }

  private static void ChangeCharLevel(CharacterInfo charInfo)
  {
    foreach (CharacterInfo.PoliticCharacteristic key in (CharacterInfo.PoliticCharacteristic[]) Enum.GetValues(typeof (CharacterInfo.PoliticCharacteristic)))
    {
      if ((double) charInfo.charExp[key] >= 100.0 && charInfo.charLevel[key] < 5)
      {
        charInfo.charLevel[key]++;
        charInfo.charExp[key] = 0.0f;
      }
    }
  }

  private static void ChangeCharExp(
    GameState gameState,
    Characters charKey,
    CharacterInfo charInfo)
  {
    Dictionary<CharacterInfo.PoliticCharacteristic, float> dictionary = new Dictionary<CharacterInfo.PoliticCharacteristic, float>()
    {
      {
        CharacterInfo.PoliticCharacteristic.Diplomacy,
        0.0f
      },
      {
        CharacterInfo.PoliticCharacteristic.Intrigue,
        0.0f
      },
      {
        CharacterInfo.PoliticCharacteristic.Thrift,
        0.0f
      }
    };
    PoliticPosition? politicPosition = gameState.politicPositions[charKey];
    if (politicPosition.HasValue)
    {
      switch (politicPosition.GetValueOrDefault())
      {
        case PoliticPosition.SecondSecretary:
          dictionary[CharacterInfo.PoliticCharacteristic.Intrigue] += 2f;
          ++dictionary[CharacterInfo.PoliticCharacteristic.Diplomacy];
          ++dictionary[CharacterInfo.PoliticCharacteristic.Thrift];
          break;
        case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
          ++dictionary[CharacterInfo.PoliticCharacteristic.Intrigue];
          ++dictionary[CharacterInfo.PoliticCharacteristic.Diplomacy];
          dictionary[CharacterInfo.PoliticCharacteristic.Thrift] += 2f;
          break;
        case PoliticPosition.ForeignSecretary:
          dictionary[CharacterInfo.PoliticCharacteristic.Diplomacy] += 4f;
          break;
        case PoliticPosition.MinisterOfFinance:
          dictionary[CharacterInfo.PoliticCharacteristic.Thrift] += 4f;
          break;
        case PoliticPosition.ChairmanOfTheSupremeCouncil:
          dictionary[CharacterInfo.PoliticCharacteristic.Intrigue] += 1.5f;
          dictionary[CharacterInfo.PoliticCharacteristic.Diplomacy] += 1.5f;
          ++dictionary[CharacterInfo.PoliticCharacteristic.Thrift];
          break;
        case PoliticPosition.ChairmanOfTheKGB:
          dictionary[CharacterInfo.PoliticCharacteristic.Intrigue] += 2f;
          dictionary[CharacterInfo.PoliticCharacteristic.Diplomacy] += 2f;
          break;
        case PoliticPosition.MinisterOfAgriculture:
          dictionary[CharacterInfo.PoliticCharacteristic.Thrift] += 4f;
          break;
        case PoliticPosition.MinisterOfIndustry:
          dictionary[CharacterInfo.PoliticCharacteristic.Thrift] += 4f;
          break;
        case PoliticPosition.MinisterOfEducation:
          dictionary[CharacterInfo.PoliticCharacteristic.Thrift] += 2f;
          dictionary[CharacterInfo.PoliticCharacteristic.Intrigue] += 2f;
          break;
        case PoliticPosition.MinisterForYouthAffairs:
          dictionary[CharacterInfo.PoliticCharacteristic.Thrift] += 2f;
          dictionary[CharacterInfo.PoliticCharacteristic.Intrigue] += 2f;
          break;
        case PoliticPosition.President:
          dictionary[CharacterInfo.PoliticCharacteristic.Intrigue] += 2f;
          ++dictionary[CharacterInfo.PoliticCharacteristic.Diplomacy];
          ++dictionary[CharacterInfo.PoliticCharacteristic.Thrift];
          break;
        case PoliticPosition.MinisterOfInternalAffairs:
          dictionary[CharacterInfo.PoliticCharacteristic.Thrift] += 2f;
          dictionary[CharacterInfo.PoliticCharacteristic.Intrigue] += 2f;
          break;
        case PoliticPosition.MinisterOfDefense:
          dictionary[CharacterInfo.PoliticCharacteristic.Intrigue] += 2f;
          dictionary[CharacterInfo.PoliticCharacteristic.Thrift] += 2f;
          break;
        case PoliticPosition.GRU:
          dictionary[CharacterInfo.PoliticCharacteristic.Diplomacy] += 2f;
          dictionary[CharacterInfo.PoliticCharacteristic.Thrift] += 2f;
          break;
      }
    }
    else if (gameState.politBuro.Contains(charKey))
    {
      dictionary[CharacterInfo.PoliticCharacteristic.Intrigue] += 0.4f;
      dictionary[CharacterInfo.PoliticCharacteristic.Diplomacy] += 0.4f;
      dictionary[CharacterInfo.PoliticCharacteristic.Thrift] += 0.4f;
    }
    else
    {
      foreach (CharacterInfo.PoliticCharacteristic key in (CharacterInfo.PoliticCharacteristic[]) Enum.GetValues(typeof (CharacterInfo.PoliticCharacteristic)))
      {
        if ((double) charInfo.charExp[key] >= 1.0)
          --charInfo.charExp[key];
      }
      return;
    }
    float num = charInfo.Age(gameState.date) < 55 ? 1.25f : (charInfo.Age(gameState.date) > 60 ? 0.9f : 1f);
    foreach (KeyValuePair<CharacterInfo.PoliticCharacteristic, float> keyValuePair in dictionary)
    {
      if ((double) keyValuePair.Value != 0.0)
        charInfo.charExp[keyValuePair.Key] += keyValuePair.Value * num;
    }
  }

  private static void TickExp(GameState gameState)
  {
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive)))
    {
      PoliticUtils.ChangeCharExp(gameState, keyValuePair.Key, keyValuePair.Value);
      PoliticUtils.ChangeCharLevel(keyValuePair.Value);
    }
  }

  private static void SetBotsPolitPower(GameState gameState)
  {
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter)))
    {
      int num1 = keyValuePair.Value.Age(gameState.date);
      float num2 = (float) ((double) ((float) (keyValuePair.Value.charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy] - 3) + (float) (keyValuePair.Value.charLevel[CharacterInfo.PoliticCharacteristic.Intrigue] - 1)) + (num1 < 81 ? (double) (num1 - 60) / 10.0 : (double) (80 /*0x50*/ - num1)) + (double) keyValuePair.Value.traits.Where<Traits>((Func<Traits, bool>) (t => t == Traits.Peoplefavorite || t == Traits.Partocrat || t == Traits.Schemer)).Count<Traits>() / 2.0 + (double) keyValuePair.Value.traits.Where<Traits>((Func<Traits, bool>) (t => t == Traits.Compromise || t == Traits.StrongArm || t == Traits.EffectiveManager)).Count<Traits>() / 10.0 - (double) keyValuePair.Value.traits.Where<Traits>((Func<Traits, bool>) (t => t == Traits.ConspiracyTheorist || t == Traits.Maoist || t == Traits.Dissident)).Count<Traits>() - (double) keyValuePair.Value.traits.Where<Traits>((Func<Traits, bool>) (t => t == Traits.Uncompromising || t == Traits.Idealist || t == Traits.Unambitious)).Count<Traits>() / 2.0);
      keyValuePair.Value.Power += num2 / 2f;
      if (keyValuePair.Value.Age(gameState.date) > 80 /*0x50*/)
        keyValuePair.Value.Stress += (float) (80 /*0x50*/ - num1);
    }
  }

  public static float MaxAge(GameState gameState, KeyValuePair<Characters, CharacterInfo> politic)
  {
    int num1 = politic.Value.Age(gameState.date);
    PoliticPosition? politicPosition = gameState.politicPositions[politic.Key];
    double num2 = 63.0 + (double) gameState.HealthCare / 10.0 + (double) politic.Value.charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy] * 2.0 + (double) politic.Value.charLevel[CharacterInfo.PoliticCharacteristic.Thrift] * 3.0 + (double) -politic.Value.charLevel[CharacterInfo.PoliticCharacteristic.Intrigue];
    PoliticPosition? nullable1 = politicPosition;
    PoliticPosition? nullable2;
    double num3;
    if (!(10 == (int) nullable1.GetValueOrDefault() & nullable1.HasValue))
    {
      nullable2 = politicPosition;
      num3 = 0 == (int) nullable2.GetValueOrDefault() & nullable2.HasValue ? -1.0 : (politicPosition.HasValue ? -4.0 : -6.0);
    }
    else
      num3 = 1.5 + (!gameState.IfPositionPossible(PoliticPosition.SecondSecretary) ? 1.0 : 0.0) + (!gameState.IfPositionPossible(PoliticPosition.ChairmanOfTheSupremeCouncil) ? -1.0 : 0.0);
    double num4 = num2 - num3 + (double) (politic.Value.traits.Where<Traits>((Func<Traits, bool>) (trait => trait == Traits.Ascetic || trait == Traits.Unambitious || trait == Traits.Compromise || trait == Traits.Partocrat)).Count<Traits>() * 5) - (double) (politic.Value.traits.Where<Traits>((Func<Traits, bool>) (trait => trait == Traits.Schemer || trait == Traits.Uncompromising || trait == Traits.StrongArm || trait == Traits.Radical)).Count<Traits>() * 3);
    double num5;
    if (politic.Value.monthsOfIllness <= 0)
    {
      num5 = 0.0;
    }
    else
    {
      nullable2 = politicPosition;
      num5 = 2.5 + (10 == (int) nullable2.GetValueOrDefault() & nullable2.HasValue ? 5.0 : 0.0);
    }
    float num6 = (float) (num4 - num5);
    if (gameState.politBuro.Contains(politic.Key))
      --num6;
    if (num1 > 80 /*0x50*/)
      num6 -= (float) (num1 - 80 /*0x50*/) / 2f;
    return num6;
  }

  private static void DeathOfPoliticians(GameState gameState)
  {
    foreach (KeyValuePair<Characters, CharacterInfo> politic in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive || pol.Value.status == CharacterInfo.PoliticStatus.Immigrant)))
    {
      if (politic.Key != gameState.gameCharacter || !gameState.activeModificators.ContainsKey(91))
      {
        float num = PoliticUtils.MaxAge(gameState, politic);
        if ((double) politic.Value.AgePlus(gameState.date) > (double) num)
        {
          Characters? politicPosition = gameState.politicPositions[PoliticPosition.President];
          Characters key = politic.Key;
          if (politicPosition.GetValueOrDefault() == key & politicPosition.HasValue || gameState.gameCharacter == politic.Key)
          {
            PoliticUtils.AddNewAvailablePolitician(gameState);
            EventManager.inst.ProccessEventImmediately(gameState, 1, false);
          }
          else
            PoliticUtils.RemovePolitician(gameState, politic.Key);
        }
      }
    }
  }

  public static List<Characters> GetPowerfulPoliticians(GameState gameState, int num)
  {
    return gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter)).OrderByDescending<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Value.Power)).Take<KeyValuePair<Characters, CharacterInfo>>(num).Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key)).ToList<Characters>();
  }

  public static List<Characters> GetPowerfulPoliticiansByAge(
    GameState gameState,
    int num,
    CharacterInfo main,
    bool older = false)
  {
    return gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && PoliticUtils.GetAgeDiffPoliticians(gameState, main, pol.Value, older) && pol.Key != gameState.gameCharacter)).OrderByDescending<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Value.Power)).Take<KeyValuePair<Characters, CharacterInfo>>(num).Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key)).ToList<Characters>();
  }

  public static bool GetAgeDiffPoliticians(
    GameState gameState,
    CharacterInfo main,
    CharacterInfo second,
    bool older = false)
  {
    return !older ? second.Age(gameState.date) < main.Age(gameState.date) : second.Age(gameState.date) > main.Age(gameState.date);
  }

  public static float GetAverageLoyaltyOfPoliticians(
    GameState gameState,
    Factions fac,
    GameRules gameRules)
  {
    List<Characters> list = PoliticUtils.GetPoliticiansFromFaction(gameState, fac).ToList<Characters>();
    return list.Count == 0 ? 0.0f : list.Average<Characters>((Func<Characters, float>) (p => p.GetRelationsTo(gameState.gameCharacter, gameState, gameRules)));
  }

  public static List<Characters> GetPoliticiansFromFaction(GameState gameState, Factions fac)
  {
    return gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Key != gameState.gameCharacter && pol.Value.status == CharacterInfo.PoliticStatus.Alive && PoliticUtils.GetFactionFromPolitician(gameState, pol.Key) == fac)).Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key)).ToList<Characters>();
  }

  public static List<Characters> GetLoyalPoliticians(GameState gameState, int num)
  {
    return gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter)).OrderByDescending<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Key.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules))).Take<KeyValuePair<Characters, CharacterInfo>>(num).Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key)).ToList<Characters>();
  }

  public static int CountPoliticiansFromFaction(GameState gameState, Factions fac)
  {
    return gameState.characters.Count<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Key != gameState.gameCharacter && pol.Value.status == CharacterInfo.PoliticStatus.Alive && PoliticUtils.GetFactionFromPolitician(gameState, pol.Key) == fac));
  }

  public static List<Characters> GetPowerfulPoliticiansFromFaction(
    GameState gameState,
    Factions faction,
    int num)
  {
    Traits needTrate = (Traits) (30 + faction);
    return gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter && pol.Value.traits.Contains(needTrate))).OrderByDescending<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Value.Power)).Take<KeyValuePair<Characters, CharacterInfo>>(num).Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key)).ToList<Characters>();
  }

  public static List<Characters> GetWeakPoliticiansFromFaction(
    GameState gameState,
    Factions faction,
    int num)
  {
    Traits needTrate = (Traits) (30 + faction);
    return gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter && !gameState.politicPositions[pol.Key].HasValue && pol.Value.traits.Contains(needTrate))).OrderBy<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Value.Power)).Take<KeyValuePair<Characters, CharacterInfo>>(num).Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key)).ToList<Characters>();
  }

  public static List<Characters> GetWeakPoliticians(GameState gameState, int num)
  {
    return gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter && !gameState.politicPositions[pol.Key].HasValue)).OrderBy<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Value.Power)).Take<KeyValuePair<Characters, CharacterInfo>>(num).Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key)).ToList<Characters>();
  }

  public static int GetRankOfPoliticianByPower(GameState gameState, Characters character)
  {
    if (gameState.characters[character].status != CharacterInfo.PoliticStatus.Alive)
      return 0;
    double power = (double) gameState.characters[character].Power;
    return 1 + gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Value.status == CharacterInfo.PoliticStatus.Alive)).OrderByDescending<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (p => p.Value.Power)).ToList<KeyValuePair<Characters, CharacterInfo>>().FindIndex((Predicate<KeyValuePair<Characters, CharacterInfo>>) (c => c.Key == character));
  }

  public static void ChangePoliticianPowerByFaction(
    GameState gameState,
    Factions faction,
    float num)
  {
    Traits needTrate = (Traits) (30 + faction);
    if (!PoliticUtils.IsFactionHasAlivePolicitian(gameState, faction))
      return;
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter && pol.Value.traits.Contains(needTrate))))
      keyValuePair.Value.Power += num;
  }

  public static void ChangeLoyalByFaction(GameState gameState, Factions faction, float num)
  {
    Traits needTrate = (Traits) (30 + faction);
    if (!PoliticUtils.IsFactionHasAlivePolicitian(gameState, faction))
      return;
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter && pol.Value.traits.Contains(needTrate))))
      keyValuePair.Value.RelationsToPlayer += num;
  }

  public static void ChangeLoyalByTrait(GameState gameState, Traits trait, float num)
  {
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter && pol.Value.traits.Contains(trait))))
      keyValuePair.Value.RelationsToPlayer += num;
  }

  public static void ChangePoliticalPowerByTrait(GameState gameState, Traits trait, float num)
  {
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter && pol.Value.traits.Contains(trait))))
      keyValuePair.Value.Power += num;
  }

  public static bool IsFactionHasAlivePolicitian(GameState gameState, Factions faction)
  {
    Traits needTrate = (Traits) (30 + faction);
    return gameState.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter && pol.Value.traits.Contains(needTrate)));
  }

  public static bool IsFactionHasNotPresentedPolicitian(GameState gameState, Factions faction)
  {
    Traits needTrate = (Traits) (30 + faction);
    return gameState.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.NotPresented && pol.Key != gameState.gameCharacter && pol.Value.traits.Contains(needTrate)));
  }

  public static Factions GetFactionFromPolitician(GameState gameState, Characters character)
  {
    return PoliticUtils.GetFactionFromPolitician(gameState.characters[character]);
  }

  public static Factions GetFactionFromPolitician(CharacterInfo charInfo)
  {
    return PoliticUtils.GetFactionFromTrait(charInfo.traits.First<Traits>((Func<Traits, bool>) (trait => trait >= Traits.ProSocialPatriot && trait <= Traits.ProNationalDemocrat)));
  }

  public static Factions GetFactionFromTrait(Traits trait)
  {
    if (trait < Traits.ProSocialPatriot || trait > Traits.ProNationalDemocrat)
      throw new ArgumentException("Недопустимые аргументы метода: " + trait.ToString());
    return (Factions) (trait - 30);
  }

  public static bool IsInFactionRange(
    CharacterInfo charInfo,
    Factions a,
    Factions b,
    bool include = false)
  {
    return PoliticUtils.IsInFactionRange(PoliticUtils.GetFactionFromPolitician(charInfo), a, b, include);
  }

  public static bool IsInFactionRange(Factions n, Factions a, Factions b, bool include = false)
  {
    return !include ? n > a && n < b : n >= a && n <= b;
  }

  public static int GetFactionDistance(Factions fac1, Factions fac2)
  {
    int length = Enum.GetValues(typeof (Factions)).Length;
    return Mathf.Min(Mathf.Abs(fac1 - fac2), (int) (length - fac1 + (int) fac2), (int) (length - fac2 + (int) fac1));
  }

  public static int GetFactionDistance(CharacterInfo char1, CharacterInfo char2)
  {
    return PoliticUtils.GetFactionDistance((Factions) (char1.traits.First<Traits>((Func<Traits, bool>) (trait => trait >= Traits.ProSocialPatriot && trait <= Traits.ProNationalDemocrat)) - 30), (Factions) (char2.traits.First<Traits>((Func<Traits, bool>) (trait => trait >= Traits.ProSocialPatriot && trait <= Traits.ProNationalDemocrat)) - 30));
  }

  public static void ImmgirateFromCountry(GameState gameState, Characters character)
  {
    if (gameState.characters[character].status == CharacterInfo.PoliticStatus.Dead)
      return;
    gameState.characters[character].status = CharacterInfo.PoliticStatus.Immigrant;
    gameState.politicPositions[character] = new PoliticPosition?();
    gameState.politBuro.Remove(character);
    PoliticUtils.AddNewAvailablePolitician(gameState);
  }

  public static void RemovePolitician(GameState gameState, Characters character)
  {
    CharacterInfo character1 = gameState.characters[character];
    character1.status = CharacterInfo.PoliticStatus.Dead;
    character1.deathDay = new DateTime?(gameState.date);
    character1.monthsOfIllness = 0;
    character1.underSurveillance = false;
    character1.underSuppress = false;
    character1.underSupport = false;
    gameState.politicPositions[character] = new PoliticPosition?();
    gameState.politBuro.Remove(character);
    foreach (KeyValuePair<Wars, WarInfo> keyValuePair in gameState.currentWars.Where<KeyValuePair<Wars, WarInfo>>((Func<KeyValuePair<Wars, WarInfo>, bool>) (w =>
    {
      Characters? playersAdvisor = w.Value.playersAdvisor;
      Characters characters = character;
      return playersAdvisor.GetValueOrDefault() == characters & playersAdvisor.HasValue;
    })))
      keyValuePair.Value.playersAdvisor = new Characters?();
    foreach (ConspiracyInfo conspiracyInfo in gameState.conspiracies.Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c => c.members.Contains(character))))
      conspiracyInfo.members.Remove(character);
    PoliticUtils.AddNewAvailablePolitician(gameState);
  }

  public static void RemovePoliticianTemporarily(
    GameState gameState,
    Characters character,
    bool young = false)
  {
    gameState.characters[character].status = CharacterInfo.PoliticStatus.NotPresented;
    gameState.politicPositions[character] = new PoliticPosition?();
    gameState.politBuro.Remove(character);
    foreach (KeyValuePair<Wars, WarInfo> currentWar in gameState.currentWars)
    {
      Characters? playersAdvisor = currentWar.Value.playersAdvisor;
      Characters characters = character;
      if (playersAdvisor.GetValueOrDefault() == characters & playersAdvisor.HasValue)
        currentWar.Value.playersAdvisor = new Characters?();
    }
    PoliticUtils.AddNewAvailablePolitician(gameState, young);
  }

  public static void AddNewAvailablePolitician(GameState gameState, bool young = false)
  {
    Dictionary<Factions, float> source1 = new Dictionary<Factions, float>();
    Dictionary<Factions, int> source2 = new Dictionary<Factions, int>();
    Dictionary<Factions, int> places = new Dictionary<Factions, int>();
    Dictionary<Factions, float> dictionary1 = new Dictionary<Factions, float>();
    Dictionary<Factions, float> dictionary2 = new Dictionary<Factions, float>();
    Dictionary<Factions, float> source3 = new Dictionary<Factions, float>();
    gameState.GetParliamentState(places);
    Factions[] values = (Factions[]) Enum.GetValues(typeof (Factions));
    foreach (Factions factions in values)
    {
      source1.Add(factions, gameState.factionsStates[factions].factionBanState == FactionState.FactionBanState.Legal ? 50f : 0.0f);
      source2.Add(factions, PoliticUtils.CountPoliticiansFromFaction(gameState, factions));
    }
    int num = source2.Sum<KeyValuePair<Factions, int>>((Func<KeyValuePair<Factions, int>, int>) (p => p.Value));
    foreach (Factions key in values)
    {
      dictionary1.Add(key, (float) places[key] / (float) gameState.parliamentState.TargetSum);
      dictionary2.Add(key, (float) source2[key] / (float) num);
      source3.Add(key, dictionary1[key] - dictionary2[key]);
    }
    int key1 = (int) source3.OrderByDescending<KeyValuePair<Factions, float>, float>((Func<KeyValuePair<Factions, float>, float>) (f => f.Value)).FirstOrDefault<KeyValuePair<Factions, float>>().Key;
    source1[(Factions) key1] += 100f;
    source1[HighCouncilUtils.GetLeadingFaction(gameState)] += 75f;
    source1[gameState.parliamentState.GetNumOfMax()] += 75f;
    Characters? politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
    if (politicPosition.HasValue)
    {
      Dictionary<Factions, float> dictionary3 = source1;
      GameState gameState1 = gameState;
      politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
      int character = (int) politicPosition.Value;
      Factions factionFromPolitician = PoliticUtils.GetFactionFromPolitician(gameState1, (Characters) character);
      dictionary3[factionFromPolitician] += 75f;
    }
    if ((double) gameState.RadicalsPower > 50.0)
    {
      source1[Factions.SocialPatriot] += (float) (((double) gameState.RadicalsPower - 50.0) / 2.0);
      source1[Factions.NeoTrotskyist] += (float) (((double) gameState.RadicalsPower - 50.0) / 2.0);
      source1[Factions.LiberalDemocracy] += (float) (((double) gameState.RadicalsPower - 50.0) / 2.0);
      source1[Factions.NationalLiberal] += (float) (((double) gameState.RadicalsPower - 50.0) / 2.0);
    }
    else
    {
      source1[Factions.Conservative] += (float) (((double) gameState.RadicalsPower - 50.0) / 2.0);
      source1[Factions.Moderate] += (float) (((double) gameState.RadicalsPower - 50.0) / 2.0);
      source1[Factions.NeoStalinist] += (float) (((double) gameState.RadicalsPower - 50.0) / 2.0);
      source1[Factions.Reformist] += (float) (((double) gameState.RadicalsPower - 50.0) / 2.0);
    }
    if ((double) gameState.MilitaryStaffLoyalty <= 50.0)
    {
      source1[Factions.SocialPatriot] += (float) ((60.0 - (double) gameState.MilitaryStaffLoyalty) / 2.0);
      source1[Factions.NationalLiberal] += (float) ((60.0 - (double) gameState.MilitaryStaffLoyalty) / 2.0);
    }
    if ((double) gameState.SpecialServicesLoyalty <= 50.0)
    {
      source1[Factions.SocialPatriot] += (float) ((60.0 - (double) gameState.SpecialServicesLoyalty) / 2.0);
      source1[Factions.NationalLiberal] += (float) ((60.0 - (double) gameState.SpecialServicesLoyalty) / 2.0);
    }
    if ((double) CountryUtils.GetRepublicsOfPlayer(gameState).Average<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, float>) (country => country.Value.RelationshipWithPlayer)) <= 50.0)
    {
      source1[Factions.SocialPatriot] += 25f;
      source1[Factions.NationalLiberal] += 25f;
    }
    List<KeyValuePair<Characters, CharacterInfo>> list1 = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.isRandomized && pol.Value.status != CharacterInfo.PoliticStatus.Alive && pol.Value.status != CharacterInfo.PoliticStatus.Immigrant)).ToList<KeyValuePair<Characters, CharacterInfo>>();
    if (list1.Count <= 0)
      list1 = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.isRandomized && pol.Value.status != CharacterInfo.PoliticStatus.Alive && pol.Value.status == CharacterInfo.PoliticStatus.Immigrant)).ToList<KeyValuePair<Characters, CharacterInfo>>();
    if (!list1.Any<KeyValuePair<Characters, CharacterInfo>>())
    {
      foreach (Factions factions in values)
      {
        if (!PoliticUtils.IsFactionHasNotPresentedPolicitian(gameState, factions))
          source1[factions] = -999f;
      }
    }
    List<Traits> list2 = source1.OrderByDescending<KeyValuePair<Factions, float>, float>((Func<KeyValuePair<Factions, float>, float>) (fac => fac.Value)).Select<KeyValuePair<Factions, float>, Traits>((Func<KeyValuePair<Factions, float>, Traits>) (fac => (Traits) (fac.Key + 30))).ToList<Traits>();
    List<KeyValuePair<Characters, CharacterInfo>> source4 = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.NotPresented && !pol.Value.isRandomized && pol.Value.Age(gameState.date) > 17)).ToList<KeyValuePair<Characters, CharacterInfo>>();
    if (source4.Any<KeyValuePair<Characters, CharacterInfo>>())
      source4 = young ? source4.OrderBy<KeyValuePair<Characters, CharacterInfo>, int>((Func<KeyValuePair<Characters, CharacterInfo>, int>) (pol => pol.Value.Age(gameState.date))).ToList<KeyValuePair<Characters, CharacterInfo>>() : source4.OrderByDescending<KeyValuePair<Characters, CharacterInfo>, int>((Func<KeyValuePair<Characters, CharacterInfo>, int>) (pol => pol.Value.Age(gameState.date))).ToList<KeyValuePair<Characters, CharacterInfo>>();
    KeyValuePair<Characters, CharacterInfo> keyValuePair = new KeyValuePair<Characters, CharacterInfo>();
    foreach (Traits traits in list2)
    {
      Traits f = traits;
      if (source4.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.traits.Contains(f))))
      {
        keyValuePair = source4.FirstOrDefault<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.traits.Contains(f)));
      }
      else
      {
        keyValuePair = list1.FirstOrDefault<KeyValuePair<Characters, CharacterInfo>>();
        keyValuePair = new KeyValuePair<Characters, CharacterInfo>(keyValuePair.Key, PoliticUtils.GenerateStatsForPoliticians(gameState, keyValuePair.Value, f, young));
      }
      if (keyValuePair.Value != null)
        break;
    }
    keyValuePair.Value.status = CharacterInfo.PoliticStatus.Alive;
    keyValuePair.Value.Power = source1[(Factions) (keyValuePair.Value.traits.FirstOrDefault<Traits>((Func<Traits, bool>) (t => t >= Traits.ProSocialPatriot && t <= Traits.ProNationalDemocrat)) - 30)] / 7f;
  }

  private static CharacterInfo GenerateStatsForPoliticians(
    GameState gameState,
    CharacterInfo charInfo,
    Traits factionTrait,
    bool young)
  {
    charInfo.status = CharacterInfo.PoliticStatus.Alive;
    charInfo.traits.Clear();
    charInfo.traits.Add(factionTrait);
    int num1 = gameState.date.Year - 1985;
    if (!young)
    {
      int days = (new DateTime(1938 + num1, 12, 31 /*0x1F*/) - new DateTime(1910, 1, 1)).Days;
      charInfo.birthDay = new DateTime(1910, 1, 1).AddDays((double) UnityEngine.Random.Range(0, days));
    }
    else
    {
      int days = (new DateTime(1968 + num1, 12, 31 /*0x1F*/) - new DateTime(1940, 1, 1)).Days;
      charInfo.birthDay = new DateTime(1910, 1, 1).AddDays((double) UnityEngine.Random.Range(0, days));
    }
    charInfo.charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy] = UnityEngine.Random.Range(0, 3);
    charInfo.charLevel[CharacterInfo.PoliticCharacteristic.Thrift] = UnityEngine.Random.Range(0, 3);
    charInfo.charLevel[CharacterInfo.PoliticCharacteristic.Intrigue] = UnityEngine.Random.Range(0, 3);
    charInfo.desiredPosition = new PoliticPosition?((PoliticPosition) UnityEngine.Random.Range(0, 14));
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    charInfo.homeLand = republicsOfPlayerKeys[UnityEngine.Random.Range(0, republicsOfPlayerKeys.Count)];
    charInfo.RelationsToPlayer = (float) UnityEngine.Random.Range(-10, 11);
    while (charInfo.traits.Count < 4)
    {
      Traits traits = (Traits) UnityEngine.Random.Range(0, 30);
      bool flag = false;
      foreach (Traits trait in charInfo.traits)
      {
        HashSet<Traits> traitsSet;
        if (GameStateManager.inst.GameRules.traitsMutualExclusion.TryGetValue(trait, out traitsSet) && traitsSet.Contains(traits))
        {
          flag = true;
          break;
        }
      }
      if (!flag)
      {
        if (traits == Traits.Partocrat)
        {
          float num2 = gameState.activeModificators.ContainsKey(86) ? (float) gameState.activeModificators[86].level * 10f : 0.0f;
          if ((double) UnityEngine.Random.Range(1, 101) <= (double) num2)
            charInfo.traits.Add(traits);
          else
            break;
        }
        else
          charInfo.traits.Add(traits);
      }
    }
    return charInfo;
  }

  private static void RemovePoliticsFromImpossiblePositions(GameState gameState)
  {
    foreach (PoliticPosition position in (PoliticPosition[]) Enum.GetValues(typeof (PoliticPosition)))
    {
      if (!gameState.IfPositionPossible(position))
      {
        Characters? politicPosition = gameState.politicPositions[position];
        if (politicPosition.HasValue)
          PoliticUtils.ChangePoliticalPosition(gameState, politicPosition.Value, new PoliticPosition?());
      }
    }
  }

  public static bool IsAveragePolLoyaltyMore(GameState gameState, int max = 50, Characters? target = null)
  {
    return (double) gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol =>
    {
      if (pol.Value.status != CharacterInfo.PoliticStatus.Alive || pol.Key == gameState.gameCharacter)
        return false;
      int key = (int) pol.Key;
      Characters? nullable = target;
      int valueOrDefault = (int) nullable.GetValueOrDefault();
      return !(key == valueOrDefault & nullable.HasValue);
    })).Average<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Key.GetRelationsTo((Characters) ((int) target ?? (int) gameState.gameCharacter), gameState, GameStateManager.inst.GameRules))) > (double) max;
  }

  public static float GetAveragePolLoyalty(GameState gameState, Characters? target = null)
  {
    return gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol =>
    {
      if (pol.Value.status != CharacterInfo.PoliticStatus.Alive || pol.Key == gameState.gameCharacter)
        return false;
      int key = (int) pol.Key;
      Characters? nullable = target;
      int valueOrDefault = (int) nullable.GetValueOrDefault();
      return !(key == valueOrDefault & nullable.HasValue);
    })).Average<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Key.GetRelationsTo((Characters) ((int) target ?? (int) gameState.gameCharacter), gameState, GameStateManager.inst.GameRules)));
  }

  public static float GetAveragePolitburoLoyalty(GameState gameState, Characters? target = null)
  {
    return gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol =>
    {
      if (pol.Value.status != CharacterInfo.PoliticStatus.Alive || !gameState.politBuro.Contains(pol.Key) || pol.Key == gameState.gameCharacter)
        return false;
      int key = (int) pol.Key;
      Characters? nullable = target;
      int valueOrDefault = (int) nullable.GetValueOrDefault();
      return !(key == valueOrDefault & nullable.HasValue);
    })).Average<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Key.GetRelationsTo((Characters) ((int) target ?? (int) gameState.gameCharacter), gameState, GameStateManager.inst.GameRules)));
  }

  public static float GetAverageFactionPolLoyalty(
    GameState gameState,
    Factions faction,
    Characters? target = null)
  {
    Traits needTrate = (Traits) (30 + faction);
    return gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol =>
    {
      if (pol.Value.status != CharacterInfo.PoliticStatus.Alive || !pol.Value.traits.Contains(needTrate) || pol.Key == gameState.gameCharacter)
        return false;
      int key = (int) pol.Key;
      Characters? nullable = target;
      int valueOrDefault = (int) nullable.GetValueOrDefault();
      return !(key == valueOrDefault & nullable.HasValue);
    })).Average<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Key.GetRelationsTo((Characters) ((int) target ?? (int) gameState.gameCharacter), gameState, GameStateManager.inst.GameRules)));
  }

  public static float GetAveragePolLoyaltyWightedByPower(GameState gameState, Characters? target = null)
  {
    return gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol =>
    {
      if (pol.Value.status != CharacterInfo.PoliticStatus.Alive || pol.Key == gameState.gameCharacter)
        return false;
      int key = (int) pol.Key;
      Characters? nullable = target;
      int valueOrDefault = (int) nullable.GetValueOrDefault();
      return !(key == valueOrDefault & nullable.HasValue);
    })).ToList<KeyValuePair<Characters, CharacterInfo>>().Average<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Key.GetRelationsTo((Characters) ((int) target ?? (int) gameState.gameCharacter), gameState, GameStateManager.inst.GameRules) * (pol.Value.Power / 100f)));
  }

  public static float GetAverageMinistersPolLoyalty(GameState gameState, Characters? target = null)
  {
    return gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol =>
    {
      if (pol.Value.status != CharacterInfo.PoliticStatus.Alive || !gameState.politicPositions[pol.Key].HasValue || pol.Key == gameState.gameCharacter)
        return false;
      int key = (int) pol.Key;
      Characters? nullable = target;
      int valueOrDefault = (int) nullable.GetValueOrDefault();
      return !(key == valueOrDefault & nullable.HasValue);
    })).Average<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Key.GetRelationsTo((Characters) ((int) target ?? (int) gameState.gameCharacter), gameState, GameStateManager.inst.GameRules)));
  }

  public static (bool, string) CanCharacterLoseHisPosition(
    GameState gameState,
    Characters character)
  {
    PoliticPosition? politicPosition1 = gameState.politicPositions[character];
    PoliticPosition politicPosition2 = PoliticPosition.President;
    if (politicPosition1.GetValueOrDefault() == politicPosition2 & politicPosition1.HasValue)
      return (false, LanguageManager.inst["politics_window", "not_themselv"] + "\n");
    PoliticPosition? politicPosition3 = gameState.politicPositions[character];
    if (!politicPosition3.HasValue)
      return (false, LanguageManager.inst["politics_window", "hasnot_positions"]);
    if (gameState.currentEventsIds.Count > 0)
      return (false, $"<color=#EA6144>{LanguageManager.inst["politics_window", "no_event"]}\n</color>");
    if (gameState.activeModificators.ContainsKey(91))
      return ((!gameState.activeModificators.ContainsKey(91) ? 1 : 0) != 0, $"<color=#EA6144>{LanguageManager.inst["doctrines_window", "noModif"]} «{LanguageManager.inst["modif_names", "modif91"]}»\n</color>");
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AndNoText);
    politicPosition3 = gameState.politicPositions[character];
    PoliticPosition politicPosition4 = PoliticPosition.SecondSecretary;
    if (!(politicPosition3.GetValueOrDefault() == politicPosition4 & politicPosition3.HasValue))
    {
      politicPosition3 = gameState.politicPositions[character];
      PoliticPosition politicPosition5 = PoliticPosition.ChairmanOfTheCouncilOfMinisters;
      if (!(politicPosition3.GetValueOrDefault() == politicPosition5 & politicPosition3.HasValue))
      {
        politicPosition3 = gameState.politicPositions[character];
        PoliticPosition politicPosition6 = PoliticPosition.ChairmanOfTheSupremeCouncil;
        if (!(politicPosition3.GetValueOrDefault() == politicPosition6 & politicPosition3.HasValue))
        {
          politicPosition3 = gameState.politicPositions[character];
          PoliticPosition politicPosition7 = PoliticPosition.ChairmanOfTheKGB;
          if (politicPosition3.GetValueOrDefault() == politicPosition7 & politicPosition3.HasValue)
          {
            conditionsFormatter.AddCondition($"<sprite=12> {LanguageManager.inst["politics_window", "KGB_loyalty"]} 50", (double) gameState.SpecialServicesLoyalty > 50.0);
            conditionsFormatter.AddCondition(LanguageManager.inst["politics_window", "sum_rel_to_playerPolitburo"] + " 50", (double) gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => gameState.politBuro.Contains(c.Key) && c.Key != gameState.gameCharacter)).Average<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Key.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules))) > 50.0);
            goto label_18;
          }
          politicPosition3 = gameState.politicPositions[character];
          PoliticPosition politicPosition8 = PoliticPosition.MinisterOfDefense;
          if (!(politicPosition3.GetValueOrDefault() == politicPosition8 & politicPosition3.HasValue))
          {
            politicPosition3 = gameState.politicPositions[character];
            PoliticPosition politicPosition9 = PoliticPosition.GRU;
            if (!(politicPosition3.GetValueOrDefault() == politicPosition9 & politicPosition3.HasValue))
            {
              conditionsFormatter.AddCondition($"{PoliticUtils.GetPositionStringName(gameState, PoliticPosition.ChairmanOfTheCouncilOfMinisters, true)} - {LanguageManager.inst["politics_window", "has_position"]}", gameState.politicPositions[PoliticPosition.ChairmanOfTheCouncilOfMinisters].HasValue);
              conditionsFormatter.AddCondition($"{LanguageManager.inst["politics_window", "politician_loyality"]} {PoliticUtils.GetPositionStringName(gameState, PoliticPosition.ChairmanOfTheCouncilOfMinisters, true)} {LanguageManager.inst["politics_window", "is_more"]} 50", (!gameState.politicPositions[PoliticPosition.ChairmanOfTheCouncilOfMinisters].HasValue ? 0 : ((double) gameState.politicPositions[PoliticPosition.ChairmanOfTheCouncilOfMinisters].Value.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules) > 50.0 ? 1 : 0)) != 0);
              goto label_18;
            }
          }
          conditionsFormatter.AddCondition(LanguageManager.inst["politics_window", "MStaff_loyalty"] + " 50", (double) gameState.MilitaryStaffLoyalty > 50.0);
          conditionsFormatter.AddCondition(LanguageManager.inst["politics_window", "sum_rel_to_playerPolitburo"] + " 50", (double) gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => gameState.politBuro.Contains(c.Key) && c.Key != gameState.gameCharacter)).Average<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Key.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules))) > 50.0);
          goto label_18;
        }
      }
    }
    conditionsFormatter.AddCondition($"{PoliticUtils.GetPositionStringName(gameState, PoliticPosition.ChairmanOfTheKGB, true)} - {LanguageManager.inst["politics_window", "has_position"]}", gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].HasValue);
    conditionsFormatter.AddCondition($"{LanguageManager.inst["politics_window", "politician_loyality"]} {PoliticUtils.GetPositionStringName(gameState, PoliticPosition.ChairmanOfTheKGB, true)} {LanguageManager.inst["politics_window", "is_more"]} 70", (!gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].HasValue ? 0 : ((double) gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules) > 70.0 ? 1 : 0)) != 0);
    conditionsFormatter.AddCondition(LanguageManager.inst["politics_window", "sum_rel_to_playerPolitburo"] + " 50", (double) gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => gameState.politBuro.Contains(c.Key) && c.Key != gameState.gameCharacter)).Average<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Key.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules))) > 50.0);
label_18:
    (bool, string) tuple = conditionsFormatter.Finalize();
    return (tuple.Item1, tuple.Item2);
  }

  public static IEnumerable<(PoliticPosition? position, bool active, string description)> GetPossiblePositions(
    GameState gameState,
    Characters character)
  {
    int politicianByPower = PoliticUtils.GetRankOfPoliticianByPower(gameState, character);
    List<(PoliticPosition?, bool, string)> possiblePositions = new List<(PoliticPosition?, bool, string)>();
    PoliticPosition? politicPosition1 = gameState.politicPositions[character];
    PoliticPosition politicPosition2 = PoliticPosition.President;
    if (politicPosition1.GetValueOrDefault() == politicPosition2 & politicPosition1.HasValue)
      return (IEnumerable<(PoliticPosition?, bool, string)>) possiblePositions;
    foreach (PoliticPosition position in ((IEnumerable<PoliticPosition>) Enum.GetValues(typeof (PoliticPosition))).Where<PoliticPosition>((Func<PoliticPosition, bool>) (pos =>
    {
      if (pos != PoliticPosition.President)
      {
        int num = (int) pos;
        PoliticPosition? politicPosition3 = gameState.politicPositions[character];
        int valueOrDefault = (int) politicPosition3.GetValueOrDefault();
        if (!(num == valueOrDefault & politicPosition3.HasValue))
          return gameState.IfPositionPossible(pos);
      }
      return false;
    })))
    {
      (bool, string) requirementsOfPosition = PoliticUtils.GetRequirementsOfPosition(gameState, character, politicianByPower, position);
      possiblePositions.Add((new PoliticPosition?(position), requirementsOfPosition.Item1, requirementsOfPosition.Item2));
    }
    return (IEnumerable<(PoliticPosition?, bool, string)>) possiblePositions;
  }

  public static (bool, string) GetRequirementsOfPosition(
    GameState gameState,
    Characters character,
    int RankByPower,
    PoliticPosition position)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    switch (position)
    {
      case PoliticPosition.SecondSecretary:
        conditionsFormatter.AddCondition(LanguageManager.inst["politics_window", "politic_rank"] + " 11", RankByPower <= 10);
        break;
      case PoliticPosition.ChairmanOfTheCouncilOfMinisters:
        conditionsFormatter.AddCondition(LanguageManager.inst["politics_window", "politic_rank"] + " 16", RankByPower <= 15);
        break;
      case PoliticPosition.ForeignSecretary:
      case PoliticPosition.MinisterOfFinance:
      case PoliticPosition.ChairmanOfTheSupremeCouncil:
        conditionsFormatter.AddCondition(LanguageManager.inst["politics_window", "politic_rank"] + " 21", RankByPower <= 20);
        break;
      case PoliticPosition.ChairmanOfTheKGB:
        conditionsFormatter.AddCondition(LanguageManager.inst["politics_window", "politic_rank"] + " 31", RankByPower <= 30);
        break;
      default:
        conditionsFormatter.AddCondition(LanguageManager.inst["politics_window", "politic_rank"] + " 41", RankByPower <= 40);
        break;
    }
    if (gameState.characters[character].teachDayStart.Year == gameState.date.Year || gameState.characters[character].teachDayStart.AddYears(1).Year == gameState.date.Year && gameState.characters[character].teachDayStart.Month > gameState.date.Month)
      conditionsFormatter.AddCondition($"{LanguageManager.inst["politics_window", "teachNotGoing"]} ({LanguageManager.inst["conditions", "DateAfter"]} {gameState.characters[character].teachDayStart.AddYears(1):MM-yyyy})", false);
    (bool, string) tuple1 = conditionsFormatter.Finalize();
    if (gameState.politicPositions[position].HasValue)
    {
      (bool, string) tuple2 = PoliticUtils.CanCharacterLoseHisPosition(gameState, gameState.politicPositions[position].Value);
      return (tuple1.Item1 && tuple2.Item1, $"{tuple1.Item2}{tuple2.Item2}{PoliticUtils.GetTextResultOfChangingPosition(gameState, character, position)}");
    }
    string str = $"{tuple1.Item2}{PoliticUtils.GetTextResultOfChangingPosition(gameState, character, position)}";
    return (tuple1.Item1, str);
  }

  public static string GetTextResultOfChangingPosition(
    GameState gameState,
    Characters character,
    PoliticPosition newPosition)
  {
    string changingPosition = LanguageManager.inst["politics_window", "result"];
    PoliticPosition? politicPosition1;
    PoliticPosition? desiredPosition1;
    if (!gameState.politicPositions[character].HasValue)
    {
      string str1 = changingPosition;
      string str2 = LanguageManager.inst["politics_window", "politic_loyalty"];
      PoliticPosition? desiredPosition2 = gameState.characters[character].desiredPosition;
      PoliticPosition politicPosition2 = newPosition;
      // ISSUE: variable of a boxed type
      __Boxed<int> local = (ValueType) (20 * (desiredPosition2.GetValueOrDefault() == politicPosition2 & desiredPosition2.HasValue ? 2 : 1));
      string str3 = $"<color=blue>{str2} +{local}</color>";
      changingPosition = $"{str1}\n{str3}";
    }
    else
    {
      politicPosition1 = gameState.politicPositions[character];
      desiredPosition1 = gameState.characters[character].desiredPosition;
      if (politicPosition1.GetValueOrDefault() == desiredPosition1.GetValueOrDefault() & politicPosition1.HasValue == desiredPosition1.HasValue)
      {
        changingPosition = $"{changingPosition}\n{$"<color=red>{LanguageManager.inst["politics_window", "politic_loyalty"]} -20</color=red>"}";
      }
      else
      {
        int num = (int) newPosition;
        desiredPosition1 = gameState.characters[character].desiredPosition;
        int valueOrDefault = (int) desiredPosition1.GetValueOrDefault();
        if (num == valueOrDefault & desiredPosition1.HasValue)
          changingPosition = $"{changingPosition}\n{$"<color=blue>{LanguageManager.inst["politics_window", "politic_loyalty"]} +20</color>"}";
      }
    }
    Characters? politicPosition3 = gameState.politicPositions[newPosition];
    if (politicPosition3.HasValue)
    {
      string str4 = changingPosition;
      string str5 = LanguageManager.inst["politics_window", "politic_loyalty"];
      LanguageManager inst = LanguageManager.inst;
      politicPosition3 = gameState.politicPositions[newPosition];
      string str6 = $"pol{(int) politicPosition3.Value}";
      string str7 = inst["politics_names", str6];
      Dictionary<Characters, CharacterInfo> characters1 = gameState.characters;
      politicPosition3 = gameState.politicPositions[newPosition];
      int key1 = (int) politicPosition3.Value;
      desiredPosition1 = characters1[(Characters) key1].desiredPosition;
      PoliticPositionsState politicPositions = gameState.politicPositions;
      politicPosition3 = gameState.politicPositions[newPosition];
      int character1 = (int) politicPosition3.Value;
      politicPosition1 = politicPositions[(Characters) character1];
      // ISSUE: variable of a boxed type
      __Boxed<int> local1 = (ValueType) (20 * (desiredPosition1.GetValueOrDefault() == politicPosition1.GetValueOrDefault() & desiredPosition1.HasValue == politicPosition1.HasValue ? 2 : 1));
      string str8 = $"<color=red>{str5} {str7} -{local1}</color=red>";
      changingPosition = $"{str4}\n{str8}";
      if (newPosition == PoliticPosition.SecondSecretary || newPosition == PoliticPosition.ChairmanOfTheCouncilOfMinisters || newPosition == PoliticPosition.ChairmanOfTheSupremeCouncil)
      {
        string str9 = changingPosition;
        string str10 = LanguageManager.inst["politics_window", "pp"];
        Dictionary<Characters, CharacterInfo> characters2 = gameState.characters;
        politicPosition3 = gameState.politicPositions[newPosition];
        int key2 = (int) politicPosition3.Value;
        // ISSUE: variable of a boxed type
        __Boxed<int> local2 = (ValueType) (int) ((double) characters2[(Characters) key2].Power / 10.0);
        string str11 = $"<sprite=4> <color=red>{str10} -{local2}</color>";
        string str12 = $"{$"{str9}\n{str11}"}\n{"<color=red>" + LanguageManager.inst["politics_window", "politics_loyalty"]}";
        bool flag = false;
        foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol =>
        {
          if (pol.Key != character && pol.Value.status == CharacterInfo.PoliticStatus.Alive)
          {
            int key3 = (int) pol.Key;
            Characters? politicPosition4 = gameState.politicPositions[newPosition];
            int num = (int) politicPosition4.Value;
            if (key3 != num && pol.Key != gameState.gameCharacter)
            {
              int key4 = (int) pol.Key;
              politicPosition4 = gameState.politicPositions[newPosition];
              int character2 = (int) politicPosition4.Value;
              GameState gameState1 = gameState;
              GameRules gameRules = GameStateManager.inst.GameRules;
              return (double) ((Characters) key4).GetRelationsTo((Characters) character2, gameState1, gameRules) >= 80.0;
            }
          }
          return false;
        })))
        {
          str12 = string.Format("{0}{2} {1}", (object) str12, (object) ("<color=red>" + LanguageManager.inst["politics_names", $"pol{(int) keyValuePair.Key}"]), flag ? (object) "," : (object) "");
          flag = true;
        }
        changingPosition = $"{str12} {"-10 </color=red>"}";
      }
      else if (newPosition == PoliticPosition.ForeignSecretary)
      {
        int num1 = 0;
        int num2 = 0;
        int num3 = 0;
        Dictionary<Characters, CharacterInfo> characters3 = gameState.characters;
        politicPosition3 = gameState.politicPositions[newPosition];
        int key5 = (int) politicPosition3.Value;
        if (characters3[(Characters) key5].traits.Contains(Traits.Atlantophobe))
        {
          num1 += 5;
        }
        else
        {
          Dictionary<Characters, CharacterInfo> characters4 = gameState.characters;
          politicPosition3 = gameState.politicPositions[newPosition];
          int key6 = (int) politicPosition3.Value;
          if (characters4[(Characters) key6].traits.Contains(Traits.Atlantophile))
            num1 -= 5;
        }
        Dictionary<Characters, CharacterInfo> characters5 = gameState.characters;
        politicPosition3 = gameState.politicPositions[newPosition];
        int key7 = (int) politicPosition3.Value;
        if (characters5[(Characters) key7].traits.Contains(Traits.Orientalist))
          num3 -= 5;
        Dictionary<Characters, CharacterInfo> characters6 = gameState.characters;
        politicPosition3 = gameState.politicPositions[newPosition];
        int key8 = (int) politicPosition3.Value;
        if (characters6[(Characters) key8].traits.Contains(Traits.Uncompromising))
        {
          num2 += 5;
        }
        else
        {
          Dictionary<Characters, CharacterInfo> characters7 = gameState.characters;
          politicPosition3 = gameState.politicPositions[newPosition];
          int key9 = (int) politicPosition3.Value;
          if (characters7[(Characters) key9].traits.Contains(Traits.Compromise))
            num2 += 5;
        }
        Dictionary<Characters, CharacterInfo> characters8 = gameState.characters;
        politicPosition3 = gameState.politicPositions[newPosition];
        int key10 = (int) politicPosition3.Value;
        if (characters8[(Characters) key10].traits.Contains(Traits.ProMarket))
        {
          num2 -= 5;
          num1 -= 5;
        }
        Dictionary<Characters, CharacterInfo> characters9 = gameState.characters;
        politicPosition3 = gameState.politicPositions[newPosition];
        int key11 = (int) politicPosition3.Value;
        if (!characters9[(Characters) key11].traits.Contains(Traits.Chauvinist))
        {
          Dictionary<Characters, CharacterInfo> characters10 = gameState.characters;
          politicPosition3 = gameState.politicPositions[newPosition];
          int key12 = (int) politicPosition3.Value;
          if (!characters10[(Characters) key12].traits.Contains(Traits.Radical))
            goto label_32;
        }
        num2 += 5;
        num1 += 5;
        num3 += 5;
label_32:
        Dictionary<Characters, CharacterInfo> characters11 = gameState.characters;
        politicPosition3 = gameState.politicPositions[newPosition];
        int key13 = (int) politicPosition3.Value;
        if (characters11[(Characters) key13].traits.Contains(Traits.Peaceful))
        {
          num2 -= 5;
          num1 -= 5;
          num3 -= 5;
        }
        if (gameState.characters[character].traits.Contains(Traits.Atlantophobe))
          num1 -= 5;
        else if (gameState.characters[character].traits.Contains(Traits.Atlantophile))
          num1 += 5;
        if (gameState.characters[character].traits.Contains(Traits.Orientalist))
          num3 += 5;
        if (gameState.characters[character].traits.Contains(Traits.Uncompromising))
          num2 -= 5;
        else if (gameState.characters[character].traits.Contains(Traits.Compromise))
          num2 += 5;
        if (gameState.characters[character].traits.Contains(Traits.ProMarket))
        {
          num2 += 5;
          num1 += 5;
        }
        if (gameState.characters[character].traits.Contains(Traits.Chauvinist) || gameState.characters[character].traits.Contains(Traits.Radical))
        {
          num2 -= 5;
          num1 -= 5;
          num3 -= 5;
        }
        if (gameState.characters[character].traits.Contains(Traits.Peaceful))
        {
          num2 += 5;
          num1 += 5;
          num3 += 5;
        }
        if (num1 > 0)
          changingPosition = $"{changingPosition}\n{$"<sprite=7> <color=blue>{LanguageManager.inst["politics_window", "country_relation"]} {CountryUtils.GetCountryName(gameState, Countries.USA)} +{num1}</color>"}";
        else if (num1 < 0)
          changingPosition = $"{changingPosition}\n{$"<sprite=7> <color=red>{LanguageManager.inst["politics_window", "country_relation"]} {CountryUtils.GetCountryName(gameState, Countries.USA)} {num1}</color=red>"}";
        if (num2 > 0)
          changingPosition = $"{changingPosition}\n{$"<sprite=5> <color=blue>{LanguageManager.inst["politics_window", "country_relation"]} {CountryUtils.GetCountryName(gameState, Countries.France)} +{num2}</color>"}";
        else if (num2 < 0)
          changingPosition = $"{changingPosition}\n{$"<sprite=5> <color=red>{LanguageManager.inst["politics_window", "country_relation"]} {CountryUtils.GetCountryName(gameState, Countries.France)} {num2}</color=red>"}";
        if (num3 > 0)
          changingPosition = $"{changingPosition}\n{$"<sprite=6> <color=blue>{LanguageManager.inst["politics_window", "country_relation"]} {CountryUtils.GetCountryName(gameState, Countries.China)} +{num3}</color>"}";
        else if (num3 < 0)
          changingPosition = $"{changingPosition}\n{$"<sprite=6> <color=red>{LanguageManager.inst["politics_window", "country_relation"]} {CountryUtils.GetCountryName(gameState, Countries.China)} {num3}</color=red>"}";
      }
    }
    return changingPosition;
  }

  public static void ChangePoliticalPosition(
    GameState gameState,
    Characters character,
    PoliticPosition? newPosition)
  {
    PoliticPosition? nullable1;
    PoliticPosition? nullable2;
    if (!newPosition.HasValue)
    {
      nullable1 = gameState.politicPositions[character];
      if (nullable1.HasValue)
      {
        CharacterInfo character1 = gameState.characters[character];
        double relationsToPlayer = (double) character1.RelationsToPlayer;
        nullable1 = gameState.characters[character].desiredPosition;
        nullable2 = gameState.politicPositions[character];
        double num = (double) (20 * (nullable1.GetValueOrDefault() == nullable2.GetValueOrDefault() & nullable1.HasValue == nullable2.HasValue ? 2 : 1));
        character1.RelationsToPlayer = (float) (relationsToPlayer - num);
        goto label_9;
      }
    }
    nullable2 = gameState.politicPositions[character];
    if (!nullable2.HasValue)
    {
      CharacterInfo character2 = gameState.characters[character];
      double relationsToPlayer = (double) character2.RelationsToPlayer;
      nullable2 = gameState.characters[character].desiredPosition;
      nullable1 = newPosition;
      double num = (double) (20 * (nullable2.GetValueOrDefault() == nullable1.GetValueOrDefault() & nullable2.HasValue == nullable1.HasValue ? 2 : 1));
      character2.RelationsToPlayer = (float) (relationsToPlayer + num);
    }
    else
    {
      nullable1 = gameState.politicPositions[character];
      nullable2 = gameState.characters[character].desiredPosition;
      if (nullable1.GetValueOrDefault() == nullable2.GetValueOrDefault() & nullable1.HasValue == nullable2.HasValue)
      {
        gameState.characters[character].RelationsToPlayer -= 20f;
      }
      else
      {
        nullable2 = newPosition;
        nullable1 = gameState.characters[character].desiredPosition;
        if (nullable2.GetValueOrDefault() == nullable1.GetValueOrDefault() & nullable2.HasValue == nullable1.HasValue)
          gameState.characters[character].RelationsToPlayer += 20f;
      }
    }
label_9:
    if (newPosition.HasValue && gameState.politicPositions[newPosition.Value].HasValue)
    {
      CharacterInfo character3 = gameState.characters[gameState.politicPositions[newPosition.Value].Value];
      double relationsToPlayer = (double) character3.RelationsToPlayer;
      nullable1 = gameState.characters[gameState.politicPositions[newPosition.Value].Value].desiredPosition;
      nullable2 = gameState.politicPositions[gameState.politicPositions[newPosition.Value].Value];
      double num1 = (double) (20 * (nullable1.GetValueOrDefault() == nullable2.GetValueOrDefault() & nullable1.HasValue == nullable2.HasValue ? 2 : 1));
      character3.RelationsToPlayer = (float) (relationsToPlayer - num1);
      nullable2 = newPosition;
      PoliticPosition politicPosition1 = PoliticPosition.SecondSecretary;
      if (!(nullable2.GetValueOrDefault() == politicPosition1 & nullable2.HasValue))
      {
        nullable2 = newPosition;
        PoliticPosition politicPosition2 = PoliticPosition.ChairmanOfTheCouncilOfMinisters;
        if (!(nullable2.GetValueOrDefault() == politicPosition2 & nullable2.HasValue))
        {
          nullable2 = newPosition;
          PoliticPosition politicPosition3 = PoliticPosition.ChairmanOfTheSupremeCouncil;
          if (!(nullable2.GetValueOrDefault() == politicPosition3 & nullable2.HasValue))
          {
            nullable2 = newPosition;
            PoliticPosition politicPosition4 = PoliticPosition.ForeignSecretary;
            if (nullable2.GetValueOrDefault() == politicPosition4 & nullable2.HasValue)
            {
              int num2 = 0;
              int num3 = 0;
              int num4 = 0;
              if (gameState.characters[gameState.politicPositions[newPosition.Value].Value].traits.Contains(Traits.Atlantophobe))
                num2 += 5;
              else if (gameState.characters[gameState.politicPositions[newPosition.Value].Value].traits.Contains(Traits.Atlantophile))
                num2 -= 5;
              if (gameState.characters[gameState.politicPositions[newPosition.Value].Value].traits.Contains(Traits.Orientalist))
                num4 -= 5;
              if (gameState.characters[gameState.politicPositions[newPosition.Value].Value].traits.Contains(Traits.Uncompromising))
                num3 += 5;
              else if (gameState.characters[gameState.politicPositions[newPosition.Value].Value].traits.Contains(Traits.Compromise))
                num3 += 5;
              if (gameState.characters[gameState.politicPositions[newPosition.Value].Value].traits.Contains(Traits.ProMarket))
              {
                num3 -= 5;
                num2 -= 5;
              }
              if (gameState.characters[gameState.politicPositions[newPosition.Value].Value].traits.Contains(Traits.Chauvinist) || gameState.characters[gameState.politicPositions[newPosition.Value].Value].traits.Contains(Traits.Radical))
              {
                num3 += 5;
                num2 += 5;
                num4 += 5;
              }
              if (gameState.characters[gameState.politicPositions[newPosition.Value].Value].traits.Contains(Traits.Peaceful))
              {
                num3 -= 5;
                num2 -= 5;
                num4 -= 5;
              }
              if (gameState.characters[character].traits.Contains(Traits.Atlantophobe))
                num2 -= 5;
              else if (gameState.characters[character].traits.Contains(Traits.Atlantophile))
                num2 += 5;
              if (gameState.characters[character].traits.Contains(Traits.Orientalist))
                num4 += 5;
              if (gameState.characters[character].traits.Contains(Traits.Uncompromising))
                num3 -= 5;
              else if (gameState.characters[character].traits.Contains(Traits.Compromise))
                num3 += 5;
              if (gameState.characters[character].traits.Contains(Traits.ProMarket))
              {
                num3 += 5;
                num2 += 5;
              }
              if (gameState.characters[character].traits.Contains(Traits.Chauvinist) || gameState.characters[character].traits.Contains(Traits.Radical))
              {
                num3 -= 5;
                num2 -= 5;
                num4 -= 5;
              }
              if (gameState.characters[character].traits.Contains(Traits.Peaceful))
              {
                num3 += 5;
                num2 += 5;
                num4 += 5;
              }
              gameState.countries[Countries.USA].RelationshipWithPlayer += (float) num2;
              gameState.countries[Countries.France].RelationshipWithPlayer += (float) num3;
              gameState.countries[Countries.China].RelationshipWithPlayer += (float) num4;
              goto label_54;
            }
            goto label_54;
          }
        }
      }
      gameState.PoliticalPower -= (float) (int) ((double) gameState.characters[gameState.politicPositions[newPosition.Value].Value].Power / 10.0);
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol =>
      {
        if (pol.Key != character && pol.Value.status == CharacterInfo.PoliticStatus.Alive)
        {
          int key1 = (int) pol.Key;
          Characters? politicPosition5 = gameState.politicPositions[newPosition.Value];
          int num5 = (int) politicPosition5.Value;
          if (key1 != num5 && pol.Key != gameState.gameCharacter)
          {
            int key2 = (int) pol.Key;
            politicPosition5 = gameState.politicPositions[newPosition.Value];
            int character2 = (int) politicPosition5.Value;
            GameState gameState1 = gameState;
            GameRules gameRules = GameStateManager.inst.GameRules;
            return (double) ((Characters) key2).GetRelationsTo((Characters) character2, gameState1, gameRules) >= 80.0;
          }
        }
        return false;
      })))
        keyValuePair.Value.RelationsToPlayer -= 10f;
    }
label_54:
    gameState.politicPositions[character] = newPosition;
  }

  public static void StartSurveillance(GameState gameState, Characters character)
  {
    gameState.Reserve -= 20;
    gameState.SpecialServicesLoyalty -= 3f;
    gameState.characters[character].underSurveillance = true;
    gameState.characters[character].surveillanceUntil = gameState.date.AddMonths(6);
  }

  public static (bool, string) GetSupportButtonStatus(GameState gameState, Characters character)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter.AddCondition(LanguageManager.inst["politics_window", "not_under_surveillance"], !gameState.characters[character].underSurveillance);
    conditionsFormatter.AddCondition(LanguageManager.inst["politics_window", "not_under_suppress"] ?? "", !gameState.characters[character].underSuppress);
    (bool, string) tuple = conditionsFormatter.Finalize();
    string str = $"{LanguageManager.inst["conspiracy_desc", "twice"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "pp"]} -40</color>\n<color=blue>{LanguageManager.inst["conspiracy_desc", "power"]} +4</color>\n<color=blue>{LanguageManager.inst["conspiracy_desc", "add_loyalty"]} +0.4</color>";
    return (tuple.Item1, $"{tuple.Item2}{str}");
  }

  public static void TickSupport(GameState gameState, CharacterInfo characterInfo)
  {
    if (!characterInfo.underSupport)
      return;
    if ((double) characterInfo.Power > 99.0)
    {
      characterInfo.underSupport = false;
    }
    else
    {
      gameState.PoliticalPower -= 40f;
      characterInfo.Power += 4f;
      characterInfo.RelationsToPlayer += 0.4f;
    }
  }

  public static void AddPolitburoCharactersSupport(
    GameState gameState,
    Characters character,
    float avgPowOf25)
  {
    if (!gameState.politBuro.Contains(character))
      return;
    gameState.characters[character].Power += 3f;
    if ((double) gameState.characters[character].Power >= (double) avgPowOf25)
      return;
    gameState.characters[character].Power = avgPowOf25;
  }

  public static (bool active, string description) GetTeachButtonStatus(
    GameState gameState,
    Characters character)
  {
    (bool, string) tuple1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND).AddReserveCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater).AddPoliticHasAnyPostCondition(gameState, character, false).AddCondition(LanguageManager.inst["politics_window", "teachNot"], gameState.characters[character].teachDayStart == DateTime.MinValue).AddCondition($"{LanguageManager.inst["doctrines_window", "noModif"]} «{LanguageManager.inst["modif_names", "modif91"]}»", !gameState.activeModificators.ContainsKey(91)).Finalize();
    (bool, string) tuple2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR).AddCharLevelCondition(gameState, character, CharacterInfo.PoliticCharacteristic.Diplomacy, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less).AddCharLevelCondition(gameState, character, CharacterInfo.PoliticCharacteristic.Thrift, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less).AddCharLevelCondition(gameState, character, CharacterInfo.PoliticCharacteristic.Intrigue, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less).Finalize();
    string str = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation().AddText(LanguageManager.inst["politics_window", "result"] ?? "").AddReserveAction(-25f).AddText(string.Format(LanguageManager.inst["politics_window", "resultDate"], gameState.characters[character].teachDayStart != DateTime.MinValue ? (object) gameState.characters[character].teachDayStart.AddYears(1).ToString("MM-yyyy") : (object) gameState.date.AddYears(1).ToString("MM-yyyy")) ?? "").AddPoliticLevel(gameState, character, CharacterInfo.PoliticCharacteristic.Diplomacy, 0.5f).AddPoliticLevel(gameState, character, CharacterInfo.PoliticCharacteristic.Thrift, 0.5f).AddPoliticLevel(gameState, character, CharacterInfo.PoliticCharacteristic.Intrigue, 0.5f).Finalize();
    return (tuple1.Item1 && tuple2.Item1, tuple1.Item2 + tuple2.Item2 + str);
  }

  public static void TickTeachButton(GameState gameState, CharacterInfo characterInfo)
  {
    if (!(characterInfo.teachDayStart != DateTime.MinValue))
      return;
    int year = characterInfo.teachDayStart.AddYears(1).Year;
    int month = characterInfo.teachDayStart.Month;
    int num1 = year;
    int num2 = month;
    if (gameState.date.Year < num1 || gameState.date.Month < num2)
      return;
    characterInfo.charExp[CharacterInfo.PoliticCharacteristic.Diplomacy] += 50f;
    characterInfo.charExp[CharacterInfo.PoliticCharacteristic.Thrift] += 50f;
    characterInfo.charExp[CharacterInfo.PoliticCharacteristic.Intrigue] += 50f;
    characterInfo.teachDayStart = DateTime.MinValue;
  }

  public static (bool, string) GetSuppressButtonStatus(GameState gameState, Characters character)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter.AddCondition(LanguageManager.inst["politics_window", "not_under_support"] ?? "", !gameState.characters[character].underSupport);
    (bool, string) tuple = conditionsFormatter.Finalize();
    string str = $"{LanguageManager.inst["conspiracy_desc", "twice"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "pp"]} -30</color>\n<color=blue>{LanguageManager.inst["conspiracy_desc", "power"]} -4</color>\n<color=red>{LanguageManager.inst["conspiracy_desc", "add_loyalty"]} -1</color>";
    return (tuple.Item1, $"{tuple.Item2}{str}");
  }

  public static void TickSuppress(GameState gameState, CharacterInfo characterInfo)
  {
    if (!characterInfo.underSuppress)
      return;
    if ((double) characterInfo.Power < 1.0)
    {
      characterInfo.underSuppress = false;
    }
    else
    {
      gameState.PoliticalPower -= 30f;
      characterInfo.Power -= 4f;
      --characterInfo.RelationsToPlayer;
    }
  }

  public static (bool, string) GetSurveillanceButtonStatus(
    GameState gameState,
    Characters character)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    conditionsFormatter.AddCondition(LanguageManager.inst["politics_window", "not_under_surveillance"], !gameState.characters[character].underSurveillance);
    conditionsFormatter.AddCondition($"<sprite=9> {LanguageManager.inst["politics_window", "more_reserve"]} 19", gameState.Reserve >= 20);
    conditionsFormatter.AddCondition($"<sprite=12> {LanguageManager.inst["politics_window", "more_KGB"]} 69", (double) gameState.SpecialServicesLoyalty >= 70.0);
    conditionsFormatter.AddCondition($"{PoliticUtils.GetPositionStringName(gameState, PoliticPosition.ChairmanOfTheKGB, true)} - {LanguageManager.inst["politics_window", "has_position"]}", gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].HasValue);
    conditionsFormatter.AddCondition($"{LanguageManager.inst["politics_window", "politician_loyality"]} {PoliticUtils.GetPositionStringName(gameState, PoliticPosition.ChairmanOfTheKGB, true)} {LanguageManager.inst["politics_window", "is_more"]} 70", (!gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].HasValue ? 0 : ((double) gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules) > 50.0 ? 1 : 0)) != 0);
    conditionsFormatter.AddCondition(LanguageManager.inst["politics_window", "not_under_support"], !gameState.characters[character].underSupport);
    (bool, string) tuple = conditionsFormatter.Finalize();
    string str = $"{LanguageManager.inst["conspiracy_desc", "twice"]}\n<color=red>{LanguageManager.inst["conspiracy_desc", "pp"]} -5\n{LanguageManager.inst["conspiracy_desc", "kgb_pow_ch"]} -1</color>\n{LanguageManager.inst["conspiracy_desc", "under_surv_get"]}";
    return (tuple.Item1, $"{tuple.Item2}{str}");
  }

  public static void TickSurveillance(GameState gameState, CharacterInfo characterInfo)
  {
    if (!characterInfo.underSurveillance)
      return;
    if (characterInfo.surveillanceUntil <= gameState.date || gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].HasValue && (double) gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules) < 50.0)
    {
      characterInfo.underSurveillance = false;
    }
    else
    {
      gameState.PoliticalPower -= 5f;
      --gameState.SpecialServices;
    }
  }

  public static bool CheckAllMinisters(GameState gameState)
  {
    return !((IEnumerable<PoliticPosition>) Enum.GetValues(typeof (PoliticPosition))).Any<PoliticPosition>((Func<PoliticPosition, bool>) (pos => !gameState.politicPositions[pos].HasValue && gameState.IfPositionPossible(pos)));
  }

  public static int GetPoliticNumberByPower(this Characters character, GameState gameState)
  {
    CharacterInfo currentInfo = gameState.characters[character];
    PoliticComparer comparer = new PoliticComparer();
    return gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (cha => cha.Value.status == CharacterInfo.PoliticStatus.Alive)).Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (cha => comparer.Compare((character, currentInfo), (cha.Key, cha.Value)) < 0)).Count<KeyValuePair<Characters, CharacterInfo>>();
  }

  public static float GetPowerByIntrigue(
    GameState gameState,
    CharacterInfo currentInfo,
    float coefficient)
  {
    return currentInfo.Power + (float) (currentInfo.charLevel[CharacterInfo.PoliticCharacteristic.Intrigue] - 3) * coefficient;
  }

  public static float GetRelationsTo(
    this Characters character1,
    Characters character2,
    GameState gameState,
    GameRules gameRules)
  {
    if (character1 == character2 || character1 == gameState.gameCharacter)
      throw new ArgumentException("Недопустимые аргументы метода: " + (character1 == gameState.gameCharacter ? "чар1 = игрок" : "чар1 == чар2"));
    return gameState.gameCharacter == character2 ? (float) PoliticUtils.CalculateBotToPlayerRelations(character1, gameState, gameRules) : (float) PoliticUtils.CalculateBotRelations(character1, character2, gameState, gameRules);
  }

  public static int GetNomenclaturaPrivilegesLevel(GameState gameState)
  {
    int nomenclaturaPrivilegesLevel = gameState.activeDecisions.Count<KeyValuePair<int, DecisionState>>((Func<KeyValuePair<int, DecisionState>, bool>) (c => c.Key >= 106 && c.Key < 112 /*0x70*/ && c.Value.enabled));
    if (gameState.expenses[ExpenseType.BribesToGenerals] + gameState.expenses[ExpenseType.BribesToIntellectuals] + gameState.expenses[ExpenseType.BribesToOfficials] + gameState.expenses[ExpenseType.BribesToSecretServices] > 0)
      ++nomenclaturaPrivilegesLevel;
    return nomenclaturaPrivilegesLevel;
  }

  public static int CalculateBotToPlayerRelations(
    Characters char1,
    GameState gameState,
    GameRules gameRules)
  {
    Characters gameCharacter = gameState.gameCharacter;
    int relationsToPlayer = (int) gameState.characters[char1].RelationsToPlayer;
    if (gameState.characters[char1].traits.Any<Traits>((Func<Traits, bool>) (t => t == Traits.Atlantophobe || t == Traits.StrongArm || t == Traits.Partocrat || t == Traits.ConspiracyTheorist || t == Traits.Radical)) && !gameState.characters[char1].traits.Any<Traits>((Func<Traits, bool>) (t => t == Traits.Chauvinist || t == Traits.Schemer || t == Traits.Intelligent)))
      relationsToPlayer += (int) ((double) gameState.SpecialServicesLoyalty - 50.0) / 10;
    if (gameState.characters[char1].traits.Any<Traits>((Func<Traits, bool>) (t => t == Traits.Atlantophobe || t == Traits.StrongArm || t == Traits.Maoist || t == Traits.ConspiracyTheorist || t == Traits.Radical)) && !gameState.characters[char1].traits.Any<Traits>((Func<Traits, bool>) (t => t == Traits.Chauvinist || t == Traits.Peaceful)))
      relationsToPlayer += (int) ((double) gameState.MilitaryStaffLoyalty - 50.0) / 10;
    return Mathf.Clamp(PoliticUtils.CalculateBotRelations(char1, gameCharacter, gameState, gameRules) + relationsToPlayer, 0, 100);
  }

  public static int CalculateBotRelations(
    Characters char1,
    Characters char2,
    GameState gameState,
    GameRules gameRules)
  {
    int num1 = 50;
    CharacterInfo character1 = gameState.characters[char1];
    CharacterInfo character2 = gameState.characters[char2];
    if (character2.traits.Any<Traits>((Func<Traits, bool>) (trait => character1.traits.Contains(trait))))
      num1 += 15;
    if (character2.traits.Any<Traits>((Func<Traits, bool>) (trait => trait >= Traits.ProSocialPatriot && trait <= Traits.ProNationalDemocrat && character1.traits.Contains(trait))))
      num1 += 20;
    int num2 = num1 - 15 * character1.traits.Where<Traits>((Func<Traits, bool>) (trait1 => character2.traits.Any<Traits>((Func<Traits, bool>) (trait2 => gameRules.traitsMutualExclusion[trait2].Contains(trait1))))).Count<Traits>() + 10 * (2 - Mathf.Abs(character1.traits.Where<Traits>((Func<Traits, bool>) (trait => trait >= Traits.ProSocialPatriot && trait <= Traits.ProNationalDemocrat)).FirstOrDefault<Traits>() - character2.traits.Where<Traits>((Func<Traits, bool>) (trait => trait >= Traits.ProSocialPatriot && trait <= Traits.ProNationalDemocrat)).FirstOrDefault<Traits>()));
    PoliticPosition? politicPosition = gameState.politicPositions[char2];
    PoliticPosition? desiredPosition = gameState.characters[char1].desiredPosition;
    if (politicPosition.GetValueOrDefault() == desiredPosition.GetValueOrDefault() & politicPosition.HasValue == desiredPosition.HasValue)
      num2 -= 40;
    if (character1.knownTraitors.Count > 0 && character1.knownTraitors.Contains(char2))
      num2 -= 40;
    return Mathf.Clamp(num2, 0, 100);
  }

  public static bool CalculateAntimaidan(GameState gameState)
  {
    return ((double) CountryUtils.GetAverageLoyalty(gameState) * 2.0 + (double) gameState.UnityLevel * 2.0 - (double) gameState.RadicalsPower + (double) gameState.LiberalizationLevel / 2.0 - (double) gameState.SelfFulfillment / 2.0) / 3.0 > 50.0;
  }

  public static bool CalculateELections(
    GameState gameState,
    GameRules gameRules,
    float coefficient = 1f,
    bool fourthYear = false)
  {
    if (gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft)
    {
      if (gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].number == 0 || !fourthYear)
      {
        IEnumerable<(Characters, float, Factions)> source1 = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter)).Select<KeyValuePair<Characters, CharacterInfo>, (Characters, float, Factions)>((Func<KeyValuePair<Characters, CharacterInfo>, (Characters, float, Factions)>) (pair => (pair.Key, pair.Key.GetRelationsTo(gameState.gameCharacter, gameState, gameRules), PoliticUtils.GetFactionFromPolitician(gameState, pair.Key))));
        Dictionary<Factions, int> dictionary = new Dictionary<Factions, int>();
        gameState.GetDisplayableParliamentState(dictionary);
        float num1 = 0.0f;
        foreach (KeyValuePair<Factions, int> keyValuePair in dictionary)
        {
          KeyValuePair<Factions, int> faction = keyValuePair;
          if (faction.Value > 0)
          {
            IEnumerable<(Characters, float, Factions)> source2 = source1.Where<(Characters, float, Factions)>((Func<(Characters, float, Factions), bool>) (pol => pol.Fac == faction.Key));
            float num2 = (float) source2.Count<(Characters, float, Factions)>((Func<(Characters, float, Factions), bool>) (pol => (double) pol.Rel > 50.0));
            float num3 = (float) source2.Count<(Characters, float, Factions)>((Func<(Characters, float, Factions), bool>) (pol => (double) pol.Rel <= 50.0));
            if ((double) num2 > 0.0)
            {
              float num4 = num2 / (num2 + num3);
              num1 += (float) faction.Value * num4;
            }
            else if ((double) num3 > 0.0)
              num1 += 0.0f;
            else
              num1 += (float) faction.Value;
          }
        }
        return (double) (num1 * coefficient) > (double) dictionary.Sum<KeyValuePair<Factions, int>>((Func<KeyValuePair<Factions, int>, int>) (dep => dep.Value)) / 2.0;
      }
      double averageLoyalty = (double) CountryUtils.GetAverageLoyalty(gameState);
      double num5 = (double) gameState.IntelligentsiaLoyalty - (double) gameState.RadicalsPower;
      Characters? politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs];
      int num6;
      if (!politicPosition.HasValue)
      {
        num6 = 0;
      }
      else
      {
        politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs];
        num6 = (double) politicPosition.Value.GetRelationsTo(gameState.gameCharacter, gameState, gameRules) > 50.0 ? 25 : -25;
      }
      double num7 = (double) num6;
      double num8 = num5 + num7;
      politicPosition = gameState.politicPositions[PoliticPosition.ChairmanOfTheCouncilOfMinisters];
      int num9;
      if (!politicPosition.HasValue)
      {
        num9 = 0;
      }
      else
      {
        politicPosition = gameState.politicPositions[PoliticPosition.ChairmanOfTheCouncilOfMinisters];
        num9 = (double) politicPosition.Value.GetRelationsTo(gameState.gameCharacter, gameState, gameRules) > 50.0 ? 25 : -25;
      }
      double num10 = (double) num9;
      double num11 = num8 + num10;
      politicPosition = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
      double num12;
      if (politicPosition.HasValue)
      {
        politicPosition = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
        if ((double) politicPosition.Value.GetRelationsTo(gameState.gameCharacter, gameState, gameRules) > 50.0)
        {
          num12 = (double) gameState.CorruptionLevel / 4.0;
          goto label_23;
        }
      }
      num12 = -(double) gameState.CorruptionLevel / 4.0;
label_23:
      double num13 = (num11 + num12) / 12.0;
      return (averageLoyalty + num13) * (double) coefficient > 50.0;
    }
    if (gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.BottomRight)
      return true;
    if (gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].number == 0 || !fourthYear)
    {
      IEnumerable<(Characters, CharacterInfo, float)> source3 = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter)).Select<KeyValuePair<Characters, CharacterInfo>, (Characters, CharacterInfo, float)>((Func<KeyValuePair<Characters, CharacterInfo>, (Characters, CharacterInfo, float)>) (pair => (pair.Key, pair.Value, pair.Key.GetRelationsTo(gameState.gameCharacter, gameState, gameRules))));
      IEnumerable<(Characters, CharacterInfo, float)> source4 = source3.Where<(Characters, CharacterInfo, float)>((Func<(Characters, CharacterInfo, float), bool>) (pol => (double) pol.Rel > 50.0));
      IEnumerable<(Characters, CharacterInfo, float)> source5 = source3.Where<(Characters, CharacterInfo, float)>((Func<(Characters, CharacterInfo, float), bool>) (pol => (double) pol.Rel <= 50.0));
      float num14 = source4.Sum<(Characters, CharacterInfo, float)>((Func<(Characters, CharacterInfo, float), float>) (pol => (float) ((double) pol.Rel * (double) pol.Value.Power * 0.009999999776482582)));
      float num15 = source5.Sum<(Characters, CharacterInfo, float)>((Func<(Characters, CharacterInfo, float), float>) (pol => (float) ((100.0 - (double) pol.Rel) * (double) pol.Value.Power * 0.009999999776482582)));
      Characters? politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
      double num16;
      if (!politicPosition.HasValue)
      {
        num16 = 0.0;
      }
      else
      {
        Dictionary<Characters, CharacterInfo> characters = gameState.characters;
        politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
        int key = (int) politicPosition.Value;
        double power = (double) characters[(Characters) key].Power;
        politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
        double num17 = (double) politicPosition.Value.GetRelationsTo(gameState.gameCharacter, gameState, gameRules) < 50.0 ? -1.0 : 1.0;
        num16 = power * num17;
      }
      float num18 = (float) num16;
      return (double) (num14 * coefficient) + (double) num18 > (double) num15;
    }
    double averageLoyalty1 = (double) CountryUtils.GetAverageLoyalty(gameState);
    Characters? politicPosition1 = gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs];
    int num19;
    if (!politicPosition1.HasValue)
    {
      num19 = 0;
    }
    else
    {
      politicPosition1 = gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs];
      num19 = (double) politicPosition1.Value.GetRelationsTo(gameState.gameCharacter, gameState, gameRules) > 50.0 ? 25 : -25;
    }
    politicPosition1 = gameState.politicPositions[PoliticPosition.SecondSecretary];
    int num20;
    if (!politicPosition1.HasValue)
    {
      num20 = 0;
    }
    else
    {
      politicPosition1 = gameState.politicPositions[PoliticPosition.SecondSecretary];
      num20 = (double) politicPosition1.Value.GetRelationsTo(gameState.gameCharacter, gameState, gameRules) > 50.0 ? 25 : -25;
    }
    double num21 = (double) (num19 + num20);
    politicPosition1 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
    double num22;
    if (politicPosition1.HasValue)
    {
      politicPosition1 = gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB];
      if ((double) politicPosition1.Value.GetRelationsTo(gameState.gameCharacter, gameState, gameRules) > 50.0)
      {
        num22 = (double) gameState.CorruptionLevel / 4.0;
        goto label_40;
      }
    }
    num22 = -(double) gameState.CorruptionLevel / 4.0;
label_40:
    double num23 = (num21 + num22) / 5.0;
    return (averageLoyalty1 + num23) * (double) coefficient > 50.0;
  }
}

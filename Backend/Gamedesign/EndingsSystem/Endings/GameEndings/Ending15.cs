using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.Ending;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem.Endings.GameEndings;

[Backend.Gamedesign.EndingsSystem.Ending(15)]
public class Ending15 : AbstractEnding
{
  public override List<EndingDrawInfo> GetEndingDrawInfos(GameState gameState)
  {
    int num = this.GetResultNumber(gameState).Value;
    if (!DoctrineUtils.IsOneParty(gameState) && HighCouncilUtils.GetLeadingFaction(gameState) == Factions.LiberalDemocracy && gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.DiplomacyLine].number == 1 && num < 2)
      AchievmentUtils.AddAchievementCondition(gameState, 1, 1);
    return new List<EndingDrawInfo>()
    {
      new EndingDrawInfo()
      {
        text = LanguageManager.inst["endings_names", "ending15"],
        header = string.Format(LanguageManager.inst["endings_desc", $"ending15var{num}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true)),
        markColor = Color.cyan,
        iconId = 15,
        useOldBackground = true
      }
    };
  }

  public override bool TestConditions(GameState gameState)
  {
    if (gameState.activeModificators.ContainsKey(34) || !this.GetResultNumber(gameState).HasValue)
      return false;
    return (double) gameState.WarheadsQuantity < 5.0 || (double) gameState.ArmyQuantityLevel < 5.0;
  }

  private int? GetResultNumber(GameState gameState)
  {
    if (gameState.Defcon < 5 && gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
      return new int?(0);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO && c.Value.nuclearPower && gameState.countries[gameState.playerCountry].militaryAlliance > Country.MilitaryAllianceType.PartnershipNATO)))
      return new int?(1);
    return gameState.currentWars.ContainsKey(Wars.ChineseWar) && gameState.endedWars.ContainsKey(Wars.ChineseWar) && gameState.countries[Countries.China].activeInGame && gameState.countries[Countries.China].economyAlliance == Country.EconomyAllianceType.None ? new int?(2) : new int?();
  }
}

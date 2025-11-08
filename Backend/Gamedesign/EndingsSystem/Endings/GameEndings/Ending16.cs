using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.Ending;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem.Endings.GameEndings;

[Backend.Gamedesign.EndingsSystem.Ending(16 /*0x10*/)]
public class Ending16 : AbstractEnding
{
  private int id = 16 /*0x10*/;

  public override List<EndingDrawInfo> GetEndingDrawInfos(GameState gameState)
  {
    string countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    string officialParliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState, 4, true);
    string politicFullName = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    string positionStringName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    string str = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    string leaderCallName = MinisterUtils.GetLeaderCallName(gameState, true);
    return new List<EndingDrawInfo>()
    {
      new EndingDrawInfo()
      {
        text = LanguageManager.inst["endings_names", $"ending{this.id}"],
        header = string.Format(LanguageManager.inst["endings_desc", $"ending{this.id}"], (object) countryName, (object) officialParliamentName, (object) positionStringName, (object) politicFullName, (object) str, (object) leaderCallName),
        markColor = Color.cyan,
        iconId = this.id,
        useOldBackground = true
      }
    };
  }

  public override bool TestConditions(GameState gameState) => false;
}

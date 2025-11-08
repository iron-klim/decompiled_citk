using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Achievments.Achievements.GameAchievments;

[Achievment(51)]
public class Achievment51 : GameAchievment
{
  public override bool CanBeOpened(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules)
  {
    HashSet<Countries> notNeeded = new HashSet<Countries>()
    {
      Countries.Cyprus,
      Countries.TurkCyprus,
      Countries.Austria,
      Countries.Sweden,
      Countries.Switzerland,
      Countries.Finland,
      Countries.Ireland
    };
    HashSet<Country.GovernmentType> governmentTypes = new HashSet<Country.GovernmentType>()
    {
      Country.GovernmentType.ConstructingCommunism,
      Country.GovernmentType.ConservativeSocialism,
      Country.GovernmentType.SocialistReformism,
      Country.GovernmentType.SocialismNationalSpecific,
      Country.GovernmentType.DemocraticSocialism,
      Country.GovernmentType.LeftPragmatism
    };
    HashSet<Country.PartyName> partyNames = new HashSet<Country.PartyName>()
    {
      Country.PartyName.CommunistParty,
      Country.PartyName.SocialistParty
    };
    return gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.NATO && gameRules.authoritarian_right.Contains(gameState.countries[gameState.playerCountry].governmentType.Value) && gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.zoneType == Country.ZoneType.WestEurope && !notNeeded.Contains(c.Key))).All<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou =>
    {
      if (cou.Value.militaryAlliance != Country.MilitaryAllianceType.NATO)
        return false;
      return governmentTypes.Contains(cou.Value.governmentType.Value) || partyNames.Contains(cou.Value.rulingPartyName);
    }));
  }
}

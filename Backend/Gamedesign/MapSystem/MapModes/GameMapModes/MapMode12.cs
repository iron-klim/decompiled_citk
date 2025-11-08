using Backend.Gamedesign.Utils;
using Backend.Managers;
using Backend.OtherUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.MapSystem.MapModes.GameMapModes;

[MapMode(12)]
public class MapMode12 : AbstractMapMode
{
  public override (string desc, string title)? GetCountryPopUp(
    Countries country,
    GameState gameState,
    GameRules gameRules)
  {
    Country country1 = gameState.countries[country];
    StringBuilder stringBuilder = new StringBuilder();
    bool flag = country != gameState.playerCountry && !CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country) && gameState.countries[country].puppetType > Country.PuppetType.EqualState && gameState.countries[country].zoneType == Country.ZoneType.SovietZone || gameState.countries[country].zoneType == Country.ZoneType.EastEurope && gameState.countries[country].economyAlliance == Country.EconomyAllianceType.None && gameState.countries[country].militaryAlliance == Country.MilitaryAllianceType.None;
    if (new HashSet<Countries>()
    {
      Countries.Egypt,
      Countries.Lebanon,
      Countries.Qatar,
      Countries.Kuwait,
      Countries.SaudiArabia,
      Countries.UAE,
      Countries.Jordan,
      Countries.Oman,
      Countries.Chile,
      Countries.Brazil,
      Countries.Argentina,
      Countries.Mexica
    }.Contains(country))
    {
      stringBuilder.AppendLine($"<color=blue>{LanguageManager.inst["buttons_desc", "button_EveryMonth"]}:</color>");
      for (int key = 123; key < 125; ++key)
      {
        Dictionary<Countries, DiplomacyButtonState> dictionary;
        string str = !gameState.activeDiplomacyButtons.TryGetValue(key, out dictionary) || !dictionary.ContainsKey(country) ? "#EA6144" : "#006400";
        stringBuilder.AppendLine($"<color={str}>— {LanguageManager.inst["buttons_names", $"button{key}var0"]}</color>");
      }
      return new (string, string)?((LanguageManager.inst["buttons_desc", "button_influence_available"], stringBuilder.ToString()));
    }
    if (country1.isCoupAvailable)
    {
      HashSet<int> first1 = new HashSet<int>()
      {
        49,
        50,
        51,
        53,
        54,
        59
      };
      HashSet<int> second1 = new HashSet<int>()
      {
        51,
        53,
        54
      };
      HashSet<int> first2 = new HashSet<int>()
      {
        11,
        55,
        56,
        57,
        58
      };
      HashSet<int> second2 = new HashSet<int>()
      {
        11,
        12,
        13,
        14
      };
      Dictionary<int, Dictionary<Countries, DiplomacyButtonState>> buttons = gameState.activeDiplomacyButtons;
      Dictionary<int, Dictionary<Countries, DiplomacyAcceptedButtonState>> timerButtons = gameState.acceptedDiplomacyButtons;
      Dictionary<Countries, DiplomacyButtonState> dictionary1;
      List<int> list1 = first1.Concat<int>((IEnumerable<int>) second1).Where<int>((Func<int, bool>) (buttonId => buttons.TryGetValue(buttonId, out dictionary1) && dictionary1.ContainsKey(country))).ToList<int>();
      Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary2;
      List<int> list2 = first2.Concat<int>((IEnumerable<int>) second2).Where<int>((Func<int, bool>) (buttonId => timerButtons.TryGetValue(buttonId, out dictionary2) && dictionary2.ContainsKey(country))).ToList<int>();
      Countries? puppetOf = country1.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
      {
        stringBuilder.AppendLine($"<color=blue>{LanguageManager.inst["buttons_desc", "button_EveryMonth"]}:</color>");
        foreach (int num in first1)
        {
          string str = list1.Contains(num) ? "#006400" : "#EA6144";
          stringBuilder.AppendLine($"<color={str}>— {LanguageManager.inst["buttons_names", $"button{num}var0"]}</color>");
        }
        stringBuilder.AppendLine($"<color=blue>{LanguageManager.inst["buttons_desc", "button_Once"]}:</color>");
        foreach (int Id in first2)
        {
          string str = list2.Contains(Id) ? "#EA6144" : "#006400";
          if (list2.Contains(Id))
            stringBuilder.AppendLine($"<color=#EA6144>— {LanguageManager.inst["buttons_names", $"button{Id}"]} ({CountryUtils.GetButtonEndDate(gameState, country, Id)})</color>");
          else
            stringBuilder.AppendLine($"<color={str}>— {LanguageManager.inst["buttons_names", $"button{Id}"]}</color>");
        }
      }
      else
      {
        stringBuilder.AppendLine($"<color=blue>{LanguageManager.inst["buttons_desc", "button_EveryMonth"]}:</color>");
        foreach (int num in second1)
        {
          string str = list1.Contains(num) ? "#006400" : "#EA6144";
          stringBuilder.AppendLine($"<color={str}>— {LanguageManager.inst["buttons_names", $"button{num}var0"]}</color>");
        }
        stringBuilder.AppendLine($"<color=blue>{LanguageManager.inst["buttons_desc", "button_Once"]}:</color>");
        foreach (int Id in second2)
        {
          string str = list2.Contains(Id) ? "#EA6144" : "#006400";
          if (list2.Contains(Id))
            stringBuilder.AppendLine($"<color=#EA6144>— {LanguageManager.inst["buttons_names", $"button{Id}"]} ({CountryUtils.GetButtonEndDate(gameState, country, Id)})</color>");
          else
            stringBuilder.AppendLine($"<color={str}>— {LanguageManager.inst["buttons_names", $"button{Id}"]}</color>");
        }
      }
      return new (string, string)?((LanguageManager.inst["buttons_desc", "button_influence_available"], stringBuilder.ToString()));
    }
    if (((!CountryUtils.IsBotCountryMultyParty(country1) ? 0 : (country1.zoneType == Country.ZoneType.WestEurope ? 1 : (country1.zoneType == Country.ZoneType.EastEurope ? 1 : 0))) | (flag ? 1 : 0)) == 0)
      return new (string, string)?();
    Countries europeCountry = CountryUtils.GetEuropeenCountryZone(gameState, country);
    string str1 = gameState.acceptedDiplomacyButtons.Any<KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>>>((Func<KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>>, bool>) (b => b.Key > 111 && b.Key < 123 && b.Value.ContainsKey(country))) ? "#006400" : "#EA6144";
    Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary3;
    string str2 = !gameState.acceptedDiplomacyButtons.TryGetValue(95, out dictionary3) || !dictionary3.ContainsKey(europeCountry) ? "#EA6144" : "#006400";
    stringBuilder.AppendLine($"<b>{LanguageManager.inst["icon_desc", "icon68"]}:</b> {CountryUtils.GetStringElectionDate(gameState, country)}");
    if (gameState.countries[country].economyAlliance == Country.EconomyAllianceType.EU)
    {
      stringBuilder.AppendLine($"<color=blue>{LanguageManager.inst["buttons_desc", "button_EveryMonth"]}:</color>");
      stringBuilder.AppendLine($"<color={str2}>— {LanguageManager.inst["buttons_names", $"button95{CountryUtils.GetZoneType(gameState, country)}0"]}</color>");
      for (int i = 96 /*0x60*/; i < 101; i++)
      {
        string str3 = gameState.activeDiplomacyButtons.Any<KeyValuePair<int, Dictionary<Countries, DiplomacyButtonState>>>((Func<KeyValuePair<int, Dictionary<Countries, DiplomacyButtonState>>, bool>) (b => b.Key == i && b.Value.ContainsKey(europeCountry))) ? "#006400" : "#EA6144";
        stringBuilder.AppendLine($"<color={str3}>— {LanguageManager.inst["buttons_names", $"button{i}var0"]}</color>");
      }
    }
    if (flag)
    {
      Dictionary<Countries, DiplomacyButtonState> dictionary4;
      string str4 = !gameState.activeDiplomacyButtons.TryGetValue(26, out dictionary4) || !dictionary4.ContainsKey(country) ? "#EA6144" : "#006400";
      stringBuilder.AppendLine($"<color={str4}>— {LanguageManager.inst["buttons_names", $"button{26}var0"]}</color>");
    }
    stringBuilder.AppendLine($"<color=blue>{LanguageManager.inst["buttons_desc", "button_Once"]}:</color>");
    stringBuilder.AppendLine($"<color={str1}>— {LanguageManager.inst["buttons_desc", "button113var0"]}</color>");
    for (int i = 108; i < 112 /*0x70*/; i++)
    {
      string str5 = gameState.acceptedDiplomacyButtons.Any<KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>>>((Func<KeyValuePair<int, Dictionary<Countries, DiplomacyAcceptedButtonState>>, bool>) (b => b.Key == i && b.Value.ContainsKey(country))) ? "#006400" : "#EA6144";
      stringBuilder.AppendLine($"<color={str5}>— {LanguageManager.inst["buttons_names", $"button{i}"]}</color>");
    }
    return new (string, string)?((LanguageManager.inst["buttons_desc", "button_influence_available"], stringBuilder.ToString()));
  }

  public override MapBorderType GetBorderType(
    Regions region1,
    Regions region2,
    GameState gameState,
    GameRules gameRules)
  {
    return gameState.regionsStorage[region1] == gameState.regionsStorage[region2] ? MapBorderType.None : MapBorderType.Opaque;
  }

  public override Color GetCountryRegionsColor(
    Countries country,
    Regions region,
    GameState gameState,
    GameRules gameRules)
  {
    Country country1 = gameState.countries[country];
    HashSet<Countries> countriesSet = new HashSet<Countries>();
    countriesSet.Add(Countries.Egypt);
    countriesSet.Add(Countries.Lebanon);
    countriesSet.Add(Countries.Qatar);
    countriesSet.Add(Countries.Kuwait);
    countriesSet.Add(Countries.SaudiArabia);
    countriesSet.Add(Countries.UAE);
    countriesSet.Add(Countries.Jordan);
    countriesSet.Add(Countries.Oman);
    countriesSet.Add(Countries.Chile);
    countriesSet.Add(Countries.Brazil);
    countriesSet.Add(Countries.Argentina);
    countriesSet.Add(Countries.Mexica);
    bool flag1 = country != gameState.playerCountry && !CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country) && gameState.countries[country].puppetType > Country.PuppetType.EqualState && gameState.countries[country].zoneType == Country.ZoneType.SovietZone || gameState.countries[country].zoneType == Country.ZoneType.EastEurope && gameState.countries[country].economyAlliance == Country.EconomyAllianceType.None && gameState.countries[country].militaryAlliance == Country.MilitaryAllianceType.None;
    bool flag2 = countriesSet.Contains(country) || country1.economyAlliance == Country.EconomyAllianceType.EU || country1.isCoupAvailable || CountryUtils.IsBotCountryMultyParty(country1) && (country1.zoneType == Country.ZoneType.WestEurope || country1.zoneType == Country.ZoneType.EastEurope);
    HashSet<int> source = new HashSet<int>()
    {
      26,
      49,
      50,
      51,
      53,
      54,
      59,
      51,
      53,
      54,
      51,
      53,
      54,
      95,
      96 /*0x60*/,
      97,
      98,
      99,
      100,
      123,
      124
    };
    if (flag2 | flag1)
    {
      Countries? puppetOf = country1.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
      {
        Dictionary<Countries, DiplomacyButtonState> dictionary;
        return !source.Any<int>((Func<int, bool>) (c => gameState.activeDiplomacyButtons.TryGetValue(c, out dictionary) && dictionary.ContainsKey(country))) ? gameRules.governmentTypeTypeColors[Country.GovernmentType.ConservativeSocialism].FromTupleToColor() : gameRules.governmentTypeTypeColors[Country.GovernmentType.SocialismNationalSpecific].FromTupleToColor();
      }
    }
    if (!(flag2 | flag1))
      return Color.white;
    Dictionary<Countries, DiplomacyButtonState> dictionary1;
    return !source.Any<int>((Func<int, bool>) (c => gameState.activeDiplomacyButtons.TryGetValue(c, out dictionary1) && dictionary1.ContainsKey(country))) ? gameRules.governmentTypeTypeColors[Country.GovernmentType.SocialDemocracy].FromTupleToColor() : gameRules.governmentTypeTypeColors[Country.GovernmentType.LeftPragmatism].FromTupleToColor();
  }
}

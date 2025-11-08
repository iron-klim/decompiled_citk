using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.DoctrinesSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.Ending;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem.Endings.GameEndings;

[Backend.Gamedesign.EndingsSystem.Ending(18)]
public class Ending18 : AbstractEnding
{
  private readonly int id = 18;

  public override bool CanContinueGameAfterEnding => true;

  public override List<EndingDrawInfo> GetEndingDrawInfos(GameState gameState)
  {
    List<string> eventsParametres = EventUtils.CreateEventsParametres(gameState);
    return new List<EndingDrawInfo>()
    {
      new EndingDrawInfo()
      {
        header = this.GetEndingDescription(gameState, eventsParametres),
        text = EventUtils.FormatEndingTitleDescription(this.id, 4),
        markColor = Color.blue,
        iconId = 22
      },
      new EndingDrawInfo()
      {
        header = this.GetPoliticalSystemDescription(gameState, eventsParametres),
        text = EventUtils.FormatEndingTitleDescription(this.id, 0),
        markColor = Color.red,
        iconId = 18
      },
      new EndingDrawInfo()
      {
        header = this.GetEconomicSystemDescription(gameState, eventsParametres),
        text = EventUtils.FormatEndingTitleDescription(this.id, 1),
        markColor = Color.cyan,
        iconId = 19
      },
      new EndingDrawInfo()
      {
        header = this.GetDiplomacyDescription(gameState, eventsParametres),
        text = EventUtils.FormatEndingTitleDescription(this.id, 2),
        markColor = Color.yellow,
        iconId = 20
      },
      new EndingDrawInfo()
      {
        header = this.GetScienceDescription(gameState, eventsParametres),
        text = EventUtils.FormatEndingTitleDescription(this.id, 3),
        markColor = Color.green,
        iconId = 21
      }
    };
  }

  public override bool TestConditions(GameState gameState)
  {
    return gameState.date.Year >= 2000 && !gameState.continuedGameAfterTheEnding;
  }

  private string GetEndingDescription(GameState gameState, List<string> add)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine($"<align=center><b>{EventUtils.FormatEndingDescription(this.id, 434, (string) null, add.ToArray())}</align></b>");
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, 435, (string) null, add.ToArray()));
    return stringBuilder.ToString();
  }

  private string GetScienceDescription(GameState gameState, List<string> add)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine($"<align=center><b>{EventUtils.FormatEndingDescription(this.id, 398, (string) null, add.ToArray())}</align></b>");
    if (gameState.eventsDone.ContainsKey(243))
      stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, 399, (string) null, add.ToArray()));
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetMoonScienceNumber(gameState), (string) null, add.ToArray()));
    if (gameState.activeModificators.ContainsKey(27))
      stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, 412, (string) null, add.ToArray()));
    stringBuilder.AppendLine($"<align=center><b>{EventUtils.FormatEndingDescription(this.id, 404, (string) null, add.ToArray())}</align></b>");
    stringBuilder.Append(EventUtils.FormatEndingDescription(this.id, this.GetEnergyPowerNumber(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetEcologyNumber(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine($"<align=center><b>{EventUtils.FormatEndingDescription(this.id, 419, (string) null, add.ToArray())}</align></b>");
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetAgricultureNumber(gameState), (string) null, add.ToArray()));
    ModificatorState modificatorState;
    if (gameState.activeModificators.TryGetValue(7, out modificatorState) && modificatorState.level == 1 || (double) gameState.AgroEffectiveness < 60.0)
      stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, 418, (string) null, add.ToArray()));
    stringBuilder.AppendLine($"<align=center><b>{EventUtils.FormatEndingDescription(this.id, 420, (string) null, add.ToArray())}</align></b>");
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetAutomatisationNumber(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetComputerNumber(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine($"<align=center><b>{EventUtils.FormatEndingDescription(this.id, 428, (string) null, add.ToArray())}</align></b>");
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetArmyTechNumber(gameState), (string) null, add.ToArray()));
    return stringBuilder.ToString();
  }

  private int GetArmyTechNumber(GameState gameState)
  {
    if (gameState.acceptedDecisions.Contains(54))
      return 429;
    if (gameState.acceptedDecisions.Contains(59))
      return 430;
    TechnologyStatus[] army;
    if (gameState.technologies.TryGetValue(ScienceTree.Military, out army) && army.Length > 8 && Enumerable.Range(0, 4).Any<int>((Func<int, bool>) (level => army[level].state == TechnologyStatus.TechnologyState.Completed)))
      return 431;
    TechnologyStatus[] army2;
    return gameState.technologies.TryGetValue(ScienceTree.Military, out army2) && army2.Length > 8 && Enumerable.Range(5, 4).Any<int>((Func<int, bool>) (level => army2[level].state == TechnologyStatus.TechnologyState.Completed)) ? 432 : 433;
  }

  private int GetComputerNumber(GameState gameState)
  {
    if (gameState.eventsDone.ContainsKey(253) && gameState.activeModificators.ContainsKey(23))
      return 424;
    if (gameState.activeModificators.ContainsKey(23))
      return 425;
    TechnologyStatus[] computerTechs;
    return gameState.technologies.TryGetValue(ScienceTree.Computers, out computerTechs) && computerTechs.Length > 8 && Enumerable.Range(0, 4).Any<int>((Func<int, bool>) (level => computerTechs[level].state == TechnologyStatus.TechnologyState.Completed)) ? 426 : 427;
  }

  private int GetAutomatisationNumber(GameState gameState)
  {
    if (gameState.acceptedDecisions.Contains(22))
      return 421;
    TechnologyStatus[] computerTechs;
    return gameState.technologies.TryGetValue(ScienceTree.Computers, out computerTechs) && computerTechs.Length > 8 && Enumerable.Range(5, 4).Any<int>((Func<int, bool>) (level => computerTechs[level].state == TechnologyStatus.TechnologyState.Completed)) ? 422 : 423;
  }

  private int GetAgricultureNumber(GameState gameState)
  {
    if (gameState.acceptedDecisions.Contains(48 /*0x30*/) && gameState.acceptedDecisions.Contains(44))
      return 413;
    TechnologyStatus[] agr1;
    if (gameState.technologies.TryGetValue(ScienceTree.Agriculture, out agr1) && agr1.Length > 8 && Enumerable.Range(5, 4).Any<int>((Func<int, bool>) (level => agr1[level].state == TechnologyStatus.TechnologyState.Completed)))
      return 414;
    TechnologyStatus[] agr;
    if (gameState.technologies.TryGetValue(ScienceTree.Agriculture, out agr) && agr.Length > 8 && Enumerable.Range(0, 4).Any<int>((Func<int, bool>) (level => agr[level].state == TechnologyStatus.TechnologyState.Completed)))
      return 415;
    return !gameState.technologies.Any<KeyValuePair<ScienceTree, TechnologyStatus[]>>((Func<KeyValuePair<ScienceTree, TechnologyStatus[]>, bool>) (t => t.Key == ScienceTree.Agriculture && ((IEnumerable<TechnologyStatus>) t.Value).Any<TechnologyStatus>((Func<TechnologyStatus, bool>) (t1 => t1.state == TechnologyStatus.TechnologyState.Completed)))) ? 416 : 417;
  }

  private int GetEcologyNumber(GameState gameState)
  {
    float ecology = gameState.Ecology;
    return (double) ecology <= 70.0 ? ((double) ecology > 40.0 ? 410 : 411) : ((double) ecology >= 90.0 ? 408 : 409);
  }

  private int GetEnergyPowerNumber(GameState gameState)
  {
    StringBuilder stringBuilder = new StringBuilder();
    if (gameState.activeModificators.ContainsKey(60))
      return 405;
    return gameState.acceptedDecisions.Contains(63 /*0x3F*/) ? 406 : 407;
  }

  private int GetMoonScienceNumber(GameState gameState)
  {
    StringBuilder stringBuilder = new StringBuilder();
    if (gameState.eventsDone.ContainsKey(242))
      return 400;
    if (gameState.activeModificators[66].level > 0)
      return 401;
    return gameState.countries[Countries.USA].activeInGame && gameState.technologies[ScienceTree.American][3].state == TechnologyStatus.TechnologyState.Completed && !gameState.acceptedDecisions.Contains(75) ? 402 : 403;
  }

  private string GetDiplomacyDescription(GameState gameState, List<string> add)
  {
    StringBuilder stringBuilder = new StringBuilder();
    HashSet<Regions> regionsOfCountry = CountryUtils.GetRegionsOfCountry(gameState, Countries.USSR);
    stringBuilder.AppendLine($"<align=center><b>{CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.EU, true)}</align></b>");
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetDiplomacyEUNumber(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine($"<align=center><b>{CountryUtils.GetMilitaryAllianceName(gameState, Country.MilitaryAllianceType.NATO, true)}</align></b>");
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetDiplomacyNATONumber(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine($"<align=center><b>{CountryUtils.GetCountryName(gameState, Countries.USSR)}</align></b>");
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetSovietPowerNumber(gameState), (string) null, add.ToArray()));
    if (regionsOfCountry.Contains(Regions.MainPoland) || regionsOfCountry.Contains(Regions.Finland) || regionsOfCountry.Contains(Regions.Alaska))
      stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetSovietImpireNumber(gameState), (string) null, add.ToArray()));
    if (regionsOfCountry.Count > 50)
    {
      if (regionsOfCountry.Contains(Regions.KVZHD))
        stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, 356, (string) null, add.ToArray()));
      if (regionsOfCountry.Contains(Regions.InnerMongolia) || regionsOfCountry.Contains(Regions.Manchuria) || regionsOfCountry.Contains(Regions.Qinghai) || regionsOfCountry.Contains(Regions.Tibet) || regionsOfCountry.Contains(Regions.Uyghuristan))
        stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, 357, (string) null, add.ToArray()));
      if (regionsOfCountry.Contains(Regions.PanamaCanal))
        stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, 349, (string) null, add.ToArray()));
    }
    stringBuilder.AppendLine($"<align=center><b>{EventUtils.FormatEndingDescription(this.id, 46, (string) null, add.ToArray())}</align></b>");
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetColWarNumber(gameState), (string) null, add.ToArray()));
    Countries? puppetOf1 = gameState.countries[Countries.Albania].puppetOf;
    Countries countries1 = Countries.USSR;
    if (!(puppetOf1.GetValueOrDefault() == countries1 & puppetOf1.HasValue) && gameState.countries[Countries.Albania].economyAlliance != Country.EconomyAllianceType.COMECON)
    {
      Countries? puppetOf2 = gameState.countries[gameState.regionsStorage[Regions.MainSerbia]].puppetOf;
      Countries countries2 = Countries.USSR;
      if (!(puppetOf2.GetValueOrDefault() == countries2 & puppetOf2.HasValue) && gameState.countries[gameState.regionsStorage[Regions.MainSerbia]].economyAlliance != Country.EconomyAllianceType.COMECON)
        goto label_12;
    }
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetAlbaniaYugoslavia(gameState), (string) null, add.ToArray()));
label_12:
    stringBuilder.AppendLine($"<align=center><b>{EventUtils.FormatEndingDescription(this.id, 397, (string) null, add.ToArray())}</align></b>");
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetThirdWorldNumber(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetFranceThirdWorldNumber(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetChinaResultNumber(gameState), (string) null, add.ToArray()));
    return stringBuilder.ToString();
  }

  private int GetColWarNumber(GameState gameState)
  {
    bool flag1 = !string.IsNullOrEmpty(CountryUtils.GetStringEnemiesAlliances(gameState));
    bool flag2 = !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame || c.Key == gameState.playerCountry)
        return false;
      Countries? puppetOf = c.Value.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      return !(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue);
    }));
    Country.GovernmentType governmentType = gameState.countries[Countries.USSR].governmentType.Value;
    bool flag3 = GameStateManager.inst.GameRules.authoritarian_left.Contains(governmentType) || governmentType == Country.GovernmentType.ConservativeSocialism || governmentType == Country.GovernmentType.SocialistReformism || governmentType == Country.GovernmentType.DemocraticSocialism || gameState.partyStates.Any<KeyValuePair<Factions, MultiPartyClass>>((Func<KeyValuePair<Factions, MultiPartyClass>, bool>) (t => t.Value.nameType == 3));
    if (gameState.eventsDone.ContainsKey(288) | flag2)
      return !flag3 ? 370 : 369;
    EventCompletionState eventCompletionState;
    if (!flag1 || gameState.eventsDone.TryGetValue(214, out eventCompletionState) && eventCompletionState.choice == 1)
      return 371;
    if (gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.NATO && gameState.countries[Countries.Britain].militaryAlliance == Country.MilitaryAllianceType.NATO && gameState.countries[Countries.USSR].militaryAlliance != Country.MilitaryAllianceType.PartnershipNATO)
      return 372;
    if (gameState.countries[Countries.USSR].militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO || gameState.countries[Countries.USA].activeInGame && (gameState.Defcon == 5 && gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom || gameState.activeDiplomacyButtons.ContainsKey(37)))
      return 373;
    if (flag1)
    {
      if (!gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (c.Value.activeInGame && c.Key != gameState.playerCountry)
        {
          Countries? puppetOf = c.Value.puppetOf;
          Countries countries = Countries.USSR;
          if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue || c.Value.economyAlliance == Country.EconomyAllianceType.COMECON)
          {
            Country.ZoneType zoneType = c.Value.zoneType;
            return (zoneType == Country.ZoneType.WestEurope ? 0 : (zoneType != Country.ZoneType.EastEurope ? 1 : 0)) == 0;
          }
        }
        return false;
      })))
        return 374;
      if (gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (c.Value.activeInGame && c.Key != gameState.playerCountry)
        {
          Countries? puppetOf = c.Value.puppetOf;
          Countries countries = Countries.USSR;
          if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue || c.Value.economyAlliance == Country.EconomyAllianceType.COMECON)
          {
            Country.ZoneType zoneType = c.Value.zoneType;
            return (zoneType == Country.ZoneType.WestEurope ? 0 : (zoneType != Country.ZoneType.EastEurope ? 1 : 0)) == 0;
          }
        }
        return false;
      })) > 7 || this.GetThirdWorldNumber(gameState) < 380)
        return 375;
    }
    return 376;
  }

  private int GetThirdWorldNumber(GameState gameState)
  {
    HashSet<Countries> greatPowers = new HashSet<Countries>()
    {
      Countries.France,
      Countries.China,
      Countries.Britain,
      Countries.USA
    };
    HashSet<Countries> hashSet = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame)
        return false;
      if (c.Value.isCoupAvailable)
        return true;
      Country.ZoneType zoneType = c.Value.zoneType;
      int num;
      switch (zoneType)
      {
        case Country.ZoneType.Africa:
        case Country.ZoneType.SouthAmerica:
          num = 0;
          break;
        default:
          num = zoneType != Country.ZoneType.SouthEastAsia ? 1 : 0;
          break;
      }
      return num == 0;
    })).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (c => c.Key)).ToHashSet<Countries>();
    int num1 = hashSet.Any<Countries>((Func<Countries, bool>) (c => gameState.countries[c].puppetOf.HasValue && greatPowers.Contains(gameState.countries[c].puppetOf.Value))) ? 1 : 0;
    int num2 = hashSet.Count<Countries>((Func<Countries, bool>) (c =>
    {
      if (!gameState.countries[c].puppetOf.HasValue)
        return false;
      Countries? puppetOf = gameState.countries[c].puppetOf;
      Countries countries = Countries.USSR;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }));
    bool flag = gameState.doctrines[DoctrineType.InternationalDepartment].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.InternationalDepartment].number == 1;
    return num1 == 0 ? (flag ? 378 : 377) : ((double) num2 > (double) hashSet.Count * 0.5 ? (flag ? 380 : 379) : (num2 < 10 ? 381 : 382));
  }

  private int GetFranceThirdWorldNumber(GameState gameState)
  {
    int num1 = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame)
        return false;
      if (c.Value.isCoupAvailable)
        return true;
      Country.ZoneType zoneType = c.Value.zoneType;
      int num2;
      switch (zoneType)
      {
        case Country.ZoneType.Africa:
        case Country.ZoneType.SouthAmerica:
          num2 = 0;
          break;
        default:
          num2 = zoneType != Country.ZoneType.SouthEastAsia ? 1 : 0;
          break;
      }
      return num2 == 0;
    })).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (c => c.Key)).ToHashSet<Countries>().Count<Countries>((Func<Countries, bool>) (c =>
    {
      if (!gameState.countries[c].puppetOf.HasValue)
        return false;
      Countries? puppetOf = gameState.countries[c].puppetOf;
      Countries countries = Countries.France;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }));
    if (num1 <= 0)
      return 383;
    if (num1 > 15)
      return 384;
    return num1 < 6 ? 385 : 386;
  }

  private int GetChinaResultNumber(GameState gameState)
  {
    if (!gameState.countries[Countries.China].activeInGame)
      return 387;
    if (gameState.currentWars.ContainsKey(Wars.ChineseWar))
      return 388;
    if (gameState.regionsStorage[Countries.China].Count <= 3)
      return 389;
    if (gameState.countries[Countries.China].economyAlliance == Country.EconomyAllianceType.COMECON)
      return 390;
    if (!gameState.endedWars.ContainsKey(Wars.ChineseWar) && gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame)
        return false;
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.China;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    })) > 2)
      return 391;
    return gameState.activeDiplomacyButtons.ContainsKey(60) ? 392 : 393;
  }

  private int GetAlbaniaYugoslavia(GameState gameState)
  {
    Countries? puppetOf1 = gameState.countries[Countries.Albania].puppetOf;
    Countries countries1 = Countries.USSR;
    Countries? puppetOf2;
    if (puppetOf1.GetValueOrDefault() == countries1 & puppetOf1.HasValue || gameState.countries[Countries.Albania].economyAlliance == Country.EconomyAllianceType.COMECON)
    {
      puppetOf2 = gameState.countries[gameState.regionsStorage[Regions.MainSerbia]].puppetOf;
      Countries countries2 = Countries.USSR;
      if (puppetOf2.GetValueOrDefault() == countries2 & puppetOf2.HasValue || gameState.countries[gameState.regionsStorage[Regions.MainSerbia]].economyAlliance == Country.EconomyAllianceType.COMECON)
        return 394;
    }
    puppetOf2 = gameState.countries[Countries.Albania].puppetOf;
    Countries countries3 = Countries.USSR;
    return puppetOf2.GetValueOrDefault() == countries3 & puppetOf2.HasValue || gameState.countries[Countries.Albania].economyAlliance == Country.EconomyAllianceType.COMECON ? 395 : 396;
  }

  private int GetSovietImpireNumber(GameState gameState)
  {
    HashSet<Regions> regionsOfCountry = CountryUtils.GetRegionsOfCountry(gameState, Countries.USSR);
    if (regionsOfCountry.Contains(Regions.MainPoland) && regionsOfCountry.Contains(Regions.Finland) && regionsOfCountry.Contains(Regions.Alaska))
      return 358;
    return regionsOfCountry.Contains(Regions.MainPoland) && regionsOfCountry.Contains(Regions.Finland) ? 359 : 360;
  }

  private int GetSovietPowerNumber(GameState gameState)
  {
    GameRules gameRules = GameStateManager.inst.GameRules;
    HashSet<Regions> regionsOfCountry = CountryUtils.GetRegionsOfCountry(gameState, Countries.USSR);
    HashSet<Regions> sovietStartedRegions = gameRules.sovietStartedRegions;
    HashSet<Regions> hashSet = sovietStartedRegions.Union<Regions>((IEnumerable<Regions>) gameRules.sovietPossibleRegions).ToHashSet<Regions>();
    sovietStartedRegions.IsSubsetOf((IEnumerable<Regions>) regionsOfCountry);
    bool flag = !new HashSet<Countries>()
    {
      Countries.Latvia,
      Countries.Litva,
      Countries.Estonia,
      Countries.Russia,
      Countries.Ukraine,
      Countries.Belorussia,
      Countries.Moldavia,
      Countries.Tajikistan,
      Countries.Uzbekistan,
      Countries.Turkmenia,
      Countries.Kyrgizia,
      Countries.Kazakhstan,
      Countries.Armenia,
      Countries.Azerbaijan,
      Countries.Georgia
    }.IsSubsetOf((IEnumerable<Countries>) CountryUtils.GetRepublicsOfPlayerKeys(gameState).ToHashSet<Countries>());
    sovietStartedRegions.Remove(Regions.SouthKuriles);
    regionsOfCountry.Remove(Regions.SouthKuriles);
    regionsOfCountry.Where<Regions>((Func<Regions, bool>) (region => !sovietStartedRegions.Contains(region))).ToList<Regions>();
    Debug.Log((object) regionsOfCountry.Count);
    Debug.Log((object) hashSet.Count);
    Debug.Log((object) CountryUtils.GetRepublicsOfPlayerKeys(gameState).Count);
    if (regionsOfCountry.Count >= hashSet.Count)
      return 350;
    if (!gameState.activeModificators.ContainsKey(97) & flag && regionsOfCountry.Count >= sovietStartedRegions.Count)
      return 351;
    if (regionsOfCountry.Count > sovietStartedRegions.Count)
      return 352;
    if (regionsOfCountry.Count < 50)
    {
      if (regionsOfCountry.Count > 45)
        return 354;
      if (regionsOfCountry.Count < 35)
        return 355;
    }
    return 353;
  }

  private int GetDiplomacyNATONumber(GameState gameState)
  {
    if (!gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      return 361;
    if (gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.NATO && gameState.countries[Countries.Britain].militaryAlliance == Country.MilitaryAllianceType.NATO)
      return 362;
    if (gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.NATO && gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)) && gameState.countries[Countries.USSR].militaryAlliance != Country.MilitaryAllianceType.PartnershipNATO)
      return 363;
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)) && gameState.countries[Countries.USSR].militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO && gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
      return 364;
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)) && gameState.countries[Countries.USSR].militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO)
      return 365;
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)) && gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && (c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO || c.Value.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO) && c.Value.zoneType == Country.ZoneType.EastEurope)) > 2)
      return 366;
    return gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame)
        return false;
      return c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO || c.Value.militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO;
    })) < 6 ? 367 : 368;
  }

  private int GetDiplomacyEUNumber(GameState gameState)
  {
    if (!gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == Country.EconomyAllianceType.EU)))
      return 47;
    EventCompletionState eventCompletionState1;
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == Country.EconomyAllianceType.EU)) && gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.EU && (gameState.eventsDone.TryGetValue(316, out eventCompletionState1) && eventCompletionState1.choice == 0 || gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == Country.EconomyAllianceType.EU && c.Key != gameState.playerCountry)).All<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.USSR;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }))))
      return 48 /*0x30*/;
    EventCompletionState eventCompletionState2;
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.EU)) && gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.EU && (!gameState.eventsDone.TryGetValue(316, out eventCompletionState2) || eventCompletionState2.choice >= 4) && gameState.marketCaptured.All<KeyValuePair<MarketEuropeZone, float>>((Func<KeyValuePair<MarketEuropeZone, float>, bool>) (m => (double) m.Value > 50.0)))
      return 49;
    EventCompletionState eventCompletionState3;
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.EU)) && gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.EU && (!gameState.eventsDone.TryGetValue(316, out eventCompletionState3) || eventCompletionState3.choice >= 4))
      return 50;
    if (gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.EU)) > 15)
      return 51;
    return gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.EU)) < 6 ? 52 : 53;
  }

  private int GetEconomicSystemNumber(GameState gameState)
  {
    DoctrineState doctrine = gameState.doctrines[DoctrineType.TypeOfEconomy];
    if (this.GetMarxismGenerismeCondition(gameState))
      return 155;
    if (gameState.activeModificators.ContainsKey(96 /*0x60*/) || gameState.activeDecisions.ContainsKey(23))
      return 11;
    if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.Top && doctrine.number > 0)
      return 250;
    if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.Top && doctrine.number == 0)
      return 251;
    if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.TopLeft)
      return 252;
    if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.TopRight)
      return 12;
    if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.Central)
      return 253;
    if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine.number == 0)
      return 254;
    if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine.number == 1)
      return 16 /*0x10*/;
    if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine.number == 2)
      return 17;
    if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.Bottom && doctrine.number == 0)
      return (int) byte.MaxValue;
    if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.Bottom && doctrine.number == 1)
      return 14;
    if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.Bottom && doctrine.number == 2)
      return 256 /*0x0100*/;
    if (doctrine.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine.number == 0)
      return 13;
    return doctrine.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine.number == 1 ? 257 : 15;
  }

  private int GetSubEconomicTradeUnionNumber(GameState gameState)
  {
    DoctrineState doctrine1 = gameState.doctrines[DoctrineType.TypeOfEconomy];
    DoctrineState doctrine2 = gameState.doctrines[DoctrineType.TradeUnions];
    if (doctrine1.branch == AbstractDoctrine.DoctrineBranchType.Top || doctrine1.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine1.number <= 1)
    {
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central || doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 0)
        return 60;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 1)
        return 61;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 2)
        return 62;
      return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 1 ? 63 /*0x3F*/ : 64 /*0x40*/;
    }
    if (DoctrineUtils.IsPlannedEconomy(gameState))
    {
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central || doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 0)
        return 65;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 1)
        return 66;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 2)
        return 67;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 0)
        return 68;
      return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 1 ? 69 : 70;
    }
    if (DoctrineUtils.IsTransisitionalEconomy(gameState))
    {
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central || doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 0)
        return 71;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 1)
        return 72;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 2)
        return 73;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 0)
        return 74;
      return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 1 ? 75 : 76;
    }
    if (doctrine1.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine1.number == 2)
    {
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central || doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 0)
        return 77;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number >= 1)
        return 78;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 0)
        return 79;
      return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 1 ? 80 /*0x50*/ : 81;
    }
    if (doctrine1.branch == AbstractDoctrine.DoctrineBranchType.Bottom && doctrine1.number == 2)
    {
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central || doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 0)
        return 82;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 1)
        return 83;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 2)
        return 84;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 0)
        return 85;
      return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 1 ? 86 : 87;
    }
    if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central || doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 0)
      return 88;
    if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number >= 1)
      return 89;
    if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 0)
      return 90;
    return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 1 ? 91 : 92;
  }

  private int GetSubEconomicLabourFreedomNumber(GameState gameState)
  {
    DoctrineState doctrine1 = gameState.doctrines[DoctrineType.TypeOfEconomy];
    DoctrineState doctrine2 = gameState.doctrines[DoctrineType.LabourFreedoms];
    if (doctrine1.branch == AbstractDoctrine.DoctrineBranchType.Top || doctrine1.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine1.number <= 1)
    {
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Top && doctrine2.number >= 1)
        return 93;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Top && doctrine2.number == 0 || doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central)
        return 94;
      return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Bottom && doctrine2.number == 0 ? 95 : 96 /*0x60*/;
    }
    if (DoctrineUtils.IsPlannedEconomy(gameState))
    {
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Top && doctrine2.number >= 1)
        return 97;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Top && doctrine2.number == 0 || doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central)
        return 98;
      return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Bottom && doctrine2.number == 0 ? 99 : 100;
    }
    if (DoctrineUtils.IsTransisitionalEconomy(gameState))
    {
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Top && doctrine2.number >= 1)
        return 101;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Top && doctrine2.number == 0 || doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central)
        return 102;
      return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Bottom && doctrine2.number == 0 ? 103 : 104;
    }
    if (doctrine1.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine1.number == 2)
    {
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Top && doctrine2.number >= 1)
        return 105;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Top && doctrine2.number == 0 || doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central)
        return 106;
      return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Bottom && doctrine2.number == 0 ? 107 : 108;
    }
    if (doctrine1.branch == AbstractDoctrine.DoctrineBranchType.Bottom && doctrine1.number == 2)
    {
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Top && doctrine2.number >= 1)
        return 109;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Top && doctrine2.number == 0 || doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central)
        return 110;
      return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Bottom && doctrine2.number == 0 ? 111 : 112 /*0x70*/;
    }
    if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Top && doctrine2.number >= 1)
      return 113;
    if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Top && doctrine2.number == 0 || doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central)
      return 114;
    return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Bottom && doctrine2.number == 0 ? 115 : 116;
  }

  private int GetSubEconomicTaxesNumber(GameState gameState)
  {
    DoctrineState doctrine1 = gameState.doctrines[DoctrineType.TypeOfEconomy];
    DoctrineState doctrine2 = gameState.doctrines[DoctrineType.Taxation];
    if (doctrine1.branch == AbstractDoctrine.DoctrineBranchType.Top || doctrine1.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine1.number <= 1)
    {
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central)
        return 117;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft)
        return 118;
      return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 0 ? 119 : 120;
    }
    if (DoctrineUtils.IsPlannedEconomy(gameState))
    {
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central)
        return 121;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft)
        return 122;
      return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 0 ? 123 : 124;
    }
    if (DoctrineUtils.IsTransisitionalEconomy(gameState))
    {
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central)
        return 125;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number <= 1)
        return 126;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 2)
        return (int) sbyte.MaxValue;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 0)
        return 128 /*0x80*/;
      return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 1 ? 129 : 130;
    }
    if (doctrine1.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine1.number == 2)
    {
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central)
        return 131;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number <= 1)
        return 132;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 2)
        return 133;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 0)
        return 134;
      return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 1 ? 135 : 136;
    }
    if (doctrine1.branch == AbstractDoctrine.DoctrineBranchType.Bottom && doctrine1.number == 2)
    {
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central)
        return 137;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number <= 1)
        return 138;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 2)
        return 139;
      if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 0)
        return 140;
      return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 1 ? 141 : 142;
    }
    if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.Central)
      return 143;
    if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number <= 1)
      return 144 /*0x90*/;
    if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomLeft && doctrine2.number == 2)
      return 145;
    if (doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 0)
      return 146;
    return doctrine2.branch == AbstractDoctrine.DoctrineBranchType.BottomRight && doctrine2.number == 1 ? 147 : 148;
  }

  private string GetEconomicSystemDescription(GameState gameState, List<string> add)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetEconomicSystemNumber(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetSubEconomicTradeUnionNumber(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetSubEconomicLabourFreedomNumber(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetSubEconomicTaxesNumber(gameState), (string) null, add.ToArray()));
    if (gameState.activeModificators.ContainsKey(0))
      stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetAlcoolEnding(gameState), (string) null, add.ToArray()));
    stringBuilder.Append(EventUtils.FormatEndingDescription(this.id, this.GetProductionLevelNumber(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetHDI(gameState), (string) null, add.ToArray()));
    if (DoctrineUtils.IsPlannedEconomy(gameState) || DoctrineUtils.IsTransisitionalEconomy(gameState))
      stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetDeficitNumber(gameState), (string) null, add.ToArray()));
    stringBuilder.Append(EventUtils.FormatEndingDescription(this.id, this.GetGoldNumber(gameState), (string) null, add.ToArray()));
    stringBuilder.Append(EventUtils.FormatEndingDescription(this.id, this.GetAverageAge(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetHDI(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetMigrationNumber(gameState), (string) null, add.ToArray()));
    return stringBuilder.ToString();
  }

  private int GetAlcoolEnding(GameState gameState)
  {
    int level = gameState.activeModificators[0].level;
    return level >= 4 ? (level < 7 ? 153 : 154) : (level <= 1 ? 150 : (level < 3 ? 151 : 152));
  }

  private int GetHDI(GameState gameState)
  {
    float hdi = StatisticUtils.GetHDI(gameState);
    return (double) hdi <= 80.0 ? ((double) hdi > 70.0 ? 41 : 42) : ((double) hdi >= 98.0 ? 38 : ((double) hdi > 90.0 ? 39 : 40));
  }

  private int GetAverageAge(GameState gameState)
  {
    float averageAge = StatisticUtils.GetAverageAge(gameState);
    return (double) averageAge <= 63.0 ? ((double) averageAge > 55.0 ? 36 : 37) : ((double) averageAge >= 83.0 ? 33 : ((double) averageAge > 76.0 ? 34 : 35));
  }

  private int GetGoldNumber(GameState gameState)
  {
    if (gameState.Reserve > 1000)
      return 29;
    if (gameState.Reserve < 200)
      return 31 /*0x1F*/;
    return gameState.Reserve < 100 && gameState.FraLoan + gameState.USLoan + gameState.IMFLoan > 300 ? 32 /*0x20*/ : 30;
  }

  private int GetDeficitNumber(GameState gameState)
  {
    int num1 = 0;
    if (gameState.activeModificators.ContainsKey(16 /*0x10*/) && gameState.activeModificators[16 /*0x10*/].level > 1)
      num1 = -(gameState.activeModificators[16 /*0x10*/].level * 10);
    float num2 = gameState.LuxuryGoodsLevel + gameState.FirstNeedsGoods / 2f + (float) num1;
    return (double) num2 <= 90.0 ? ((double) num2 > 70.0 ? 25 : 24) : ((double) num2 >= 140.0 ? 28 : ((double) num2 > 110.0 ? 27 : 26));
  }

  private int GetProductionLevelNumber(GameState gameState)
  {
    float ipi = StatisticUtils.GetIPI(gameState);
    return (double) ipi < 5.0 ? ((double) ipi >= 3.0 ? 22 : 23) : ((double) ipi >= 9.0 ? 19 : ((double) ipi >= 7.0 ? 20 : 21));
  }

  private int GetPoliticalSystemNumber(GameState gameState)
  {
    if (this.GetMarxismGenerismeCondition(gameState))
      return 156;
    GameRules rules = GameStateManager.inst.GameRules;
    Dictionary<DoctrineType, DoctrineState> doctrines = gameState.doctrines;
    int num = (int) gameState.doctrines.Where<KeyValuePair<DoctrineType, DoctrineState>>((Func<KeyValuePair<DoctrineType, DoctrineState>, bool>) (doc => doc.Key > DoctrineType.TypeOfGovernment)).Average<KeyValuePair<DoctrineType, DoctrineState>>((Func<KeyValuePair<DoctrineType, DoctrineState>, int>) (d => rules.authismOfDoctrines[DoctrinesManager.inst.GetDoctrine(d.Key).Variants[d.Value.branch][d.Value.number]])) - 2;
    if ((double) gameState.FreedomLevel > 75.0)
      --num;
    else if ((double) gameState.FreedomLevel < 25.0)
      ++num;
    Debug.Log((object) $"FreedomLevel: {gameState.FreedomLevel}");
    Debug.Log((object) $"evil: {num}");
    if (gameState.activeModificators.ContainsKey(69))
      return 436;
    if (DoctrineUtils.IsOneParty(gameState) && gameState.partyStates.Any<KeyValuePair<Factions, MultiPartyClass>>((Func<KeyValuePair<Factions, MultiPartyClass>, bool>) (t => t.Value.nameType == 3)) && !DoctrineUtils.IsPlayerReformed(gameState).interal)
      return num > 3 ? 1 : 0;
    if (DoctrineUtils.IsOneParty(gameState) && gameState.partyStates.Any<KeyValuePair<Factions, MultiPartyClass>>((Func<KeyValuePair<Factions, MultiPartyClass>, bool>) (t => t.Value.nameType != 3)) && !DoctrineUtils.IsPlayerReformed(gameState).interal)
      return num > 3 ? 2 : 3;
    if (DoctrineUtils.IsOneParty(gameState) && DoctrineUtils.IsPlayerReformed(gameState).interal)
      return num <= 0 ? 5 : 4;
    if (DoctrineUtils.IsOneParty(gameState))
      return 3;
    if (DoctrineUtils.IsPlayerReformed(gameState).interal && num == 0 && (double) gameState.FreedomLevel > 80.0)
      return 6;
    return num > 3 ? 7 : 8;
  }

  private string GetPoliticalSystemDescription(GameState gameState, List<string> add)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetPoliticalSystemNumber(gameState), (string) null, add.ToArray()));
    if (gameState.activeModificators.ContainsKey(89))
      stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, 9));
    if (gameState.acceptedDecisions.Contains(112 /*0x70*/))
      stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, 10));
    if (gameState.activeModificators.ContainsKey(53))
      stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetMonarchyNumber(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetReligionNumber(gameState), (string) null, add.ToArray()));
    stringBuilder.AppendLine(EventUtils.FormatEndingDescription(this.id, this.GetOrderNumber(gameState), (string) null, add.ToArray()));
    return stringBuilder.ToString();
  }

  private int GetMonarchyNumber(GameState gameState)
  {
    int level = gameState.activeModificators[53].level;
    Country.GovernmentType? governmentType = gameState.countries[gameState.playerCountry].governmentType;
    bool flag1;
    if (governmentType.HasValue)
    {
      switch (governmentType.GetValueOrDefault())
      {
        case Country.GovernmentType.ConstructingCommunism:
          flag1 = true;
          goto label_11;
        case Country.GovernmentType.ConservativeSocialism:
          flag1 = true;
          goto label_11;
        case Country.GovernmentType.SocialistReformism:
          flag1 = true;
          goto label_11;
        case Country.GovernmentType.SocialismNationalSpecific:
          flag1 = true;
          goto label_11;
        case Country.GovernmentType.LeftNationalism:
          flag1 = true;
          goto label_11;
        case Country.GovernmentType.LeftPragmatism:
          flag1 = true;
          goto label_11;
        case Country.GovernmentType.DemocraticSocialism:
          flag1 = true;
          goto label_11;
        case Country.GovernmentType.SocialDemocracy:
          flag1 = true;
          goto label_11;
      }
    }
    flag1 = false;
label_11:
    bool flag2 = flag1;
    bool flag3;
    if (governmentType.HasValue)
    {
      switch (governmentType.GetValueOrDefault())
      {
        case Country.GovernmentType.ConservativeSocialism:
          flag3 = true;
          goto label_21;
        case Country.GovernmentType.SocialismNationalSpecific:
          flag3 = true;
          goto label_21;
        case Country.GovernmentType.LeftNationalism:
          flag3 = true;
          goto label_21;
        case Country.GovernmentType.PopulistConservative:
          flag3 = true;
          goto label_21;
        case Country.GovernmentType.RightPopulism:
          flag3 = true;
          goto label_21;
        case Country.GovernmentType.MarketAuthoritarian:
          flag3 = true;
          goto label_21;
        case Country.GovernmentType.ReactonaryAuthoritarian:
          flag3 = true;
          goto label_21;
      }
    }
    flag3 = false;
label_21:
    bool flag4 = flag3;
    bool flag5;
    if (governmentType.HasValue)
    {
      switch (governmentType.GetValueOrDefault())
      {
        case Country.GovernmentType.SocialDemocracy:
          flag5 = true;
          goto label_30;
        case Country.GovernmentType.Centrism:
          flag5 = true;
          goto label_30;
        case Country.GovernmentType.LiberalProgressive:
          flag5 = true;
          goto label_30;
        case Country.GovernmentType.LiberalConservative:
          flag5 = true;
          goto label_30;
        case Country.GovernmentType.ClassicalLiberalism:
          flag5 = true;
          goto label_30;
        case Country.GovernmentType.LiberalCorporativism:
          flag5 = true;
          goto label_30;
      }
    }
    flag5 = false;
label_30:
    bool flag6 = flag5;
    int num = 202 + level * 2;
    bool flag7 = false;
    switch (level)
    {
      case 0:
        flag7 = !flag2 & flag4;
        break;
      case 1:
        flag7 = flag2 && !flag4;
        break;
      case 2:
        flag7 = flag6;
        break;
      case 3:
        flag7 = !flag2 & flag4;
        break;
      case 4:
        flag7 = !flag4;
        break;
      case 5:
        flag7 = !flag2 & flag4;
        break;
      case 6:
        flag7 = flag2 & flag4;
        break;
      case 7:
        flag7 = !flag2 && !flag4;
        break;
    }
    return !flag7 ? num + 1 : num;
  }

  private int GetReligionNumber(GameState gameState)
  {
    int num1;
    switch (gameState.doctrines[DoctrineType.RelationToReligion].branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        num1 = 0;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        num1 = 0;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        num1 = 1;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        num1 = 2;
        break;
      default:
        num1 = 0;
        break;
    }
    int num2 = num1;
    float radicalsPower = gameState.RadicalsPower;
    int num3 = (double) radicalsPower >= 70.0 ? 0 : ((double) radicalsPower >= 40.0 ? 1 : 2);
    int num4 = gameState.activeModificators.ContainsKey(68) ? gameState.activeModificators[68].level - 1 : 0;
    int religionNumber = 157;
    switch (num2)
    {
      case 0:
        religionNumber = religionNumber + 12 + num3;
        break;
      case 1:
        religionNumber = religionNumber + 9 + num3;
        break;
      case 2:
        if (num4 > 2)
          religionNumber = 428;
        religionNumber = religionNumber + num4 * 3 + num3;
        break;
    }
    return religionNumber;
  }

  private int GetOrderNumber(GameState gameState)
  {
    AbstractDoctrine.DoctrineBranchType branch1 = gameState.doctrines[DoctrineType.JudicialPower].branch;
    int number1 = gameState.doctrines[DoctrineType.JudicialPower].number;
    int num1;
    switch (branch1)
    {
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        num1 = 2;
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        num1 = 0;
        break;
      default:
        num1 = 1;
        break;
    }
    AbstractDoctrine.DoctrineBranchType branch2 = gameState.doctrines[DoctrineType.LawEnforcement].branch;
    int number2 = gameState.doctrines[DoctrineType.LawEnforcement].number;
    int num2;
    switch (branch2)
    {
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        num2 = 0;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        num2 = 2;
        break;
      default:
        num2 = 1;
        break;
    }
    AbstractDoctrine.DoctrineBranchType branch3 = gameState.doctrines[DoctrineType.ControlOfMedia].branch;
    int number3 = gameState.doctrines[DoctrineType.ControlOfMedia].number;
    int num3;
    switch (branch3)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        num3 = 1;
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        if (number3 != 0)
          goto default;
        goto case AbstractDoctrine.DoctrineBranchType.Central;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        num3 = 0;
        break;
      default:
        num3 = 2;
        break;
    }
    return num2 == 2 ? 218 + 3 * num1 + num3 : 184 + num1 * 6 + num2 * 3 + num3;
  }

  private int GetMigrationNumber(GameState gameState)
  {
    float selfFulfillment = gameState.SelfFulfillment;
    int num1 = (double) selfFulfillment >= 80.0 ? 0 : ((double) selfFulfillment >= 50.0 ? 1 : 2);
    int num2 = 0;
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.MigrationPolicy].branch;
    int number = gameState.doctrines[DoctrineType.MigrationPolicy].number;
    if (branch == AbstractDoctrine.DoctrineBranchType.TopLeft || branch == AbstractDoctrine.DoctrineBranchType.TopRight && number == 1)
      num2 = 0;
    else if (branch == AbstractDoctrine.DoctrineBranchType.TopRight && number == 0 || branch == AbstractDoctrine.DoctrineBranchType.Central)
      num2 = 1;
    else if (branch == AbstractDoctrine.DoctrineBranchType.Bottom && number != 2)
      num2 = 2;
    else if (branch == AbstractDoctrine.DoctrineBranchType.Bottom && number == 2)
      num2 = 3;
    return 172 + num1 * 4 + num2;
  }

  private int GetArtNumber(GameState gameState)
  {
    DoctrineState doctrine = gameState.doctrines[DoctrineType.FreedomInArt];
    gameState.acceptedDecisions.Contains(94);
    gameState.acceptedDecisions.Contains(95);
    gameState.acceptedDecisions.Contains(96 /*0x60*/);
    return 350;
  }

  private bool GetMarxismGenerismeCondition(GameState gameState)
  {
    Dictionary<DoctrineType, DoctrineState> doctrines = gameState.doctrines;
    foreach ((DoctrineType key, (AbstractDoctrine.DoctrineBranchType, int[])[] valueTupleArray) in new List<(DoctrineType, (AbstractDoctrine.DoctrineBranchType, int[])[])>()
    {
      (DoctrineType.JudicialPower, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.TopRight, new int[1])
      }),
      (DoctrineType.TypeOfEconomy, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.BottomLeft, new int[1]
        {
          1
        })
      }),
      (DoctrineType.CultOfPersonality, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.BottomRight, new int[1]
        {
          1
        })
      }),
      (DoctrineType.AppointmentOfHeadOfState, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Central, new int[1])
      }),
      (DoctrineType.TypeOfGovernment, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.TopLeft, new int[3]
        {
          0,
          1,
          2
        })
      }),
      (DoctrineType.RelationToReligion, new (AbstractDoctrine.DoctrineBranchType, int[])[3]
      {
        (AbstractDoctrine.DoctrineBranchType.BottomLeft, new int[1]),
        (AbstractDoctrine.DoctrineBranchType.Central, new int[1]),
        (AbstractDoctrine.DoctrineBranchType.Top, new int[3]
        {
          0,
          1,
          2
        })
      }),
      (DoctrineType.FreedomInArt, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.TopRight, new int[1]
        {
          1
        })
      }),
      (DoctrineType.LawEnforcement, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1])
      }),
      (DoctrineType.ChambersOfParliament, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1])
      }),
      (DoctrineType.COMECON, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1]
        {
          1
        })
      }),
      (DoctrineType.ControlOfMedia, new (AbstractDoctrine.DoctrineBranchType, int[])[1]
      {
        (AbstractDoctrine.DoctrineBranchType.Top, new int[1]
        {
          2
        })
      }),
      (DoctrineType.PolicyOfRecruitment, new (AbstractDoctrine.DoctrineBranchType, int[])[2]
      {
        (AbstractDoctrine.DoctrineBranchType.TopLeft, new int[3]
        {
          0,
          1,
          2
        }),
        (AbstractDoctrine.DoctrineBranchType.TopRight, new int[3]
        {
          0,
          1,
          2
        })
      })
    })
    {
      DoctrineState doctrineState;
      if (!doctrines.TryGetValue(key, out doctrineState))
        return false;
      bool flag = false;
      foreach ((AbstractDoctrine.DoctrineBranchType doctrineBranchType, int[] source) in valueTupleArray)
      {
        if (doctrineState.branch == doctrineBranchType && (source == null || ((IEnumerable<int>) source).Contains<int>(doctrineState.number)))
        {
          flag = true;
          break;
        }
      }
      if (!flag)
        return false;
    }
    ModificatorState modificatorState;
    return gameState.technologies[ScienceTree.Computers][8].state == TechnologyStatus.TechnologyState.Completed && gameState.technologies[ScienceTree.SpaceProgram][8].state == TechnologyStatus.TechnologyState.Completed && gameState.technologies[ScienceTree.Agriculture][8].state == TechnologyStatus.TechnologyState.Completed && gameState.technologies[ScienceTree.Military][8].state == TechnologyStatus.TechnologyState.Completed && gameState.technologies[ScienceTree.Nuclear][4].state == TechnologyStatus.TechnologyState.Completed && gameState.acceptedDecisions.Contains(34) && (double) gameState.countries[Countries.France].RelationshipWithPlayer > 80.0 && (double) gameState.CorruptionLevel <= 0.0 && (double) gameState.ForgeryLevel <= 0.0 && gameState.activeModificators.TryGetValue(65, out modificatorState) && modificatorState.level > 2 && modificatorState.level < 5 && !gameState.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c =>
    {
      if (c.Value.status != CharacterInfo.PoliticStatus.Alive || !gameState.politicPositions[c.Key].HasValue && !gameState.politBuro.Contains(c.Key))
        return false;
      return c.Value.traits.Contains(Traits.Partocrat) || c.Value.traits.Contains(Traits.Hedonist);
    }));
  }
}

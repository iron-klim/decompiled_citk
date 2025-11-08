using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(188)]
public class Event188 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = DateTime.MinValue,
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private string countryName = string.Empty;
  private string parliamentName = string.Empty;
  private string leaderName = string.Empty;
  private string postName = string.Empty;
  private string rulingPartyName = string.Empty;
  private string postCall = string.Empty;
  private int[] result_number = Array.Empty<int>();
  private string[] string_regions;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState) => false;

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState, 4, true);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    this.postCall = MinisterUtils.GetLeaderCallName(gameState, true);
    eventDrawInfo.optionsCount = 8;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] desc = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    this.string_regions = new string[eventDrawInfo.optionsCount];
    Dictionary<Countries, Country> republicsOfPlayer = CountryUtils.GetRepublicsOfPlayer(gameState);
    HashSet<Regions> collection = new HashSet<Regions>()
    {
      Regions.Crimea,
      Regions.Novorussia,
      Regions.UkraineLemki,
      Regions.Donbass,
      Regions.Ruthenia,
      Regions.GaliciaUk,
      Regions.KharkivDniproKirovograd,
      Regions.Transcarpathia,
      Regions.MainUkraine,
      Regions.MainBelorussia,
      Regions.MainMoldavia,
      Regions.Gagauzia,
      Regions.Pridnestrovje,
      Regions.MainLitva,
      Regions.Vilnus,
      Regions.Druskininkai,
      Regions.MainLatvia,
      Regions.RussianLatvia,
      Regions.MainEstonia,
      Regions.EstonianIslands,
      Regions.Tartu,
      Regions.MainRussia,
      Regions.Chechnya,
      Regions.Tatarstan,
      Regions.AbkhazianRussia,
      Regions.Ingushetia,
      Regions.Dagestan,
      Regions.Kuriles,
      Regions.Sakhalin,
      Regions.SouthKuriles,
      Regions.Karelia,
      Regions.NorthKazakhstan,
      Regions.Mangystau,
      Regions.WesternKazakhstan,
      Regions.MainKasakhstan,
      Regions.Shymkent,
      Regions.Karakalpakstan,
      Regions.FerghanaValley,
      Regions.MainUzbekistan,
      Regions.SouthKyrgizia,
      Regions.MainKyrgizia,
      Regions.MainTajikistan,
      Regions.EastTajikistan,
      Regions.MainTurkmenia,
      Regions.MainArmenia,
      Regions.NagornoKarabakh,
      Regions.Nakhichevan,
      Regions.MainAzerbaijan,
      Regions.Abkhazia,
      Regions.SouthOsetia,
      Regions.MainGeorgia
    };
    HashSet<Regions> other = new HashSet<Regions>();
    foreach (KeyValuePair<Countries, Country> keyValuePair in republicsOfPlayer)
    {
      if (gameState.regionsStorage[keyValuePair.Key] != null)
      {
        IReadOnlyCollection<Regions> regionses = gameState.regionsStorage[keyValuePair.Key];
        other.UnionWith((IEnumerable<Regions>) regionses);
        EventDrawInfo eventDrawInfo1 = eventDrawInfo;
        eventDrawInfo1.eventDesc = $"{eventDrawInfo1.eventDesc}\n{CountryUtils.GetCountryName(gameState, keyValuePair.Key, true)}: ";
        string str = string.Join<Regions>(", ", (IEnumerable<Regions>) regionses);
        eventDrawInfo.eventDesc += str;
      }
    }
    HashSet<Regions> source = new HashSet<Regions>((IEnumerable<Regions>) collection);
    source.ExceptWith((IEnumerable<Regions>) other);
    this.string_regions[5] = string.Join(", ", source.Select<Regions, string>((Func<Regions, string>) (r => CountryUtils.GetRegionName(gameState, r))));
    for (int number = 0; number < eventDrawInfo.optionsCount; ++number)
    {
      desc[number] = UnitOfWork.StartCreation();
      unitOfWorkArray[number] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[number] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{number}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
      this.AddDescForEveryVariant(gameState, number, desc);
      switch (number)
      {
        case 0:
          firstCondition.AddCondition(LanguageManager.inst["events", $"events{this.Id}Con0"], !string.IsNullOrEmpty(this.string_regions[0]));
          desc[number].AddActiveModifies(gameState, 95, true, level: 1);
          break;
        case 1:
          desc[number].AddActiveModifies(gameState, 95, true, level: 2);
          break;
        case 2:
          firstCondition.AddCondition(LanguageManager.inst["events", $"events{this.Id}Con2"], !string.IsNullOrEmpty(this.string_regions[2]));
          desc[number].AddActiveModifies(gameState, 95, true, level: 3);
          break;
        case 3:
          desc[number].AddActiveModifies(gameState, 95, true, level: 4);
          break;
        case 4:
          desc[number].AddActiveModifies(gameState, 95, true, level: 5);
          break;
        case 5:
          desc[number].AddActiveModifies(gameState, 95, true, level: 6);
          if (!source.Any<Regions>())
          {
            firstCondition.AddCondition(LanguageManager.inst["events", $"events{this.Id}Con5"] ?? "", collection.IsProperSubsetOf((IEnumerable<Regions>) other));
            break;
          }
          firstCondition.AddCondition($"{LanguageManager.inst["events", $"events{this.Id}Con5"]}\n({LanguageManager.inst["events", $"events{this.Id}Con6"]}: {this.string_regions[5]})", (collection.SetEquals((IEnumerable<Regions>) other) ? 1 : 0) != 0);
          break;
        case 6:
          desc[number].AddActiveModifies(gameState, 95, true, level: 7);
          if (!source.Any<Regions>())
          {
            firstCondition.AddCondition(LanguageManager.inst["events", $"events{this.Id}Con5"] ?? "", collection.IsProperSubsetOf((IEnumerable<Regions>) other));
            break;
          }
          firstCondition.AddCondition($"{LanguageManager.inst["events", $"events{this.Id}Con5"]}\n({LanguageManager.inst["events", $"events{this.Id}Con6"]}: {this.string_regions[5]})", (collection.SetEquals((IEnumerable<Regions>) other) ? 1 : 0) != 0);
          break;
      }
      eventDrawInfo.optionsConditions[number] = this.GenerateConditions(firstCondition, secondCondition);
      eventDrawInfo.optionsEnabled[number] = this.CheckConditions(firstCondition, secondCondition);
      eventDrawInfo.optionsNamesAlt[number] = this.GenerateOptionsNamesAlt(desc[number], unitOfWorkArray[number]);
      desc[number] = this.ConvertDesctiptinonResult(gameState, this.result_number[number], desc[number], unitOfWorkArray[number]);
    }
    return desc;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
  }

  private UnitOfWork ConvertDesctiptinonResult(
    GameState gameState,
    int number,
    UnitOfWork desc,
    UnitOfWork desc2)
  {
    if (number > 0)
      desc = number == 1 ? desc : desc2;
    return desc;
  }

  private string GenerateConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    string conditions = (string) null;
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2 + secondCondition.Finalize().Item2;
    else if (firstCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2;
    else if (secondCondition.HasConditions)
      conditions = secondCondition.Finalize().Item2;
    return conditions;
  }

  private bool CheckConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      return firstCondition.Finalize().Item1 && secondCondition.Finalize().Item1;
    if (firstCondition.HasConditions)
      return firstCondition.Finalize().Item1;
    return !secondCondition.HasConditions || secondCondition.Finalize().Item1;
  }

  private string GenerateOptionsNamesAlt(UnitOfWork desc, UnitOfWork desc2)
  {
    string optionsNamesAlt = string.Empty;
    if (desc.HasFormattedTexts && desc2.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n<color=blue>{LanguageManager.inst["events", "events77Adds0"]}</color>\n{desc.FinalizeInColor()}\n<color=blue>{LanguageManager.inst["events", "events77Adds1"]}</color>\n{desc2.FinalizeInColor()}\n";
    else if (desc.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n{desc.FinalizeInColor()}";
    else if (desc2.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n{desc2.FinalizeInColor()}";
    return optionsNamesAlt;
  }

  private void AddDescForEveryVariant(GameState gameState1, int number, UnitOfWork[] desc)
  {
    Dictionary<Countries, Country> allCou = CountryUtils.GetRepublicsOfPlayer(gameState1);
    switch (number)
    {
      case 0:
        HashSet<Regions> regions_first = new HashSet<Regions>()
        {
          Regions.Chechnya,
          Regions.Tatarstan,
          Regions.Ingushetia,
          Regions.Dagestan,
          Regions.Ruthenia,
          Regions.Gagauzia,
          Regions.Pridnestrovje,
          Regions.Abkhazia,
          Regions.SouthOsetia,
          Regions.EastTajikistan,
          Regions.NagornoKarabakh,
          Regions.Karakalpakstan
        };
        List<Countries> source1 = new List<Countries>();
        if (allCou.ContainsKey(Countries.Poland) && allCou.ContainsKey(Countries.Ukraine) && gameState1.regionsStorage[Regions.UkraineLemki] == Countries.Ukraine && gameState1.regionsStorage[Regions.EastPolandLemki] == Countries.Poland && gameState1.regionsStorage[Regions.WestPolandLemki] == Countries.Poland)
          source1.Add(Countries.Lemki);
        if (allCou.ContainsKey(Countries.Uzbekistan) && allCou.ContainsKey(Countries.Kyrgizia) && (gameState1.regionsStorage[Regions.SouthKyrgizia] == Countries.Kyrgizia || gameState1.regionsStorage[Regions.FerghanaValley] == Countries.Uzbekistan) || gameState1.regionsStorage[Regions.SouthKyrgizia] == Countries.Uzbekistan || gameState1.regionsStorage[Regions.FerghanaValley] == Countries.Kyrgizia)
          source1.Add(Countries.Sarts);
        this.string_regions[0] = string.Join(", ", regions_first.Where<Regions>((Func<Regions, bool>) (r => (Countries) Enum.Parse(typeof (Countries), $"{r}") != gameState1.regionsStorage[r])).Select<Regions, string>((Func<Regions, string>) (r => CountryUtils.GetRegionName(gameState1, r))).Concat<string>(source1.Select<Countries, string>((Func<Countries, string>) (c => CountryUtils.GetCountryName(gameState1, c)))));
        desc[number].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
        {
          if (string.IsNullOrEmpty(this.string_regions[0]))
            return;
          textFormatter.AddText($"{LanguageManager.inst["events", $"events{this.Id}Adds0"]}: {this.string_regions[0]}", "#006400");
        }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
        {
          if (allCou.ContainsKey(Countries.Poland) && allCou.ContainsKey(Countries.Ukraine) && gameState2.regionsStorage[Regions.UkraineLemki] == Countries.Ukraine && gameState2.regionsStorage[Regions.EastPolandLemki] == Countries.Poland && gameState2.regionsStorage[Regions.WestPolandLemki] == Countries.Poland)
            this.ProcessCountryInfo(gameState2, Countries.Lemki, Regions.UkraineLemki, Regions.EastPolandLemki, Regions.WestPolandLemki);
          if (allCou.ContainsKey(Countries.Uzbekistan) && allCou.ContainsKey(Countries.Kyrgizia) && (gameState2.regionsStorage[Regions.SouthKyrgizia] == Countries.Kyrgizia || gameState2.regionsStorage[Regions.FerghanaValley] == Countries.Uzbekistan || gameState2.regionsStorage[Regions.SouthKyrgizia] == Countries.Uzbekistan || gameState2.regionsStorage[Regions.FerghanaValley] == Countries.Kyrgizia))
            this.ProcessCountryInfo(gameState2, Countries.Sarts, Regions.FerghanaValley, Regions.SouthKyrgizia);
          foreach (KeyValuePair<Countries, Country> keyValuePair in allCou)
          {
            if (gameState2.regionsStorage[keyValuePair.Key] != null)
            {
              List<Regions> list = gameState2.regionsStorage[keyValuePair.Key].ToList<Regions>().Where<Regions>((Func<Regions, bool>) (r => regions_first.Contains(r))).ToList<Regions>();
              if (list.Any<Regions>())
              {
                foreach (Regions regions in list)
                {
                  Countries cou2 = (Countries) Enum.Parse(typeof (Countries), $"{regions}");
                  this.ProcessCountryInfo(gameState2, cou2, regions);
                }
              }
            }
          }
        }));
        break;
      case 2:
        HashSet<Regions> regions_third = new HashSet<Regions>()
        {
          Regions.Crimea,
          Regions.Novorussia,
          Regions.Donbass,
          Regions.Pridnestrovje,
          Regions.KharkivDniproKirovograd,
          Regions.RussianLatvia,
          Regions.Abkhazia,
          Regions.SouthOsetia,
          Regions.Tartu,
          Regions.MainRussia,
          Regions.Chechnya,
          Regions.Tatarstan,
          Regions.AbkhazianRussia,
          Regions.Ingushetia,
          Regions.Dagestan,
          Regions.Kuriles,
          Regions.Sakhalin,
          Regions.SouthKuriles,
          Regions.Karelia,
          Regions.NorthKazakhstan,
          Regions.WesternKazakhstan,
          Regions.MainPoland,
          Regions.WestPolandLemki,
          Regions.EastPolandLemki,
          Regions.Zakerzonia,
          Regions.Kashubia,
          Regions.Silezia,
          Regions.Pomerania
        };
        List<Regions> list1 = gameState1.regionsStorage[Countries.Russia].ToList<Regions>();
        List<Regions> allregionsThird = allCou.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => gameState1.regionsStorage[c.Key] != null)).SelectMany<KeyValuePair<Countries, Country>, Regions>((Func<KeyValuePair<Countries, Country>, IEnumerable<Regions>>) (c => (IEnumerable<Regions>) gameState1.regionsStorage[c.Key])).Where<Regions>((Func<Regions, bool>) (r => regions_third.Contains(r))).Except<Regions>((IEnumerable<Regions>) list1).Distinct<Regions>().ToList<Regions>();
        this.string_regions[2] = string.Join(", ", allregionsThird.Select<Regions, string>((Func<Regions, string>) (r => CountryUtils.GetRegionName(gameState1, r))));
        desc[number].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
        {
          if (string.IsNullOrEmpty(this.string_regions[2]))
            return;
          textFormatter.AddText($"{LanguageManager.inst["events", $"events{this.Id}Adds1"]}: {this.string_regions[2]}", "#006400");
        }), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) =>
        {
          foreach (Regions region in allregionsThird.ToList<Regions>())
            CountryUtils.TransferRegion(gameState3, region, Countries.Russia);
        }));
        break;
      case 3:
      case 4:
        desc[number].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText($"{LanguageManager.inst["events", $"events{this.Id}Adds3"]}: {CountryUtils.GetCountryName(gameState1, number == 3 ? Countries.Russia : Countries.USSR, true)}", "#006400")), (Action<GameState, GameRules, GameScenario>) ((gameState4, gameRules, gameScenario) =>
        {
          foreach (KeyValuePair<Countries, Country> keyValuePair in allCou)
          {
            if (gameState4.regionsStorage[keyValuePair.Key] != null)
            {
              IReadOnlyCollection<Regions> source2 = gameState4.regionsStorage[keyValuePair.Key];
              if (source2 != null && source2.Any<Regions>())
              {
                foreach (Regions region in source2.ToList<Regions>())
                  CountryUtils.TransferRegion(gameState4, region, Countries.USSR);
              }
            }
          }
        }));
        break;
      case 5:
        HashSet<Regions> LitBel = new HashSet<Regions>()
        {
          Regions.MainBelorussia,
          Regions.MainLitva,
          Regions.Vilnus,
          Regions.Druskininkai
        };
        HashSet<Regions> Kyrgiz = new HashSet<Regions>()
        {
          Regions.MainKasakhstan,
          Regions.NorthKazakhstan,
          Regions.WesternKazakhstan,
          Regions.Karakalpakstan,
          Regions.Mangystau
        };
        HashSet<Regions> Turkestan = new HashSet<Regions>()
        {
          Regions.FerghanaValley,
          Regions.MainTajikistan,
          Regions.EastTajikistan,
          Regions.Shymkent,
          Regions.SouthKyrgizia,
          Regions.MainUzbekistan,
          Regions.MainTurkmenia,
          Regions.MainKyrgizia
        };
        HashSet<Regions> Transcaucasia = new HashSet<Regions>()
        {
          Regions.SouthOsetia,
          Regions.Abkhazia,
          Regions.MainGeorgia,
          Regions.MainArmenia,
          Regions.MainAzerbaijan,
          Regions.Nakhichevan,
          Regions.NagornoKarabakh
        };
        HashSet<Regions> allRegionsSet = new HashSet<Regions>();
        allRegionsSet.UnionWith((IEnumerable<Regions>) LitBel);
        allRegionsSet.UnionWith((IEnumerable<Regions>) Kyrgiz);
        allRegionsSet.UnionWith((IEnumerable<Regions>) Turkestan);
        allRegionsSet.UnionWith((IEnumerable<Regions>) Transcaucasia);
        desc[number].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", $"events{this.Id}Adds4"] ?? "", "#006400")), (Action<GameState, GameRules, GameScenario>) ((gameState5, gameRules, gameScenario) =>
        {
          foreach (KeyValuePair<Countries, Country> keyValuePair in allCou)
          {
            KeyValuePair<Countries, Country> c = keyValuePair;
            if (allRegionsSet.Any<Regions>((Func<Regions, bool>) (r => gameState5.regionsStorage[r] == c.Key)))
              gameState5.countries[c.Key].activeInGame = false;
          }
          this.ProcessCountryInfo(gameState5, Countries.LitBel, LitBel.ToArray<Regions>());
          this.ProcessCountryInfo(gameState5, Countries.Kyrgiz, Kyrgiz.ToArray<Regions>());
          this.ProcessCountryInfo(gameState5, Countries.Turkestan, Turkestan.ToArray<Regions>());
          this.ProcessCountryInfo(gameState5, Countries.Transcaucasia, Transcaucasia.ToArray<Regions>());
        }));
        break;
      case 6:
        HashSet<Regions> Transcaucasia1 = new HashSet<Regions>()
        {
          Regions.SouthOsetia,
          Regions.Abkhazia,
          Regions.MainGeorgia,
          Regions.MainArmenia,
          Regions.MainAzerbaijan,
          Regions.Nakhichevan,
          Regions.NagornoKarabakh
        };
        HashSet<Regions> Turkestan1 = new HashSet<Regions>()
        {
          Regions.FerghanaValley,
          Regions.MainTurkmenia,
          Regions.MainUzbekistan,
          Regions.MainTajikistan,
          Regions.EastTajikistan,
          Regions.SouthKyrgizia,
          Regions.Shymkent
        };
        HashSet<Regions> Step = new HashSet<Regions>()
        {
          Regions.MainKasakhstan,
          Regions.Mangystau,
          Regions.Karakalpakstan,
          Regions.MainKyrgizia,
          Regions.WesternKazakhstan
        };
        HashSet<Regions> Baltia = new HashSet<Regions>()
        {
          Regions.MainEstonia,
          Regions.MainLitva,
          Regions.MainLatvia,
          Regions.EstonianIslands,
          Regions.Druskininkai,
          Regions.Vilnus
        };
        HashSet<Regions> Slavic = new HashSet<Regions>()
        {
          Regions.MainBelorussia,
          Regions.Kozakia,
          Regions.MainMoldavia,
          Regions.Pridnestrovje,
          Regions.Gagauzia,
          Regions.Crimea,
          Regions.Novorussia,
          Regions.UkraineLemki,
          Regions.Donbass,
          Regions.Ruthenia,
          Regions.GaliciaUk,
          Regions.KharkivDniproKirovograd,
          Regions.Transcarpathia,
          Regions.MainUkraine,
          Regions.MainRussia,
          Regions.Chechnya,
          Regions.Tatarstan,
          Regions.AbkhazianRussia,
          Regions.Ingushetia,
          Regions.Dagestan,
          Regions.Kuriles,
          Regions.Sakhalin,
          Regions.SouthKuriles,
          Regions.Karelia,
          Regions.NorthKazakhstan,
          Regions.Tartu,
          Regions.RussianLatvia
        };
        HashSet<Regions> allRegionsSet2 = new HashSet<Regions>();
        HashSet<Regions> AddPossibleSlavic = new HashSet<Regions>()
        {
          Regions.MainPoland,
          Regions.Kashubia,
          Regions.Silezia,
          Regions.Pomerania,
          Regions.Zakerzonia,
          Regions.WestPolandLemki,
          Regions.EastPolandLemki,
          Regions.Bulgaria
        };
        HashSet<Regions> regionsSet = new HashSet<Regions>();
        foreach (KeyValuePair<Countries, Country> keyValuePair in allCou)
        {
          IReadOnlyCollection<Regions> source3 = gameState1.regionsStorage[keyValuePair.Key];
          if (source3 != null)
            regionsSet.UnionWith(source3.Where<Regions>((Func<Regions, bool>) (r => AddPossibleSlavic.Contains(r))));
        }
        if (regionsSet.Any<Regions>())
          Slavic.UnionWith((IEnumerable<Regions>) regionsSet);
        allRegionsSet2.UnionWith((IEnumerable<Regions>) Transcaucasia1);
        allRegionsSet2.UnionWith((IEnumerable<Regions>) Turkestan1);
        allRegionsSet2.UnionWith((IEnumerable<Regions>) Step);
        allRegionsSet2.UnionWith((IEnumerable<Regions>) Baltia);
        allRegionsSet2.UnionWith((IEnumerable<Regions>) Slavic);
        desc[number].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", $"events{this.Id}Adds5"] ?? "", "#006400")), (Action<GameState, GameRules, GameScenario>) ((gameState6, gameRules, gameScenario) =>
        {
          foreach (KeyValuePair<Countries, Country> keyValuePair in allCou)
          {
            KeyValuePair<Countries, Country> c = keyValuePair;
            if (allRegionsSet2.Any<Regions>((Func<Regions, bool>) (r => gameState6.regionsStorage[r] == c.Key)))
              gameState6.countries[c.Key].activeInGame = false;
          }
          this.ProcessCountryInfo(gameState6, Countries.Transcaucasia, Transcaucasia1.ToArray<Regions>());
          this.ProcessCountryInfo(gameState6, Countries.Turkestan, Turkestan1.ToArray<Regions>());
          this.ProcessCountryInfo(gameState6, Countries.Step, Step.ToArray<Regions>());
          this.ProcessCountryInfo(gameState6, Countries.Baltia, Baltia.ToArray<Regions>());
          this.ProcessCountryInfo(gameState6, Countries.Slavic, Slavic.ToArray<Regions>());
        }));
        break;
    }
  }

  private void ProcessCountryInfo(GameState gameState, Countries cou2, params Regions[] regions)
  {
    Country country = gameState.countries[cou2];
    country.activeInGame = true;
    foreach (Regions region in regions)
      CountryUtils.TransferRegion(gameState, region, cou2);
    country.economyAlliance = Country.EconomyAllianceType.None;
    country.leaderType = Country.LeaderType.Loyal;
    country.governmentType = gameState.countries[Countries.USSR].governmentType;
    country.rulingPartyName = gameState.countries[Countries.USSR].rulingPartyName;
    country.militaryAlliance = Country.MilitaryAllianceType.None;
    country.hasBase = Country.BasesType.None;
    country.trade = false;
    country.RelationshipWithPlayer = 100f;
    country.ForeignPolicyVector = 100f;
    country.LiberalizationVector = 0.0f;
    country.puppetOf = new Countries?(Countries.USSR);
    if (gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      country.puppetType = Country.PuppetType.EqualState;
    else if (gameState.doctrines[DoctrineType.StateStructure].number == 2)
      country.puppetType = Country.PuppetType.Autonomy;
    else
      country.puppetType = Country.PuppetType.InnerState;
  }
}

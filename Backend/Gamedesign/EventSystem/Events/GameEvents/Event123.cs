using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(123)]
public class Event123 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1988, 1, 1),
    endDate = new DateTime(1988, 11, 1),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (this.IfThisEventWasEverDone(gameState) || gameState.doctrines[DoctrineType.RelationToReligion].branch == AbstractDoctrine.DoctrineBranchType.Top)
      return false;
    ModificatorState modificatorState;
    return !gameState.activeModificators.TryGetValue(68, out modificatorState) || modificatorState.level <= 1;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 5;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    List<Countries> Christian_Republics = new List<Countries>()
    {
      Countries.Russia,
      Countries.Ukraine,
      Countries.Belorussia,
      Countries.Moldavia,
      Countries.Georgia,
      Countries.Armenia,
      Countries.Finland,
      Countries.Poland,
      Countries.Bulgaria
    };
    List<Countries> list1 = Christian_Republics.ToList<Countries>();
    List<Countries> Muslim_Republics = new List<Countries>()
    {
      Countries.Azerbaijan,
      Countries.Kyrgizia,
      Countries.Kazakhstan,
      Countries.Uzbekistan,
      Countries.Turkmenia,
      Countries.Tajikistan
    };
    List<Countries> list2 = Christian_Republics.ToList<Countries>();
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState1);
    string text_chist = "";
    string text_muslim = "";
    foreach (Countries countries in list1)
    {
      if (!republicsOfPlayerKeys.Contains(countries))
        Christian_Republics.Remove(countries);
    }
    foreach (Countries countries in list2)
    {
      if (!republicsOfPlayerKeys.Contains(countries))
        Muslim_Republics.Remove(countries);
    }
    foreach (Countries country in Christian_Republics)
      text_chist = $"{text_chist} {CountryUtils.GetCountryName(gameState1, country, true)}{","}";
    foreach (Countries country in Muslim_Republics)
      text_muslim = $"{text_muslim} {CountryUtils.GetCountryName(gameState1, country, true)}{","}";
    text_chist = text_chist.Remove(text_chist.Length - 1);
    text_muslim = text_muslim.Remove(text_muslim.Length - 1);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    if (gameState1.doctrines[DoctrineType.RelationToReligion].branch == AbstractDoctrine.DoctrineBranchType.Central)
      unitOfWorkArray[0].ChangeDoctrineToOnePoint(gameState1, DoctrineType.RelationToReligion, false, AbstractDoctrine.DoctrineBranchType.BottomLeft);
    for (int i = 0; i < 2; i++)
    {
      unitOfWorkArray[i].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText($"{LanguageManager.inst["events", "events123Adds0"]}{text_muslim}: -{5 * (2 - i)}", "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
      {
        foreach (Countries key in Muslim_Republics)
        {
          gameState2.countries[key].RelationshipWithPlayer -= (float) (5 * (i + 1));
          gameState2.countries[key].ForeignPolicyVector -= (float) (5 * (i + 1));
        }
      }));
      unitOfWorkArray[i].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText($"{LanguageManager.inst["events", "events123Adds0"]}{text_chist}: +{5 * (2 - i)}", "#006400")), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) =>
      {
        foreach (Countries key in Christian_Republics)
        {
          gameState3.countries[key].RelationshipWithPlayer += (float) (5 * (i + 1));
          gameState3.countries[key].ForeignPolicyVector += (float) (5 * (i + 1));
        }
      }));
    }
    unitOfWorkArray[0].AddSpiritualContentment(10f).AddUnityLevel(10f).AddLiberalizationLevel(-10f).AddFreedomLevel(5f).AddIntelligentsiaLoyalty(10f).AddFactionLoyalNumByList(gameState1, -15f, new List<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Conservative,
      Factions.Moderate
    });
    unitOfWorkArray[1].AddSpiritualContentment(5f).AddUnityLevel(5f).AddLiberalizationLevel(-5f).AddFreedomLevel(2.5f).AddIntelligentsiaLoyalty(5f);
    unitOfWorkArray[2].AddSpiritualContentment(-5f).AddRadicalsPower(5f).AddUnityLevel(-5f).AddFreedomLevel(-5f).AddIntelligentsiaLoyalty(10f).AddLiberalizationLevel(5f).AddPowerOfPoliticByFactionByList(gameState1, -10, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal,
      Factions.LiberalDemocracy
    }).AddFactionLoyalNumByList(gameState1, -10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal,
      Factions.LiberalDemocracy
    });
    conditionsFormatterArray[2].HasFactionsDominate(gameState1, Factions.NationalLiberal, false).HasFactionsDominate(gameState1, Factions.SocialPatriot, false).GetDoctrineType(gameState1, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false).GetDoctrineType(gameState1, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false).GetDoctrineType(gameState1, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomRight, 2, false);
    conditionsFormatterArray[3].HasFourFactionDominate(gameState1, Factions.NeoTrotskyist, Factions.Conservative, Factions.Moderate, Factions.NeoStalinist, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).GetDoctrineType(gameState1, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false).GetDoctrineType(gameState1, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false).GetDoctrineType(gameState1, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomRight, 2, false);
    unitOfWorkArray[3].AddPoliticalPower(-50f).AddSpiritualContentment(-25f).AddRadicalsPower(-15f).AddFreedomLevel(-15f).AddIntelligentsiaLoyalty(-10f).AddPowerOfPoliticByFactionByList(gameState1, -10, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal,
      Factions.LiberalDemocracy
    }).AddFactionLoyalNumByList(gameState1, -10f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NationalLiberal,
      Factions.LiberalDemocracy
    }).AddPowerOfPoliticByFactionByList(gameState1, 10, new List<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Conservative,
      Factions.Moderate
    }).AddFactionLoyalNumByList(gameState1, 10f, new List<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Conservative,
      Factions.Moderate
    });
    conditionsFormatterArray[4].CheckDoctrine(gameState1, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false).AddCheckCountry(gameState1, Countries.USA, true, true).HasFourFactionDominate(gameState1, Factions.SocialPatriot, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[4].AddSpiritualContentment(10f).AddCountryZoneRelations(5f);
    if (gameState1.countries[Countries.USA].activeInGame)
      unitOfWorkArray[4].AddCountryRelations(gameState1, 15f, Countries.USA, change_name: true);
    unitOfWorkArray[4].AddTraitPoliticLoyalityByList(-15f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Chauvinist
    }).AddTraitPoliticLoyalityByList(5f, new List<Traits>()
    {
      Traits.Atlantophile,
      Traits.Intelligent,
      Traits.Intelligent
    }).AddTraitPoliticPowerByList(5f, new List<Traits>()
    {
      Traits.Atlantophobe,
      Traits.StrongArm,
      Traits.Chauvinist
    }).AddLiberalizationLevel(5f).AddUnityLevel(5f).AddFreedomLevel(5f);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index > 1)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    Factions leadingFaction = HighCouncilUtils.GetLeadingFaction(gameState);
    int num = 0;
    switch (choice)
    {
      case 0:
      case 5:
        num = leadingFaction == Factions.NeoTrotskyist || leadingFaction == Factions.Conservative || leadingFaction == Factions.Moderate || leadingFaction == Factions.Reformist ? 2 : 1;
        break;
      case 4:
        num = 2;
        break;
    }
    string str = $"{PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter)} {LanguageManager.inst["events", $"events123Adds{num}"]}";
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true), (object) str);
  }
}

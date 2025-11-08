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

[Event(150)]
public class Event150 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 121,
    startDate = new DateTime(1989, 8, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    Dictionary<Countries, Country> Baltia = CountryUtils.GetRepublicsOfPlayer(gameState);
    Countries[] source = new Countries[3]
    {
      Countries.Estonia,
      Countries.Litva,
      Countries.Latvia
    };
    bool flag1 = ((IEnumerable<Countries>) source).All<Countries>((Func<Countries, bool>) (country => Baltia.ContainsKey(country)));
    bool flag2 = ((IEnumerable<Countries>) source).All<Countries>((Func<Countries, bool>) (country => gameState.countries[country].leaderType == Country.LeaderType.Separatist));
    EventCompletionState eventCompletionState;
    bool flag3 = gameState.eventsDone.TryGetValue(81, out eventCompletionState) && (eventCompletionState.choice == 0 || eventCompletionState.choice == 4);
    if (((this.IfThisEventWasEverDone(gameState) || !PoliticUtils.CheckAllMinisters(gameState) ? 0 : (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)) ? 1 : 0)) & (flag1 ? 1 : 0)) == 0 || flag3 || !((double) gameState.RadicalsPower + (double) gameState.LiberalizationLevel > 80.0 | flag2))
      return false;
    return gameState.date.Month == 8 || gameState.date.Month == 9;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true), (object) (gameState1.date.Year - 1939));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray1 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray2 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
    {
      for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
      {
        unitOfWorkArray[index] = UnitOfWork.StartCreation();
        conditionsFormatterArray1[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
        conditionsFormatterArray2[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
        eventDrawInfo.optionsEnabled[index] = true;
        eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
      }
    }
    List<Countries> Baltia = new List<Countries>()
    {
      Countries.Estonia,
      Countries.Latvia,
      Countries.Litva
    };
    int[] ints = new int[4]{ 40, 15, 30, 50 };
    conditionsFormatterArray2[0].HasFactionsDominateByList(gameState1, new HashSet<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray2[0].GetDoctrineType(gameState1, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true);
    conditionsFormatterArray1[1].GetDoctrineType(gameState1, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false).AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.MinisterOfInternalAffairs].Value, 65f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[0].AddRadicalsPower(30f).AddLiberalizationLevel(20f).AddFreedomLevel(15f).AddIntelligentsiaLoyalty(15f).AddPoliticalPower(-50f).AddFactionLoyalNumByList(gameState1, 8f, new List<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }).AddFactionLoyalNumByList(gameState1, -15f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.NeoStalinist,
      Factions.SocialPatriot,
      Factions.Conservative
    });
    unitOfWorkArray[0].AddCountryMilitaryAllianceRels(gameState1, 10f, Country.MilitaryAllianceType.NATO);
    if (gameState1.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == Countries.Latvia)))
    {
      unitOfWorkArray[0].AddSubjectPoliticPower(gameState1, 15f, Countries.Latvia);
      unitOfWorkArray[0].AddSubjectPoliticLoyality(gameState1, -15f, Countries.Latvia);
    }
    if (gameState1.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == Countries.Estonia)))
    {
      unitOfWorkArray[0].AddSubjectPoliticPower(gameState1, 15f, Countries.Estonia);
      unitOfWorkArray[0].AddSubjectPoliticLoyality(gameState1, -15f, Countries.Estonia);
    }
    if (gameState1.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == Countries.Litva)))
    {
      unitOfWorkArray[0].AddSubjectPoliticPower(gameState1, 15f, Countries.Litva);
      unitOfWorkArray[0].AddSubjectPoliticLoyality(gameState1, -15f, Countries.Litva);
    }
    unitOfWorkArray[1].AddRadicalsPower(-10f).AddLiberalizationLevel(-10f).AddFreedomLevel(-10f).AddUnityLevel(-10f).AddIntelligentsiaLoyalty(-15f).AddOrderLevel(5f).AddPoliticalPower(-50f);
    unitOfWorkArray[1].AddTraitPoliticLoyalityByList(10f, new List<Traits>()
    {
      Traits.Uncompromising,
      Traits.StrongArm,
      Traits.Voluntarist
    }).AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
    {
      Traits.Chauvinist,
      Traits.Dissident,
      Traits.Intelligent,
      Traits.Compromise,
      Traits.Peaceful
    });
    if (gameState1.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == Countries.Latvia)))
    {
      unitOfWorkArray[1].AddSubjectPoliticPower(gameState1, -15f, Countries.Latvia);
      unitOfWorkArray[1].AddSubjectPoliticLoyality(gameState1, -30f, Countries.Latvia);
    }
    if (gameState1.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == Countries.Estonia)))
    {
      unitOfWorkArray[1].AddSubjectPoliticPower(gameState1, -15f, Countries.Estonia);
      unitOfWorkArray[1].AddSubjectPoliticLoyality(gameState1, -30f, Countries.Estonia);
    }
    if (gameState1.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == Countries.Litva)))
    {
      unitOfWorkArray[1].AddSubjectPoliticPower(gameState1, -15f, Countries.Litva);
      unitOfWorkArray[1].AddSubjectPoliticLoyality(gameState1, -30f, Countries.Litva);
    }
    unitOfWorkArray[1].AddCountryMilitaryAllianceRels(gameState1, -10f, Country.MilitaryAllianceType.NATO);
    unitOfWorkArray[2].AddLiberalizationLevel(5f).AddUnityLevel(-10f).AddRadicalsPower(5f).AddIntelligentsiaLoyalty(-5f).AddOrderLevel(-5f).AddPoliticalPower(-10f).AddFactionLoyalNumByList(gameState1, -8f, new List<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }).AddFactionLoyalNumByList(gameState1, 3f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.NeoStalinist,
      Factions.SocialPatriot,
      Factions.Conservative
    });
    unitOfWorkArray[2].AddCountryMilitaryAllianceRels(gameState1, -5f, Country.MilitaryAllianceType.NATO);
    if (gameState1.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == Countries.Latvia)))
    {
      unitOfWorkArray[2].AddSubjectPoliticPower(gameState1, 5f, Countries.Latvia);
      unitOfWorkArray[2].AddSubjectPoliticLoyality(gameState1, -10f, Countries.Latvia);
    }
    if (gameState1.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == Countries.Estonia)))
    {
      unitOfWorkArray[2].AddSubjectPoliticPower(gameState1, 5f, Countries.Estonia);
      unitOfWorkArray[2].AddSubjectPoliticLoyality(gameState1, -10f, Countries.Estonia);
    }
    if (gameState1.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == Countries.Litva)))
    {
      unitOfWorkArray[2].AddSubjectPoliticPower(gameState1, -5f, Countries.Litva);
      unitOfWorkArray[2].AddSubjectPoliticLoyality(gameState1, -10f, Countries.Litva);
    }
    unitOfWorkArray[3].AddLiberalizationLevel(10f).AddUnityLevel(-10f).AddRadicalsPower(10f).AddOrderLevel(-15f).AddFreedomLevel(5f).AddCountryMilitaryAllianceRels(gameState1, -5f, Country.MilitaryAllianceType.NATO).AddFactionLoyalNumByList(gameState1, -10f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.NeoStalinist,
      Factions.SocialPatriot,
      Factions.Conservative
    }).AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
    {
      Traits.Uncompromising,
      Traits.StrongArm,
      Traits.Voluntarist
    });
    if (gameState1.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == Countries.Latvia)))
    {
      unitOfWorkArray[3].AddSubjectPoliticPower(gameState1, 5f, Countries.Latvia);
      unitOfWorkArray[3].AddSubjectPoliticLoyality(gameState1, -10f, Countries.Latvia);
    }
    if (gameState1.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == Countries.Estonia)))
    {
      unitOfWorkArray[3].AddSubjectPoliticPower(gameState1, 5f, Countries.Estonia);
      unitOfWorkArray[3].AddSubjectPoliticLoyality(gameState1, -10f, Countries.Estonia);
    }
    if (gameState1.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (c => c.Value.status == CharacterInfo.PoliticStatus.Alive && c.Value.homeLand == Countries.Litva)))
    {
      unitOfWorkArray[3].AddSubjectPoliticPower(gameState1, -5f, Countries.Litva);
      unitOfWorkArray[3].AddSubjectPoliticLoyality(gameState1, -10f, Countries.Litva);
    }
    for (int i = 0; i < eventDrawInfo.optionsCount; i++)
    {
      unitOfWorkArray[i].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText($"{LanguageManager.inst["events", "events81Adds1"]}: -{ints[i]}", "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
      {
        foreach (Countries key in Baltia)
        {
          if (gameState2.countries[key].activeInGame)
          {
            gameState2.countries[key].RelationshipWithPlayer -= (float) i;
            gameState2.countries[key].ForeignPolicyVector -= (float) i;
          }
        }
      }));
      if (i < 2)
      {
        if (i == 0)
        {
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[i] += conditionsFormatterArray2[i].Finalize().Item2;
          if (!conditionsFormatterArray2[i].Finalize().Item1)
            eventDrawInfo.optionsEnabled[i] = false;
        }
        else
        {
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[i] += conditionsFormatterArray1[i].Finalize().Item2;
          if (!conditionsFormatterArray1[i].Finalize().Item1)
            eventDrawInfo.optionsEnabled[i] = false;
        }
      }
      ref string local = ref eventDrawInfo.optionsNamesAlt[i];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[i].FinalizeInColor()}";
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    if (!this.IfThisEventWasEverDone(gameState))
      this.MarkEventAsDone(gameState, choice);
    else
      gameState.eventsDone[this.Id].choice = choice;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) HighCouncilUtils.GetOfficialParliamentName(gameState, 4));
  }
}

using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Gamedesign.WarButtonsSystem;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(157)]
public class Event157 : AbstractEvent
{
  private readonly EventInfo _eventInfo = new EventInfo()
  {
    priority = 121,
    startDate = new DateTime(1986, 12, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private int[] _resultNumbers = Array.Empty<int>();
  private List<string> _additionalAttributes;

  public override EventInfo EventInfo => this._eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && gameState.currentWars.ContainsKey(Wars.AfganWar) && PoliticUtils.CheckAllMinisters(gameState);
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    int OptionsCount = 6;
    this._resultNumbers = new int[OptionsCount];
    this._additionalAttributes = EventUtils.CreateEventsParametres(gameState);
    string eventTitle = EventUtils.FormatTitleDescription(this.Id, (string) null, this._additionalAttributes.ToArray());
    string eventDesc = EventUtils.FormatEventDescription(this.Id, (string) null, this._additionalAttributes.ToArray());
    EventUtils.SetupEventDrawInfo(eventDrawInfo, this.Id, this._eventInfo, OptionsCount, eventTitle, eventDesc);
    List<UnitOfWork[]> descriptionVariants = EventUtils.PrepareDescriptionVariants(5, OptionsCount);
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[OptionsCount];
    for (int index = 0; index < OptionsCount; ++index)
    {
      this._resultNumbers[index] = this.CalculateResultNumber(index, gameState);
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      this.SetupOption(gameState, eventDrawInfo, index, descriptionVariants, unitOfWorkArray[index]);
    }
    return unitOfWorkArray;
  }

  private void SetupOption(
    GameState gameState1,
    EventDrawInfo eventDrawInfo,
    int optionIndex,
    List<UnitOfWork[]> descriptionVariants,
    UnitOfWork description)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter3 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    UnitOfWork unitOfWork1 = descriptionVariants[0][optionIndex];
    UnitOfWork unitOfWork2 = descriptionVariants[1][optionIndex];
    UnitOfWork unitOfWork3 = descriptionVariants[2][optionIndex];
    UnitOfWork unitOfWork4 = descriptionVariants[3][optionIndex];
    eventDrawInfo.optionsNames[optionIndex] = EventUtils.FormatOptionName(this.Id, optionIndex, (string) null, this._additionalAttributes.ToArray());
    switch (optionIndex)
    {
      case 0:
        conditionsFormatter1.AddCondition(LanguageManager.inst["events", $"events{this.Id}Adds1"], gameState1.currentWars[Wars.AfganWar].activateButtons.Contains(WarButtonsTypes.IntroduceTroops));
        conditionsFormatter1.AddArmyQuantityLevelCondition(gameState1, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCombatabilityCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState1, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        description.AddCombatability(-5f).AddArmyQuantityLevel(-5f).AddRadicalsPower(10f).AddUnityLevel(-5f).AddLiberalizationLevel(5f).AddAmericanEconomyLevel(gameState1, -5f).AddWarMoraleToOurSide(gameState1, 3, Wars.AfganWar).AddWarControlToAllRegions(gameState1, 7, Wars.AfganWar, 1).AddReserveAction(-25).AddIntelligentsiaLoyalty(-10f);
        if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
          description.AddCountryMilitaryAllianceRels(gameState1, -15f, Country.MilitaryAllianceType.NATO);
        description.AddCountryRelations(gameState1, 10f, Countries.Afghanistan);
        description.AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
        {
          Traits.Atlantophile,
          Traits.Compromise,
          Traits.Peaceful,
          Traits.Dissident
        });
        description.AddTraitPoliticLoyalityByList(5f, new List<Traits>()
        {
          Traits.StrongArm,
          Traits.Atlantophobe
        });
        if (gameState1.countries[Countries.China].activeInGame)
        {
          description.AddCountryRelations(gameState1, -15f, Countries.China);
          break;
        }
        break;
      case 1:
        conditionsFormatter1.AddCondition(LanguageManager.inst["events", $"events{this.Id}Adds1"], gameState1.currentWars[Wars.AfganWar].activateButtons.Contains(WarButtonsTypes.IntroduceTroops));
        conditionsFormatter1.HasFactionsDominateByList(gameState1, new HashSet<Factions>()
        {
          Factions.SocialPatriot,
          Factions.NeoStalinist,
          Factions.NationalLiberal
        }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
          description.AddCountryMilitaryAllianceRels(gameState1, -10f, Country.MilitaryAllianceType.NATO);
        description.AddLiberalizationLevel(5f).AddRadicalsPower(5f).AddIntelligentsiaLoyalty(-5f).AddPoliticalPower(-25f).AddWarMoraleToOurSide(gameState1, -5, Wars.AfganWar).AddWarControlToAllRegions(gameState1, 3, Wars.AfganWar, 1).AddOrderLevel(-20f);
        description.AddCountryRelations(gameState1, -5f, Countries.Afghanistan);
        description.AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
        {
          Traits.Atlantophile,
          Traits.Compromise,
          Traits.Peaceful,
          Traits.Dissident
        });
        description.AddTraitPoliticLoyalityByList(5f, new List<Traits>()
        {
          Traits.StrongArm,
          Traits.Atlantophobe
        });
        if (gameState1.countries[Countries.China].activeInGame)
        {
          description.AddCountryRelations(gameState1, -15f, Countries.China);
          break;
        }
        break;
      case 2:
        conditionsFormatter1.HasFactionsDominateByList(gameState1, new HashSet<Factions>()
        {
          Factions.NeoTrotskyist,
          Factions.Moderate,
          Factions.Reformist,
          Factions.LiberalDemocracy
        }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        EventCompletionState eventCompletionState1;
        conditionsFormatter2.AddCondition(LanguageManager.inst["events", $"events{this.Id}Adds0"], gameState1.eventsDone.TryGetValue(153, out eventCompletionState1) && eventCompletionState1.choice == 1).AddWarFactionsCondition(gameState1, 60f, Wars.AfganWar, 1, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        unitOfWork1.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.currentWars[Wars.AfganWar].warResultStatus = WarInfo.WarResultStatus.StatusQuo));
        unitOfWork1.AddWarMoraleToOurSide(gameState1, 10, Wars.AfganWar).AddWarControlToAllRegions(gameState1, 15, Wars.AfganWar, 1).AddMilitaryStaffLoyalty(5f).AddArmyLoyalty(15f).AddRadicalsPower(-5f).AddSpecialServicesLoyalty(5f).AddCountryRelations(gameState1, 10f, Countries.Afghanistan).AddWarMoraleToEnemySide(gameState1, -10, Wars.AfganWar);
        unitOfWork1.AddTraitPoliticLoyalityByList(10f, new List<Traits>()
        {
          Traits.Atlantophile,
          Traits.Compromise,
          Traits.Peaceful,
          Traits.Dissident
        });
        unitOfWork1.AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
        {
          Traits.StrongArm,
          Traits.Atlantophobe
        });
        unitOfWork2.AddWarMoraleToOurSide(gameState1, -5, Wars.AfganWar).AddMilitaryStaffLoyalty(-10f).AddArmyLoyalty(-15f).AddRadicalsPower(5f).AddSpecialServicesLoyalty(-15f);
        if (gameState1.countries[Countries.USA].activeInGame)
          unitOfWork2.AddCountryRelations(gameState1, 5f, Countries.USA, change_name: true);
        if (gameState1.countries[Countries.China].activeInGame)
          unitOfWork2.AddCountryRelations(gameState1, 5f, Countries.China, change_name: true);
        unitOfWork2.AddCountryLiberalization(gameState1, 15f, Countries.USSR, true);
        unitOfWork2.AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
        {
          Traits.Atlantophile,
          Traits.Compromise,
          Traits.Peaceful,
          Traits.Dissident
        });
        unitOfWork2.AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
        {
          Traits.StrongArm,
          Traits.Atlantophobe
        });
        break;
      case 3:
        conditionsFormatter1.AddCondition(LanguageManager.inst["events", $"events{this.Id}Adds1"], gameState1.currentWars[Wars.AfganWar].activateButtons.Contains(WarButtonsTypes.IntroduceTroops));
        conditionsFormatter2.HasFactionsDominateByList(gameState1, new HashSet<Factions>()
        {
          Factions.LiberalDemocracy,
          Factions.Reformist,
          Factions.NeoTrotskyist
        }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddTraitCharacterCondition(gameState1, gameState1.politicPositions[PoliticPosition.ForeignSecretary].Value, Traits.Atlantophile, true);
        EventCompletionState eventCompletionState2;
        conditionsFormatter1.AddCondition(LanguageManager.inst["events", $"events{this.Id}Adds5"], !gameState1.eventsDone.TryGetValue(137, out eventCompletionState2) || eventCompletionState2.choice <= 5 || eventCompletionState2.choice >= 8);
        unitOfWork1.AddWarMoraleToOurSide(gameState1, -5, Wars.AfganWar);
        unitOfWork1.AddMilitaryStaffLoyalty(-15f).AddSpecialServicesLoyalty(-15f).AddCountryRelations(gameState1, -15f, Countries.Afghanistan);
        if (gameState1.countries[Countries.China].activeInGame)
          unitOfWork1.AddCountryRelations(gameState1, 5f, Countries.China, change_name: true);
        if (gameState1.countries[Countries.USA].activeInGame)
          unitOfWork1.AddCountryRelations(gameState1, 15f, Countries.USA, change_name: true);
        unitOfWork1.AddTraitPoliticLoyalityByList(10f, new List<Traits>()
        {
          Traits.Atlantophile,
          Traits.Compromise,
          Traits.Peaceful,
          Traits.Dissident
        });
        unitOfWork1.AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
        {
          Traits.StrongArm,
          Traits.Atlantophobe
        });
        unitOfWork1.AddWarFactionLoyalty(gameState1, 5, Wars.AfganWar, 1);
        if (gameState1.countries[Countries.China].activeInGame)
          unitOfWork2.AddCountryRelations(gameState1, -10f, Countries.China, change_name: true);
        if (gameState1.countries[Countries.USA].activeInGame)
          unitOfWork2.AddCountryRelations(gameState1, -10f, Countries.USA, change_name: true);
        unitOfWork2.AddWarFactionLoyalty(gameState1, 5, Wars.AfganWar, 2);
        break;
      case 4:
        conditionsFormatter1.AddCondition(LanguageManager.inst["events", $"events{this.Id}Adds1"], gameState1.currentWars[Wars.AfganWar].activateButtons.Contains(WarButtonsTypes.IntroduceTroops));
        conditionsFormatter1.HasFactionsDominateByList(gameState1, new HashSet<Factions>()
        {
          Factions.LiberalDemocracy,
          Factions.Reformist,
          Factions.NeoTrotskyist
        }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        description.AddOrderLevel(-5f).AddPoliticalPower(-50f).AddMilitaryStaffLoyalty(-15f).AddSpecialServicesLoyalty(-15f).AddArmyLoyalty(15f).AddWarMoraleToOurSide(gameState1, -15, Wars.AfganWar).AddWarMoraleToEnemySide(gameState1, 10, Wars.AfganWar).AddCountryRelations(gameState1, -25f, Countries.Afghanistan);
        description.AddDiplomacyVector(gameState1, Countries.Afghanistan, -25f);
        if (gameState1.countries[Countries.Afghanistan].hasBase == Country.BasesType.Soviet)
          description.AddCountryBase(gameState1, Countries.Afghanistan, Countries.USSR, change_name: true);
        if (gameState1.countries[Countries.China].activeInGame)
          description.AddCountryRelations(gameState1, 25f, Countries.China, change_name: true);
        if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact)))
          description.AddCountryMilitaryAllianceRels(gameState1, -10f, Country.MilitaryAllianceType.WarsawPact);
        if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
          description.AddCountryMilitaryAllianceRels(gameState1, 10f, Country.MilitaryAllianceType.NATO);
        description.AddTraitPoliticLoyalityByList(10f, new List<Traits>()
        {
          Traits.Atlantophile,
          Traits.Compromise,
          Traits.Peaceful,
          Traits.Dissident
        }).AddTraitPoliticLoyalityByList(-15f, new List<Traits>()
        {
          Traits.StrongArm,
          Traits.Atlantophobe
        });
        description.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) => gameState3.currentWars[Wars.AfganWar].activateButtons.Remove(WarButtonsTypes.IntroduceTroops)));
        description.AddWarFactionLoyalty(gameState1, 10, Wars.AfganWar, 2);
        break;
      case 5:
        description.AddMilitaryStaffLoyalty(-5f).AddRadicalsPower(5f).AddIntelligentsiaLoyalty(-5f).AddPoliticalPower(-15f);
        if (gameState1.countries[Countries.China].activeInGame)
          description.AddCountryRelations(gameState1, -5f, Countries.China, change_name: true);
        if (gameState1.countries[Countries.USA].activeInGame)
        {
          description.AddCountryRelations(gameState1, -5f, Countries.USA, change_name: true);
          break;
        }
        break;
    }
    eventDrawInfo.optionsConditions[optionIndex] = EventUtils.GenerateConditions(conditionsFormatter1, conditionsFormatter2, conditionsFormatter3);
    eventDrawInfo.optionsEnabled[optionIndex] = (EventUtils.CheckConditions(conditionsFormatter1, conditionsFormatter2, conditionsFormatter3) ? 1 : 0) != 0;
    eventDrawInfo.optionsNamesAlt[optionIndex] = EventUtils.GenerateOptionDescription(descriptionVariants, optionIndex, description);
    EventUtils.FinalizeDescription(descriptionVariants, optionIndex, description, this._resultNumbers);
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    int num;
    if (choice >= 2)
    {
      switch (choice - 2)
      {
        case 0:
          num = this._resultNumbers[choice] == 0 ? 2 : 3;
          break;
        case 1:
          num = this._resultNumbers[choice] == 0 ? 4 : 5;
          break;
        case 2:
          num = 6;
          break;
        default:
          num = 7;
          break;
      }
    }
    else
      num = choice;
    int choice1 = num;
    EventUtils.ExecuteEventEffects(gameState, this.Id, choice1);
    EventUtils.UpdateCountryBoundaries(gameState);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice1}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }

  private int CalculateResultNumber(int choiceIndex, GameState gameState)
  {
    bool flag1 = WarsUtils.GetTotalWarControlSide2(gameState, Wars.AfganWar) < 20 || gameState.Defcon == 5 && gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom;
    bool flag2 = gameState.Defcon == 5 && gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom && WarsUtils.GetTotalWarControlSide2(gameState, Wars.AfganWar) < 40;
    switch (choiceIndex)
    {
      case 2:
        return !flag1 ? 1 : 0;
      case 3:
        return !flag2 ? 1 : 0;
      default:
        return 0;
    }
  }
}

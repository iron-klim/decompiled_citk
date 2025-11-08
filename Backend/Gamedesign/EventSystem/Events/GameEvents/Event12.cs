using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(12)]
public class Event12 : AbstractEvent
{
  private readonly EventInfo _eventInfo = new EventInfo()
  {
    priority = 191,
    startDate = DateTime.MinValue,
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Dialog
  };
  private int[] _resultNumbers = Array.Empty<int>();
  private readonly List<string> _additionalAttributes = new List<string>();
  private int crisisSector;
  private int strongSector;
  private Characters minister;

  public override EventInfo EventInfo => this._eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (!PoliticUtils.CheckAllMinisters(gameState) || this.IfThisEventWasEverDone(gameState))
      return false;
    return (double) gameState.LightIndustryEffectiveness < 10.0 || (double) gameState.HeavyIndustryEffectiveness < 10.0 || (double) gameState.ArmyIndustryEffectiveness < 10.0 || (double) gameState.ServicesEffectiveness < 10.0 || (double) gameState.AgroEffectiveness < 10.0;
  }

  private string GetAnswerString(GameState gameState, int optionIndex)
  {
    switch (optionIndex)
    {
      case 0:
        return $"events12Answer0var{this.crisisSector}";
      case 1:
        return $"events12Answer2var{this.crisisSector}";
      case 2:
        return $"events12Answer3var{(int) PoliticUtils.GetFactionFromPolitician(gameState.characters[this.minister])}";
      default:
        return $"events12Answer4var{this.GetEconomyNumber(gameState)}";
    }
  }

  private void AddSectorEffect(int sector, float effect, UnitOfWork description)
  {
    switch (sector)
    {
      case 0:
        description.AddLightIndustryEffectiveness(effect);
        break;
      case 1:
        description.AddHeavyIndustryEffectiveness(effect);
        break;
      case 2:
        description.AddServicesEffectiveness(effect);
        break;
      case 3:
        description.AddAgroEffectiveness(effect);
        break;
      case 4:
        description.AddArmyIndustryEffectiveness(effect);
        break;
      default:
        Console.WriteLine($"Unknown sector index: {sector}");
        break;
    }
  }

  private Characters GetMinister(GameState gameState, int sector)
  {
    Characters minister;
    switch (sector)
    {
      case 0:
        minister = gameState.politicPositions[PoliticPosition.MinisterOfIndustry].Value;
        break;
      case 1:
        minister = gameState.politicPositions[PoliticPosition.MinisterOfIndustry].Value;
        break;
      case 2:
        minister = gameState.politicPositions[PoliticPosition.MinisterOfFinance].Value;
        break;
      case 3:
        minister = gameState.politicPositions[PoliticPosition.MinisterOfAgriculture].Value;
        break;
      case 4:
        minister = gameState.politicPositions[PoliticPosition.MinisterOfDefense].Value;
        break;
      default:
        minister = Characters.Gorbunov;
        break;
    }
    return minister;
  }

  private void UseNeededParametres(GameState gameState)
  {
    List<float> source = new List<float>()
    {
      gameState.LightIndustryEffectiveness,
      gameState.HeavyIndustryEffectiveness,
      gameState.ServicesEffectiveness,
      gameState.AgroEffectiveness,
      gameState.ArmyIndustryEffectiveness
    };
    this.crisisSector = source.IndexOf(source.Min());
    this.strongSector = source.Select((value, index) => new
    {
      value = value,
      index = index
    }).Where(x => x.index != this.crisisSector).OrderByDescending(x => x.value).First().index;
    this.minister = this.GetMinister(gameState, this.crisisSector);
  }

  private void GetEconomyTypeEffect(GameState gameState, UnitOfWork description)
  {
    switch (this.GetEconomyNumber(gameState))
    {
      case 0:
        description.AddUnityLevel(-25f);
        break;
      case 1:
        description.AddRadicalsPower(25f);
        break;
      case 2:
        description.AddCorruptionLevel(25f);
        break;
      case 3:
        description.AddLiberalizationLevel(30f);
        break;
      case 4:
        description.AddUnityLevel(-25f);
        break;
      default:
        Console.WriteLine("Unknown economy index");
        break;
    }
  }

  private int GetEconomyNumber(GameState gameState)
  {
    int economyNumber;
    switch (gameState.doctrines[DoctrineType.TypeOfEconomy].branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Top:
        economyNumber = 3;
        break;
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        economyNumber = 1;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        economyNumber = 4;
        break;
      default:
        economyNumber = !DoctrineUtils.IsMarketEconomy(gameState) ? 0 : 2;
        break;
    }
    return economyNumber;
  }

  private void UseFactionEffect(
    GameState gameState,
    Factions faction,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter condition,
    UnitOfWork description)
  {
    switch (faction)
    {
      case Factions.SocialPatriot:
        condition.AddGeneralsLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        condition.AddArmyQuantityLevelCondition(gameState, 30f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        description.AddArmyLoyalty(-15f);
        description.AddSelfFulfillment(-15f);
        break;
      case Factions.NeoTrotskyist:
        condition.AddLiberalizationLevelCondition(gameState, 20f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.LessOE);
        condition.AddRadicalsPowerCondition(gameState, 20f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.LessOE);
        description.AddEducationAccess(-20f);
        description.AddSelfFulfillment(-20f);
        break;
      case Factions.NeoStalinist:
        condition.AddUnityLevelCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        description.AddLuxuryGoodsLevel(-10f);
        description.AddIntelligentsiaLoyalty(-25f);
        break;
      case Factions.Conservative:
        condition.AddLiberalizationLevelCondition(gameState, 20f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.LessOE);
        condition.AddRadicalsPowerCondition(gameState, 20f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.LessOE);
        description.AddSpiritualContentment(-20f);
        description.AddUnityLevel(-20f);
        break;
      case Factions.Moderate:
        condition.AddKGBLoyalCondition(gameState, 80f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        condition.AddKGBPowerCondition(gameState, 30f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        description.AddSpecialServices(-30f);
        description.AddFreedomLevel(-20f);
        break;
      case Factions.Reformist:
        condition.AddCorruptionLevelCondition(gameState, 10f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.LessOE);
        condition.AddForgeryLevelCondition(gameState, 10f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.LessOE);
        description.AddCompetitivenessLevel(-10f);
        description.AddLiberalizationLevel(10f);
        break;
      case Factions.LiberalDemocracy:
        if (gameState.Defcon == 5 && gameState.countries[Countries.USA].trade && gameState.countries[Countries.USA].activeInGame)
        {
          condition.AddCountryTradeCondition(gameState, Countries.USA, true);
          condition.AddDefconCondition(gameState, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal);
          description.AddUSLoan(150);
          description.AddAmericanEconomyLevel(gameState, 20f);
          break;
        }
        if ((double) gameState.countries[Countries.France].RelationshipWithPlayer > 75.0 && gameState.countries[Countries.France].trade && gameState.countries[Countries.France].activeInGame)
        {
          condition.AddCountryTradeCondition(gameState, Countries.France, true);
          condition.AddRelationsWithCountryCondition(gameState, Countries.France, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          description.AddCompetitivenessLevel(-10f);
          description.AddFranceLoan(150);
          break;
        }
        condition.AddModifiesActiveCondition(gameState, 67, true);
        description.AddIMFLoan(150);
        description.AddMilitaryStaffLoyalty(-30f);
        description.AddUnityLevel(-15f);
        break;
      case Factions.NationalLiberal:
        condition.AddPoliticalPowerCondition(gameState, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        description.AddPoliticalPower(-150f);
        description.AddCorruptionLevel(10f);
        description.AddForgeryLevel(10f);
        break;
    }
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.UseNeededParametres(gameState);
    int OptionsCount = 4;
    this._resultNumbers = new int[OptionsCount];
    this._additionalAttributes.Add(LanguageManager.inst["events", $"events12Otrasl{this.crisisSector}"]);
    this._additionalAttributes.Add(PoliticUtils.GetPositionStringName(gameState, gameState.politicPositions[this.minister].Value, true));
    string eventTitle = EventUtils.FormatTitleDescription(this.Id, $"events12Title{this.crisisSector}", this._additionalAttributes.ToArray());
    string eventDesc = EventUtils.FormatEventDescription(this.Id, (string) null, this._additionalAttributes.ToArray());
    EventUtils.SetupEventDrawInfo(eventDrawInfo, this.Id, this._eventInfo, OptionsCount, eventTitle, eventDesc, this.minister);
    List<UnitOfWork[]> descriptionVariants = EventUtils.PrepareDescriptionVariants(2, OptionsCount);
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
    GameState gameState,
    EventDrawInfo eventDrawInfo,
    int optionIndex,
    List<UnitOfWork[]> descriptionVariants,
    UnitOfWork description)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter condition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    this.AddSectorEffect(this.crisisSector, 30f, description);
    switch (optionIndex)
    {
      case 0:
        description.AddReserveAction(-50);
        break;
      case 1:
        this.AddSectorEffect(this.strongSector, -30f, description);
        description.AddPoliticLoyalty(-25, this.GetMinister(gameState, this.strongSector));
        break;
      case 2:
        this.UseFactionEffect(gameState, PoliticUtils.GetFactionFromPolitician(gameState.characters[this.minister]), condition, description);
        break;
      case 3:
        this.GetEconomyTypeEffect(gameState, description);
        break;
    }
    description.AddMonthsOfIllness(gameState, this.minister, 6);
    eventDrawInfo.optionsNames[optionIndex] = EventUtils.FormatOptionName(this.Id, optionIndex, this.GetAnswerString(gameState, optionIndex), this._additionalAttributes.ToArray());
    eventDrawInfo.optionsConditions[optionIndex] = EventUtils.GenerateConditions(condition, conditionsFormatter1, conditionsFormatter2);
    eventDrawInfo.optionsEnabled[optionIndex] = (EventUtils.CheckConditions(condition, conditionsFormatter1, conditionsFormatter2) ? 1 : 0) != 0;
    eventDrawInfo.optionsNamesAlt[optionIndex] = EventUtils.GenerateOptionDescription(descriptionVariants, optionIndex, description);
    EventUtils.FinalizeDescription(descriptionVariants, optionIndex, description, this._resultNumbers);
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this._additionalAttributes.Clear();
    this._additionalAttributes.Add(PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President));
    this._additionalAttributes.Add(LanguageManager.inst["events", $"events12DotOtrasl{this.strongSector}"]);
    this._additionalAttributes.Add(LanguageManager.inst["events", $"events12Otrasl{this.crisisSector}"]);
    EventUtils.ExecuteEventEffects(gameState, this.Id, choice);
    EventUtils.UpdateCountryBoundaries(gameState);
    return EventUtils.FormatNewEventOutcome(gameState, this.Id, choice, this.GetResultText(gameState, choice, this._resultNumbers), this._additionalAttributes.ToArray());
  }

  private (string customKey, string customOutcomeKey) GetResultText(
    GameState gameState,
    int choiceIndex,
    int[] resultNumbers)
  {
    return ((string) null, (string) null);
  }

  private int CalculateResultNumber(int choiceIndex, GameState gameState) => 0;
}

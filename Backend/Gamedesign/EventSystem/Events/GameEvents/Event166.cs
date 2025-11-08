using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(166)]
public class Event166 : AbstractEvent
{
  private readonly EventInfo _eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1990, 6, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private int[] _resultNumbers = Array.Empty<int>();
  private List<string> _additionalAttributes;

  public override bool CheckConditions(GameState gameState)
  {
    return PoliticUtils.CheckAllMinisters(gameState) && !this.IfThisEventWasEverDone(gameState) && gameState.activeModificators.ContainsKey(22) && gameState.acceptedDecisions.Contains(11) && gameState.Reserve > 100;
  }

  public override EventInfo EventInfo => this._eventInfo;

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    int OptionsCount = 5;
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
    GameState gameState,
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
    ModificatorState modificatorState;
    if (optionIndex != 3 && gameState.activeModificators.TryGetValue(61, out modificatorState) && modificatorState.level > 1)
    {
      if (optionIndex != 4)
        description.AddLevelModifies(gameState, 61, modificatorState.level > 2 ? -2 : -1, true);
      else
        description.AddLevelModifies(gameState, 61, 1, true);
    }
    int[] numArray1 = new int[4]{ 65, 100, 50, 25 };
    int[] numArray2 = new int[4]{ 0, 150, 75, 50 };
    if (optionIndex < numArray1.Length)
    {
      conditionsFormatter1.AddReserveCondition(gameState, numArray1[optionIndex], Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      if (numArray1[optionIndex] > 0)
        unitOfWork2.AddReserveAction(-numArray1[optionIndex]);
      if (numArray2[optionIndex] > 0)
        unitOfWork1.AddReserveAction(numArray2[optionIndex]);
    }
    switch (optionIndex)
    {
      case 0:
        unitOfWork1.AddEmploymentLevel(3f).AddEducation(10f).AddEducationAccess(10f).AddUnityLevel(5f).AddLiberalizationLevel(-5f).AddRadicalsPower(-5f).AddServicesEffectiveness(10f).AddLuxuryGoodsLevel(10f).AddSubjectRels(gameState, Countries.USSR, 15f).AddSubjectDipVector(gameState, Countries.USSR, 15f).AddSpiritualContentment(5f);
        unitOfWork2.AddEmploymentLevel(3f).AddLiberalizationLevel(5f).AddRadicalsPower(5f).AddSpiritualContentment(-5f).AddFreedomLevel(-5f).AddCorruptionLevel(5f).AddForgeryLevel(5f);
        break;
      case 1:
        unitOfWork1.AddLuxuryGoodsLevel(20f).AddServicesEffectiveness(20f).AddRadicalsPower(-10f).AddSpiritualContentment(5f).AddUnityLevel(5f).AddCompetitivenessLevel(5f).AddCountryLiberalization(gameState, -10f, Countries.USSR, true).AddCountryZoneDiplomacyVector(7f).AddCountryZoneDiplomacyVector(7f, Country.ZoneType.NorthAmerica);
        if (gameState.countries[Countries.USA].activeInGame)
          unitOfWork1.AddAmericanPopularHappiness(gameState, -15f).AddAmericanEconomyLevel(gameState, -10f);
        unitOfWork2.AddEmploymentLevel(5f).AddLiberalizationLevel(5f).AddRadicalsPower(5f).AddSpiritualContentment(-5f).AddFreedomLevel(-5f).AddCorruptionLevel(5f).AddForgeryLevel(5f);
        break;
      case 2:
        unitOfWork1.AddSpiritualContentment(5f).AddRadicalsPower(-5f).AddUnityLevel(5f).AddServicesEffectiveness(10f).AddLuxuryGoodsLevel(10f).AddEmploymentLevel(5f).AddLiberalizationLevel(-5f);
        unitOfWork2.AddEmploymentLevel(5f).AddLiberalizationLevel(5f).AddRadicalsPower(5f).AddSpiritualContentment(-5f).AddFreedomLevel(-5f).AddCorruptionLevel(5f).AddForgeryLevel(5f);
        break;
      case 3:
        conditionsFormatter2.GetDoctrineType(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.Bottom, 0, true).AddPlannedEconomyCondition(gameState, false);
        unitOfWork1.AddEmploymentLevel(5f).AddLuxuryGoodsLevel(15f).AddServicesEffectiveness(20f).AddCompetitivenessLevel(15f);
        unitOfWork2.AddEmploymentLevel(5f).AddLiberalizationLevel(5f).AddRadicalsPower(5f).AddLuxuryGoodsLevel(10f).AddSpiritualContentment(-5f).AddFreedomLevel(-5f).AddCorruptionLevel(5f).AddForgeryLevel(5f);
        if (gameState.countries[Countries.USA].activeInGame)
        {
          unitOfWork2.AddAmericanEconomyLevel(gameState, 10f);
          break;
        }
        break;
      case 4:
        description.AddSpiritualContentment(-5f).AddRadicalsPower(5f).AddLiberalizationLevel(5f).AddUnityLevel(-5f);
        break;
    }
    if (optionIndex < 4)
      unitOfWork1.AddText(this.GetModificatorInfo(gameState));
    eventDrawInfo.optionsConditions[optionIndex] = EventUtils.GenerateConditions(conditionsFormatter1, conditionsFormatter2, conditionsFormatter3);
    eventDrawInfo.optionsEnabled[optionIndex] = (EventUtils.CheckConditions(conditionsFormatter1, conditionsFormatter2, conditionsFormatter3) ? 1 : 0) != 0;
    eventDrawInfo.optionsNamesAlt[optionIndex] = EventUtils.GenerateOptionDescription(descriptionVariants, optionIndex, description, "events42Adds");
    EventUtils.FinalizeDescription(descriptionVariants, optionIndex, description, this._resultNumbers);
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    Country.GovernmentType governmentType = gameState.countries[Countries.USSR].governmentType.Value;
    int num;
    switch (choice)
    {
      case 0:
        num = this._resultNumbers[choice] == 0 ? 1 : 2;
        break;
      case 1:
        num = this._resultNumbers[choice] == 0 ? 3 : 4;
        break;
      case 2:
        num = this._resultNumbers[choice] == 0 ? 5 : 6;
        break;
      case 3:
        num = this._resultNumbers[choice] == 0 ? 7 : 8;
        break;
      case 4:
        num = 9;
        break;
      default:
        throw new ArgumentOutOfRangeException(nameof (choice));
    }
    int choice1 = num;
    this.MarkEventAsDone(gameState, choice1);
    GameRules gameRules = GameStateManager.inst.GameRules;
    string str1;
    if (gameRules.authoritarian_left.Contains(governmentType))
    {
      string str2 = LanguageManager.inst["events", "events166ConsoleName0"];
      int year = gameState.date.Year;
      string str3 = year.ToString();
      year = gameState.date.Year;
      int startIndex = year.ToString().Length - 2;
      string str4 = str3.Substring(startIndex);
      str1 = str2 + str4;
    }
    else
      str1 = !gameRules.authoritarian_right.Contains(governmentType) ? (!gameRules.liberal_left.Contains(governmentType) ? LanguageManager.inst["events", "events166ConsoleName3"] : LanguageManager.inst["events", "events166ConsoleName2"]) : LanguageManager.inst["events", "events166ConsoleName1"];
    EventUtils.ExecuteEventEffects(gameState, this.Id, choice);
    EventUtils.UpdateCountryBoundaries(gameState);
    this._additionalAttributes.Clear();
    this._additionalAttributes.Add(CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
    this._additionalAttributes.Add(str1);
    GameState gameState1 = gameState;
    int id = this.Id;
    int choice2 = choice;
    int[] resultNumbers = this._resultNumbers;
    string[] array = this._additionalAttributes.ToArray();
    string customOutcomeKey = $"success{this._resultNumbers[choice]}";
    string[] strArray = array;
    return EventUtils.FormatEventOutcome(gameState1, id, choice2, resultNumbers, (string) null, customOutcomeKey, true, true, strArray);
  }

  private int CalculateResultNumber(int choiceIndex, GameState gameState)
  {
    switch (choiceIndex)
    {
      case 0:
        return (double) gameState.UnityLevel <= 90.0 && (gameState.doctrines[DoctrineType.TradePolicy].branch != AbstractDoctrine.DoctrineBranchType.Top || (double) gameState.UnityLevel <= 70.0) ? 1 : 0;
      case 1:
        return (double) gameState.CompetitivenessLevel <= 80.0 && gameState.countries[Countries.USA].activeInGame ? 1 : 0;
      case 2:
        return (double) gameState.SelfFulfillment <= 75.0 && (gameState.doctrines[DoctrineType.TradePolicy].branch != AbstractDoctrine.DoctrineBranchType.Top || (double) gameState.SelfFulfillment <= 50.0) ? 1 : 0;
      case 3:
        return (double) gameState.CorruptionLevel >= 20.0 || (double) gameState.LightIndustryEffectiveness <= 70.0 && (double) gameState.ServicesEffectiveness <= 70.0 ? 1 : 0;
      default:
        return 0;
    }
  }

  private string GetModificatorInfo(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddText($"\n<color=blue>{string.Format(LanguageManager.inst["modif_desc", "modifChange1"], (object) LanguageManager.inst["modif_names", "modif22"])}</color>\n");
    int num = 2;
    switch (gameState.activeModificators.ContainsKey(22) ? gameState.activeModificators[22].level : 1)
    {
      case 1:
        textFormatter.AddLightIndustryEffectiveness(0.5f * (float) num);
        textFormatter.AddServicesEffectiveness(0.5f * (float) num);
        textFormatter.AddCivilianPoints((float) num);
        break;
      case 2:
        textFormatter.AddHeavyIndustryEffectiveness(0.5f * (float) num);
        textFormatter.AddArmyIndustryEffectiveness(0.5f * (float) num);
        textFormatter.AddMilitaryPoints((float) num);
        break;
      case 3:
        textFormatter.AddLightIndustryEffectiveness(0.5f * (float) num);
        textFormatter.AddServicesEffectiveness(0.5f * (float) num);
        textFormatter.AddCivilianPoints((float) num);
        textFormatter.AddSelfFulfillment(0.5f * (float) num);
        textFormatter.AddLuxuryGoodsLevel(0.5f * (float) num);
        textFormatter.AddRadicalsPower(-0.5f * (float) num);
        break;
      case 4:
        textFormatter.AddHeavyIndustryEffectiveness(0.5f * (float) num);
        textFormatter.AddArmyIndustryEffectiveness(0.5f * (float) num);
        textFormatter.AddMilitaryPoints((float) num);
        textFormatter.AddSpecialServices(0.5f * (float) num);
        textFormatter.AddCombatability(0.5f * (float) num);
        textFormatter.AddCorruptionLevel(-0.5f * (float) num);
        break;
    }
    return textFormatter.NewFinalizeInColor();
  }
}

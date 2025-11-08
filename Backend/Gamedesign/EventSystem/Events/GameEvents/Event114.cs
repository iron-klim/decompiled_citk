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

[Event(114)]
public class Event114 : AbstractEvent
{
  private readonly EventInfo _eventInfo = new EventInfo()
  {
    priority = 178,
    startDate = new DateTime(1993, 3, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private int[] _resultNumbers = Array.Empty<int>();
  private List<string> _additionalAttributes;

  public override EventInfo EventInfo => this._eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && !DoctrineUtils.IsPlannedEconomy(gameState) && (double) gameState.SelfFulfillment < 60.0;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    int OptionsCount = 3;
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
    switch (optionIndex)
    {
      case 0:
        conditionsFormatter1.AddKGBLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        description.AddSpecialServices(-15f).AddSpecialServicesLoyalty(-15f).AddPoliticalPower(-100f).AddUnityLevel(5f).AddRadicalsPower(-10f).AddFreedomLevel(-5f).AddCorruptionLevel(-10f);
        break;
      case 1:
        conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.JudicialPower, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false).AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        description.AddRadicalsPower(-5f).AddSelfFulfillment(-10f).AddLiberalizationLevel(-5f).AddPoliticalPower(-50f).AddUnityLevel(-5f);
        description.AddCharacter(gameState, Characters.Mavrodi, true);
        description.AddPoliticPower(50, Characters.Mavrodi);
        break;
      case 2:
        description.AddRadicalsPower(25f).AddSelfFulfillment(-25f).AddOrderLevel(-10f).AddUnityLevel(-15f);
        description.AddCharacter(gameState, Characters.Mavrodi, true);
        description.AddPoliticPower(70, Characters.Mavrodi);
        break;
    }
    eventDrawInfo.optionsConditions[optionIndex] = EventUtils.GenerateConditions(conditionsFormatter1, conditionsFormatter2, conditionsFormatter3);
    eventDrawInfo.optionsEnabled[optionIndex] = (EventUtils.CheckConditions(conditionsFormatter1, conditionsFormatter2, conditionsFormatter3) ? 1 : 0) != 0;
    eventDrawInfo.optionsNamesAlt[optionIndex] = EventUtils.GenerateOptionDescription(descriptionVariants, optionIndex, description) + this.GetModifesDescription(gameState, optionIndex);
    if (optionIndex > 0)
    {
      description.AddActiveModifies(gameState, 59, true);
      description.AddEventTimerWithoutText(289, 12);
    }
    EventUtils.FinalizeDescription(descriptionVariants, optionIndex, description, this._resultNumbers);
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    EventUtils.ExecuteEventEffects(gameState, this.Id, choice);
    EventUtils.UpdateCountryBoundaries(gameState);
    return EventUtils.FormatEventOutcome(gameState, this.Id, choice, this._resultNumbers, (string) null, (string) null, false, false, this._additionalAttributes.ToArray());
  }

  private int CalculateResultNumber(int choiceIndex, GameState gameState) => 0;

  private string GetModifesDescription(GameState gameState, int optionIndex)
  {
    if (optionIndex == 0)
      return (string) null;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddActiveModifies(gameState, 59, true);
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue");
    textFormatter.AddPoliticalPower(-50f);
    textFormatter.AddSelfFulfillment(-2f);
    textFormatter.AddLiberalizationLevel(1f);
    textFormatter.AddUnityLevel(-2f);
    return textFormatter.NewFinalizeInColor();
  }
}

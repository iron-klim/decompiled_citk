using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class EventUtils
{
  public static Characters? TryResolveCharacterFromLinkId(string linkId)
  {
    string[] strArray = linkId.Contains(".") ? linkId.Split('.', StringSplitOptions.None) : throw new ArgumentException("Неправильное форматирование ссылки");
    return strArray[0] != "pol" ? new Characters?() : new Characters?((Characters) Enum.Parse(typeof (Characters), strArray[1]));
  }

  public static (string description, string header) GetLinkText(
    GameState gameState,
    GameRules gameRules,
    string linkId)
  {
    string[] strArray = linkId.Contains(".") ? linkId.Split('.', StringSplitOptions.None) : throw new ArgumentException("Неправильное форматирование ссылки");
    switch (strArray[0])
    {
      case "pol":
        return CharacterUtils.GetPoliticDescriptionForLink(gameState, (Characters) Enum.Parse(typeof (Characters), strArray[1]));
      case "country":
        return CountryUtils.GetCountryDescriptionForLink(gameState, (Countries) Enum.Parse(typeof (Countries), strArray[1]));
      case "economyAlliance":
        return CountryUtils.GetEconomyAllianceDescriptionForLink(gameState, (Country.EconomyAllianceType) Enum.Parse(typeof (Country.EconomyAllianceType), strArray[1]));
      case "militaryAlliance":
        return CountryUtils.GetMilitaryAllianceDescriptionForLink(gameState, (Country.MilitaryAllianceType) Enum.Parse(typeof (Country.MilitaryAllianceType), strArray[1]));
      default:
        throw new ArgumentException("Неправильное форматирование ссылки");
    }
  }

  public static void TickEventCompletionsExpirationDates(GameState gameState)
  {
    foreach (int key in gameState.eventsDone.Where<KeyValuePair<int, EventCompletionState>>((Func<KeyValuePair<int, EventCompletionState>, bool>) (pair => pair.Value.expirationDate <= gameState.date)).Select<KeyValuePair<int, EventCompletionState>, int>((Func<KeyValuePair<int, EventCompletionState>, int>) (pair => pair.Key)).ToList<int>())
      gameState.eventsDone.Remove(key);
  }

  public static void ClearInvalidEvents(GameState gameState)
  {
    while (gameState.currentEventsIds.Count > 0)
    {
      (int id, bool shouldNotConditionsBeCheckedAfterItsAdded) tuple = gameState.currentEventsIds.Peek();
      if (tuple.shouldNotConditionsBeCheckedAfterItsAdded || EventManager.inst.CheckEventConditions(tuple.id, gameState))
        break;
      gameState.currentEventsIds.Pop();
    }
  }

  public static void ExecuteEventEffects(
    GameState gameState,
    int Id,
    int choice,
    int variantOfChoice = 0)
  {
    if (!gameState.eventsDone.ContainsKey(Id))
    {
      gameState.eventsDone.Add(Id, new EventCompletionState(choice, variantOfChoice, DateTime.MaxValue, gameState.date));
    }
    else
    {
      gameState.eventsDone[Id].choice = choice;
      gameState.eventsDone[Id].variantOfChoice = new int?(variantOfChoice);
    }
  }

  private static bool CheckEventCategory(string key)
  {
    return LanguageManager.inst.CheckItemAvailabilityInCategory("events", key);
  }

  public static string FormatEventOutcome(
    GameState gameState,
    int Id,
    int choice,
    int[] resultNumbers,
    string customKey = null,
    string customOutcomeKey = null,
    bool needVariant = false,
    bool needOutcome = false,
    params string[] additionalStrings)
  {
    if (customKey == null)
      customKey = resultNumbers == null || choice < 0 || choice >= resultNumbers.Length || !((UnityEngine.Object) LanguageManager.inst != (UnityEngine.Object) null) || !EventUtils.CheckEventCategory($"events{Id}Result{choice}var{resultNumbers[choice]}") ? $"events{Id}Result{choice}" : $"events{Id}Result{choice}var{resultNumbers[choice]}";
    if (customOutcomeKey == null)
      customOutcomeKey = "outcomeNEW";
    StringBuilder stringBuilder = new StringBuilder();
    if (needVariant)
    {
      if (needOutcome)
        stringBuilder.AppendLine($"<align=center><b>{LanguageManager.inst["events", customOutcomeKey ?? ""]}</b></align>");
      else if (resultNumbers != null && resultNumbers[choice] >= 0 && EventUtils.CheckEventCategory($"events{Id}Result{choice}var{resultNumbers[choice]}"))
        stringBuilder.AppendLine($"<align=center><b>{LanguageManager.inst["events", $"{customOutcomeKey}{resultNumbers[choice]}"]}</b></align>");
    }
    stringBuilder.AppendLine(string.Format(LanguageManager.inst["events", customKey], (object[]) additionalStrings));
    return stringBuilder.ToString();
  }

  public static (string customKey, string customOutcomeKey) FormatSeveralOutcomeText(
    GameState gameState,
    int Id,
    int choiceIndex,
    int resultNumbers)
  {
    return ($"events{Id}Result{choiceIndex}var{resultNumbers}", $"outcomeNEW{resultNumbers}");
  }

  public static string FormatNewEventOutcome(
    GameState gameState,
    int Id,
    int choiceIndex,
    (string customKey, string customOutcomeKey) answerItems,
    params string[] additionalStrings)
  {
    StringBuilder stringBuilder = new StringBuilder();
    string str = $"events{Id}Result{choiceIndex}";
    if (!string.IsNullOrEmpty(answerItems.customOutcomeKey))
      stringBuilder.AppendLine($"<align=center><b>{LanguageManager.inst["events", answerItems.customOutcomeKey]}</b></align>");
    if (!string.IsNullOrEmpty(answerItems.customKey))
      str = answerItems.customKey;
    stringBuilder.AppendLine(string.Format(LanguageManager.inst["events", str], (object[]) additionalStrings));
    return stringBuilder.ToString();
  }

  public static bool HasEventWithChoice(GameState gameState, int Id, int choice)
  {
    EventCompletionState eventCompletionState;
    return gameState.eventsDone.TryGetValue(Id, out eventCompletionState) && eventCompletionState.choice == choice;
  }

  public static string FormatEndingTitleDescription(
    int Id,
    int number = -1,
    string customKey = null,
    params string[] additionalAttributes)
  {
    string str = customKey ?? $"ending{Id}";
    if (number >= 0)
      str = $"ending{Id}var{number}";
    return string.Format(LanguageManager.inst["endings_names", str], (object[]) additionalAttributes);
  }

  public static string FormatEndingDescription(
    int Id,
    int number = -1,
    string customKey = null,
    params string[] additionalAttributes)
  {
    string str = customKey ?? $"ending{Id}";
    if (number >= 0)
      str = $"ending{Id}var{number}";
    return string.Format(LanguageManager.inst["endings_desc", str], (object[]) additionalAttributes);
  }

  public static string FormatTitleDescription(
    int Id,
    string customKey = null,
    params string[] additionalAttributes)
  {
    string str = customKey ?? $"events{Id}Title";
    return string.Format(LanguageManager.inst["events", str], (object[]) additionalAttributes);
  }

  public static string FormatEventDescription(
    int Id,
    string customKey = null,
    params string[] additionalAttributes)
  {
    string str = customKey ?? $"events{Id}Desc";
    return string.Format(LanguageManager.inst["events", str], (object[]) additionalAttributes);
  }

  public static string FormatOptionName(
    int Id,
    int optionIndex,
    string customKey = null,
    params string[] additionalAttributes)
  {
    string str = customKey ?? $"events{Id}Answer{optionIndex}";
    return string.Format(LanguageManager.inst["events", str], (object[]) additionalAttributes);
  }

  private static UnitOfWork ConvertDescriptionResult(UnitOfWork source, UnitOfWork destination)
  {
    if (source.HasActions)
      destination.Append(source);
    return destination;
  }

  public static UnitOfWork FinalizeDescription(
    List<UnitOfWork[]> descriptionVariants,
    int optionIndex,
    UnitOfWork description,
    int[] resultNumbers)
  {
    return EventUtils.ConvertDescriptionResult(descriptionVariants[resultNumbers[optionIndex]][optionIndex], description);
  }

  public static List<string> CreateEventsParametres(GameState gameState)
  {
    return ((IEnumerable<string>) new string[6]
    {
      CountryUtils.GetCountryName(gameState, gameState.playerCountry, true),
      HighCouncilUtils.GetOfficialParliamentName(gameState, 4, true),
      PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true),
      PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true),
      CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1,
      MinisterUtils.GetLeaderCallName(gameState, true)
    }).ToList<string>();
  }

  public static List<UnitOfWork[]> PrepareDescriptionVariants(
    int DescriptionVariants,
    int OptionsCount)
  {
    return Enumerable.Range(0, DescriptionVariants).Select<int, UnitOfWork[]>((Func<int, UnitOfWork[]>) (_ => Enumerable.Range(0, OptionsCount).Select<int, UnitOfWork>((Func<int, UnitOfWork>) (__ => UnitOfWork.StartCreation())).ToArray<UnitOfWork>())).ToList<UnitOfWork[]>();
  }

  public static void SetupEventDrawInfo(
    EventDrawInfo eventDrawInfo,
    int Id,
    EventInfo eventInfo,
    int OptionsCount,
    string eventTitle,
    string eventDesc,
    Characters character = Characters.Gorbachev,
    string eventMessegeText = null,
    int image = 0)
  {
    eventDrawInfo.optionsCount = OptionsCount;
    if (eventInfo.eventType == EventType.Message)
      eventDrawInfo.eventNextButtonAltText = eventMessegeText;
    if (eventInfo.eventType == EventType.Dialog)
      eventDrawInfo.character = new Characters?(character);
    else
      eventDrawInfo.image = image == 0 ? Id : image;
    eventDrawInfo.eventTitle = eventTitle;
    eventDrawInfo.eventDesc = eventDesc;
    eventDrawInfo.optionsEnabled = new bool[OptionsCount];
    eventDrawInfo.optionsNames = new string[OptionsCount];
    eventDrawInfo.optionsNamesAlt = new string[OptionsCount];
    eventDrawInfo.optionsConditions = new string[OptionsCount];
  }

  public static bool CheckConditions(params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    return ((IEnumerable<Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter>) conditionFormatters).Where<Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter>((Func<Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter, bool>) (c => c.HasConditions)).All<Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter>((Func<Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter, bool>) (c => c.Finalize().Item1));
  }

  public static string GenerateConditions(params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    string[] array = ((IEnumerable<Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter>) conditionFormatters).Where<Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter>((Func<Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter, bool>) (c => c.HasConditions)).Select<Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter, string>((Func<Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter, string>) (c => c.Finalize().Item2)).ToArray<string>();
    return array.Length == 0 ? (string) null : string.Join("", array);
  }

  public static string GenerateOptionDescription(
    List<UnitOfWork[]> descriptionVariants,
    int optionIndex,
    UnitOfWork description,
    string specialDescriptionKey = "events77Adds",
    bool addConvertText = false)
  {
    StringBuilder stringBuilder = new StringBuilder();
    if (description.HasFormattedTexts)
    {
      if (addConvertText)
        stringBuilder.AppendLine(EventUtils.FormatColorText(description.NewFinalizeInColor()));
      else
        stringBuilder.AppendLine(description.NewFinalizeInColor());
    }
    for (int index = 0; index < descriptionVariants.Count; ++index)
    {
      if (descriptionVariants[index][optionIndex].HasFormattedTexts)
      {
        stringBuilder.AppendLine($"<color=blue>{LanguageManager.inst["events", $"{specialDescriptionKey}{index}"]}</color>");
        stringBuilder.AppendLine(descriptionVariants[index][optionIndex].NewFinalizeInColor());
      }
    }
    return !string.IsNullOrEmpty(stringBuilder.ToString()) ? $"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{stringBuilder}" : stringBuilder.ToString();
  }

  public static void UpdateCountryBoundaries(GameState gameState)
  {
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
  }

  public static string FormatColorText(string input)
  {
    string input1 = Regex.Replace(input, "(\\n|\\r\\n?)\\s*(<color=[^>]+>)", ", $2");
    if (input1.StartsWith(", "))
      input1 = input1.Substring(2);
    return Regex.Replace(input1, "</color>\\s*</color>", "</color>");
  }

  public static (Backend.Gamedesign.Utils.TextFormatter.TextFormatter once, Backend.Gamedesign.Utils.TextFormatter.TextFormatter everyMonth, Backend.Gamedesign.Utils.TextFormatter.TextFormatter disabled) CreateButtonEffectFormatters()
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter4 = textFormatter2;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter5 = textFormatter3;
    return (textFormatter1, textFormatter4, textFormatter5);
  }

  public static Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] CreateDecisionEffectFormatters(
    int count = 7)
  {
    return Enumerable.Range(0, count).Select<int, Backend.Gamedesign.Utils.TextFormatter.TextFormatter>((Func<int, Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (_ => Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation())).ToArray<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>();
  }

  public static (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) CreateButtonConditionFormatters()
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter3 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter4 = conditionsFormatter2;
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter5 = conditionsFormatter3;
    return (conditionsFormatter1, conditionsFormatter4, conditionsFormatter5);
  }

  public static string GenerateButtonDescription(
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter onceEffect,
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter everyMonthEffect = null,
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter disabledEffect = null,
    bool hasButtonActive = false)
  {
    StringBuilder sb = new StringBuilder();
    EventUtils.AppendEffectSection(sb, onceEffect);
    EventUtils.AppendEveryMonthEffectSection(sb, everyMonthEffect, hasButtonActive);
    EventUtils.AppendDisabledEffectSection(sb, disabledEffect);
    return sb.ToString();
  }

  private static void AppendEffectSection(StringBuilder sb, Backend.Gamedesign.Utils.TextFormatter.TextFormatter effect)
  {
    if ((effect != null ? (!effect.HasFormattedTexts ? 1 : 0) : 1) != 0)
      return;
    sb.AppendLine($"<color=blue>{LanguageManager.inst["buttons_names", "buttons_infl"]}</color>").Append(effect.NewFinalizeInColor());
  }

  private static void AppendEveryMonthEffectSection(
    StringBuilder sb,
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter effect,
    bool hasButtonActive = false)
  {
    if ((effect != null ? (!effect.HasFormattedTexts ? 1 : 0) : 1) != 0)
      return;
    if (hasButtonActive)
      sb.AppendLine($"\n<color=blue>{LanguageManager.inst["conditions", "Adds49"]}:</color>");
    else
      sb.AppendLine($"\n<color=blue>{LanguageManager.inst["buttons_names", "everyMonth"]}</color>");
    sb.Append(EventUtils.FormatColorText(effect.NewFinalizeInColor()));
  }

  private static void AppendDisabledEffectSection(StringBuilder sb, Backend.Gamedesign.Utils.TextFormatter.TextFormatter disabledEffect)
  {
    if ((disabledEffect != null ? (!disabledEffect.HasFormattedTexts ? 1 : 0) : 1) != 0)
      return;
    sb.Append($"\n<color=#FF0000>{LanguageManager.inst["modif_desc", "modifOff"]}</color> ").Append(disabledEffect.Finalize());
  }

  public static string GetButtonName(
    GameState gameState,
    int Id,
    Countries country,
    DiplomacyButtonType buttonType,
    bool? IsButtonActive = null,
    int additionalAttributes = -1,
    string unusialText = null,
    bool unusualName = false)
  {
    if (!IsButtonActive.HasValue)
    {
      Dictionary<Countries, DiplomacyButtonState> dictionary;
      IsButtonActive = new bool?(buttonType == DiplomacyButtonType.CheckButton && gameState.activeDiplomacyButtons.TryGetValue(Id, out dictionary) && dictionary.ContainsKey(country));
    }
    if (unusialText != null && !unusualName)
      return LanguageManager.inst["buttons_names", unusialText];
    if (unusualName)
      return unusialText;
    string str1;
    if (buttonType != DiplomacyButtonType.CheckButton)
      str1 = $"button{Id}";
    else if (additionalAttributes < 0)
    {
      // ISSUE: variable of a boxed type
      __Boxed<int> local1 = (ValueType) Id;
      bool? nullable = IsButtonActive;
      bool flag = true;
      // ISSUE: variable of a boxed type
      __Boxed<int> local2 = (ValueType) (nullable.GetValueOrDefault() == flag & nullable.HasValue ? 1 : 0);
      str1 = $"button{local1}var{local2}";
    }
    else
    {
      // ISSUE: variable of a boxed type
      __Boxed<int> local3 = (ValueType) Id;
      bool? nullable = IsButtonActive;
      bool flag = true;
      // ISSUE: variable of a boxed type
      __Boxed<int> local4 = (ValueType) (nullable.GetValueOrDefault() == flag & nullable.HasValue ? 1 : 0);
      // ISSUE: variable of a boxed type
      __Boxed<int> local5 = (ValueType) additionalAttributes;
      str1 = $"button{local3}var{local4}_{local5}";
    }
    string str2 = str1;
    return LanguageManager.inst["buttons_names", str2];
  }

  public static string GenerateDecisionEffects(
    GameState gameState,
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] effects,
    int modificator_number = 0,
    bool isActive = true,
    int days = 0,
    bool transit = false,
    int Id = 0)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter effect1 = effects[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter effect2 = effects[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter effect3 = effects[2];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter effect4 = effects[3];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter effect5 = effects[4];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter effect6 = effects[5];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter effect7 = effects[6];
    StringBuilder sb = new StringBuilder();
    if (transit)
    {
      EventUtils.AppendTransitDecisionDate(gameState, sb, Id, days);
      EventUtils.AppendNewModificatorEffects(sb, effect4);
      EventUtils.AppendDecisionNewModificatorsLevelEffects(sb, effect3);
      EventUtils.AppendDecisionEveryMonth(sb, effect2);
      EventUtils.AppendDecisionOnceEffectAfter(sb, effect6);
      EventUtils.AppendDecisionAttention(sb, effect7);
      EventUtils.AppendDecisionOnceEffect(sb, effect1);
    }
    else
    {
      EventUtils.AppendDecisionEveryMonth(sb, effect2);
      EventUtils.AppendNewModificatorEffects(sb, effect4);
      EventUtils.AppendDecisionModificatorsEffects(sb, effect3, modificator_number, isActive);
      EventUtils.AppendDecisionAttention(sb, effect7);
      EventUtils.AppendDecisionOnceEffect(sb, effect1);
    }
    return sb.ToString().Replace("#006400", "#00e600");
  }

  private static void AppendTransitDecisionDate(
    GameState gameState,
    StringBuilder sb,
    int Id,
    int days)
  {
    string shortDateString = (gameState.decisionTransitions.ContainsKey(Id) ? gameState.decisionTransitions[Id] : gameState.date.AddDays((double) days)).ToShortDateString();
    string format = LanguageManager.inst?["decision_desc", "decisionDays"];
    sb.AppendLine(string.Format(format, (object) shortDateString));
  }

  private static void AppendDecisionAttention(StringBuilder sb, Backend.Gamedesign.Utils.TextFormatter.TextFormatter disabledEffect)
  {
    if ((disabledEffect != null ? (!disabledEffect.HasFormattedTexts ? 1 : 0) : 1) != 0)
      return;
    sb.Append($"<color=red>{LanguageManager.inst["decision_desc", "decisionAttention"]}</color> ").AppendLine(disabledEffect.NewFinalizeInColor());
  }

  private static void AppendDecisionOnceEffectAfter(StringBuilder sb, Backend.Gamedesign.Utils.TextFormatter.TextFormatter disabledEffect)
  {
    if ((disabledEffect != null ? (!disabledEffect.HasFormattedTexts ? 1 : 0) : 1) != 0)
      return;
    sb.AppendLine(LanguageManager.inst["decision_desc", "decisionOnce2"]).AppendLine(disabledEffect.NewFinalizeInColor());
  }

  private static void AppendDecisionOnceEffect(StringBuilder sb, Backend.Gamedesign.Utils.TextFormatter.TextFormatter disabledEffect)
  {
    if ((disabledEffect != null ? (!disabledEffect.HasFormattedTexts ? 1 : 0) : 1) != 0)
      return;
    sb.AppendLine(LanguageManager.inst["decision_desc", "decisionOnce"]).Append(disabledEffect.NewFinalizeInColor());
  }

  private static void AppendDecisionEveryMonth(StringBuilder sb, Backend.Gamedesign.Utils.TextFormatter.TextFormatter disabledEffect)
  {
    if ((disabledEffect != null ? (!disabledEffect.HasFormattedTexts ? 1 : 0) : 1) != 0)
      return;
    sb.AppendLine(LanguageManager.inst["modif_desc", "modifEveryMonthByDesc"] ?? "").AppendLine(disabledEffect.NewFinalizeInColor());
  }

  private static void AppendDecisionModificatorsEffects(
    StringBuilder sb,
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter disabledEffect,
    int modificator_number,
    bool isActive = true)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    if ((disabledEffect != null ? (!disabledEffect.HasFormattedTexts ? 1 : 0) : 1) != 0)
      return;
    textFormatter.AddModificatorDecisionEffect(modificator_number, isActive);
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifEveryMonthByDesc"]);
    textFormatter.Append(disabledEffect);
    sb.AppendLine(textFormatter.NewFinalizeInColor());
  }

  private static void AppendDecisionNewModificatorsLevelEffects(
    StringBuilder sb,
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter disabledEffect)
  {
    if ((disabledEffect != null ? (!disabledEffect.HasFormattedTexts ? 1 : 0) : 1) != 0)
      return;
    sb.AppendLine(disabledEffect.NewFinalizeInColor());
  }

  private static void AppendNewModificatorEffects(StringBuilder sb, Backend.Gamedesign.Utils.TextFormatter.TextFormatter disabledEffect)
  {
    if ((disabledEffect != null ? (!disabledEffect.HasFormattedTexts ? 1 : 0) : 1) != 0)
      return;
    sb.AppendLine(disabledEffect.NewFinalizeInColor());
  }

  private static void AppendDecisionNewModificator(StringBuilder sb, Backend.Gamedesign.Utils.TextFormatter.TextFormatter disabledEffect)
  {
    if ((disabledEffect != null ? (!disabledEffect.HasFormattedTexts ? 1 : 0) : 1) != 0)
      return;
    sb.Append(disabledEffect.NewFinalizeInColor());
  }

  public static string FormatDecisionTitle(
    int Id,
    DecisionClass decisionClass = DecisionClass.Accepted,
    bool isActive = false,
    string customKey = null,
    params string[] additionalAttributes)
  {
    string empty = string.Empty;
    string str = decisionClass != DecisionClass.Activated ? customKey ?? $"decision{Id}" : customKey ?? $"decision{Id}var{(isActive ? 0 : 1)}";
    return string.Format(LanguageManager.inst["decision_names", str], (object[]) additionalAttributes);
  }

  public static string FormatDecisionDescription(
    int Id,
    string customKey = null,
    params string[] additionalAttributes)
  {
    string str = customKey ?? $"decision{Id}";
    return string.Format(LanguageManager.inst["decision_desc", str], (object[]) additionalAttributes);
  }

  public static void AddTypeOfGovernmentCondition(
    GameState gameState,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter condition,
    int politPower = 0)
  {
    AbstractDoctrine.DoctrineBranchType branch = gameState.doctrines[DoctrineType.TypeOfGovernment].branch;
    int number = gameState.doctrines[DoctrineType.TypeOfGovernment].number;
    switch (branch)
    {
      case AbstractDoctrine.DoctrineBranchType.Central:
        if (number != 0)
          return;
        break;
      case AbstractDoctrine.DoctrineBranchType.TopLeft:
        switch (number)
        {
          case 0:
            break;
          case 1:
            condition.AddCheckMinisterCondition(gameState, PoliticPosition.ForeignSecretary, true);
            Characters? politicPosition = gameState.politicPositions[PoliticPosition.ForeignSecretary];
            if (!politicPosition.HasValue)
              return;
            Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = condition;
            GameState gameState1 = gameState;
            politicPosition = gameState.politicPositions[PoliticPosition.ForeignSecretary];
            int character = (int) politicPosition.Value;
            conditionsFormatter.AddCharacterLoyalCondition(gameState1, (Characters) character, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
            return;
          case 2:
            if (politPower <= 0)
              return;
            condition.AddPoliticalPowerCondition(gameState, politPower, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
            return;
          default:
            return;
        }
        break;
      case AbstractDoctrine.DoctrineBranchType.Top:
        return;
      case AbstractDoctrine.DoctrineBranchType.TopRight:
        if (number != 0)
          return;
        break;
      case AbstractDoctrine.DoctrineBranchType.BottomLeft:
        switch (number)
        {
          case 0:
          case 1:
            condition.AddMinisterLoyaltyCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
            return;
          default:
            return;
        }
      case AbstractDoctrine.DoctrineBranchType.Bottom:
        return;
      case AbstractDoctrine.DoctrineBranchType.BottomRight:
        if (number != 0)
          return;
        break;
      default:
        return;
    }
    condition.AddPowerfulPoliticCondition(gameState, 50, 10, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  public static string ParseAndSortStrings(string input, bool needFormated = false)
  {
    HashSet<string> invertedColorKeys = new HashSet<string>()
    {
      LanguageManager.inst["statistic_values_names", "RadicalsPower"].ToLowerInvariant(),
      LanguageManager.inst["statistic_values_names", "LiberalizationLevel"].ToLowerInvariant(),
      LanguageManager.inst["statistic_values_names", "ForgeryLevel"].ToLowerInvariant(),
      LanguageManager.inst["statistic_values_names", "CorruptionLevel"].ToLowerInvariant(),
      LanguageManager.inst["conditions", "LiberalizationCountryAll"].ToLowerInvariant()
    };
    string[] strArray = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    Regex regex1 = new Regex("([+-]?\\d+(?:[\\.,]\\d+)?)(%| раза)?", RegexOptions.Compiled);
    Regex regex2 = new Regex("<color=(#[0-9a-fA-F]{6})>(.*?)</color>", RegexOptions.Compiled);
    Dictionary<string, (float, string, string)> source = new Dictionary<string, (float, string, string)>();
    List<string> collection1 = new List<string>();
    List<string> collection2 = new List<string>();
    List<string> collection3 = new List<string>();
    bool flag = false;
    foreach (string str1 in strArray)
    {
      string input1 = str1.Trim();
      if (!string.IsNullOrEmpty(input1))
      {
        if (flag)
        {
          collection3.Add(input1);
        }
        else
        {
          Match match1 = regex2.Match(input1);
          if (!match1.Success)
          {
            flag = true;
            collection3.Add(input1);
          }
          else
          {
            string lowerInvariant = match1.Groups[1].Value.ToLowerInvariant();
            string input2 = match1.Groups[2].Value.Trim();
            Match match2 = regex1.Match(input2);
            if (match2.Success)
            {
              float result;
              if (!float.TryParse(match2.Groups[1].Value.Replace(",", "."), NumberStyles.Float, (IFormatProvider) CultureInfo.InvariantCulture, out result))
                result = 0.0f;
              if ((double) Math.Abs(result) >= 9.999999747378752E-05)
              {
                Match match3 = new Regex("^(.*?)([:：]|$)", RegexOptions.Compiled).Match(input2);
                string key = match3.Success ? match3.Groups[1].Value.Trim().ToLowerInvariant() : input2.ToLowerInvariant();
                string str2 = Regex.Replace(input1, "<\\/?color=.*?>", "").Trim();
                if (source.ContainsKey(key))
                {
                  (float, string, string) valueTuple = source[key];
                  string str3 = Regex.Replace(valueTuple.Item3, "([+-]?\\d+[\\.,]\\d+)", (valueTuple.Item1 + result).ToString("+0.##;-0.##"));
                  source[key] = (valueTuple.Item1 + result, lowerInvariant, str3);
                }
                else
                  source[key] = (result, lowerInvariant, str2);
              }
            }
            else if (lowerInvariant == "#c71585")
              collection2.Add(input1);
            else
              collection1.Add(input1);
          }
        }
      }
    }
    List<string> values = new List<string>();
    foreach (KeyValuePair<string, (float, string, string)> keyValuePair in (IEnumerable<KeyValuePair<string, (float, string, string)>>) source.OrderBy<KeyValuePair<string, (float, string, string)>, int>((Func<KeyValuePair<string, (float, string, string)>, int>) (k => GetColorOrder(GetFinalColor(k.Key, k.Value.value, k.Value.originalColor)))).ThenByDescending<KeyValuePair<string, (float, string, string)>, float>((Func<KeyValuePair<string, (float, string, string)>, float>) (k => Math.Abs(k.Value.value))))
    {
      (float num, string originalColor, string str) = keyValuePair.Value;
      if ((double) Math.Abs(num) >= 9.999999747378752E-05)
      {
        string finalColor = GetFinalColor(keyValuePair.Key, num, originalColor);
        values.Add($"<color={finalColor}>{str}</color>");
      }
    }
    values.AddRange((IEnumerable<string>) collection2);
    values.AddRange((IEnumerable<string>) collection1);
    values.AddRange((IEnumerable<string>) collection3);
    return !needFormated ? string.Join("\n", (IEnumerable<string>) values) : EventUtils.FormatColorText(string.Join("\n", (IEnumerable<string>) values));

    static int GetColorOrder(string color)
    {
      int colorOrder;
      switch (color)
      {
        case "#006400":
          colorOrder = 0;
          break;
        case "#ff0000":
          colorOrder = 1;
          break;
        case "#c71585":
          colorOrder = 2;
          break;
        default:
          colorOrder = 3;
          break;
      }
      return colorOrder;
    }

    string GetFinalColor(string key, float value, string originalColor)
    {
      if (originalColor == "#c71585")
        return originalColor;
      int num = invertedColorKeys.Contains(key) ? 1 : 0;
      bool flag = (double) value > 0.0;
      return num != 0 ? (!flag ? "#006400" : "#ff0000") : (!flag ? "#ff0000" : "#006400");
    }
  }
}

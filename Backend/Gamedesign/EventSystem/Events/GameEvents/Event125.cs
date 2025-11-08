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

[Event(125)]
public class Event125 : AbstractEvent
{
  private readonly EventInfo _eventInfo = new EventInfo()
  {
    priority = 111,
    startDate = new DateTime(1990, 10, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private int[] _resultNumbers = Array.Empty<int>();
  private List<string> _additionalAttributes;
  private int lastVariant;

  public override EventInfo EventInfo => this._eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState);
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.lastVariant = gameState.activeModificators[93].level - 1;
    int OptionsCount = this.IfThisEventWasEverDone(gameState) ? 4 : 5;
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
    ModificatorState modificatorState;
    bool flag = gameState.activeModificators.TryGetValue(93, out modificatorState) && modificatorState.level == optionIndex + 1;
    List<HashSet<Factions>> factionsSetList = new List<HashSet<Factions>>()
    {
      new HashSet<Factions>()
      {
        Factions.NeoStalinist,
        Factions.Conservative,
        Factions.Moderate,
        Factions.Reformist
      },
      new HashSet<Factions>()
      {
        Factions.NeoTrotskyist,
        Factions.Reformist,
        Factions.LiberalDemocracy
      },
      new HashSet<Factions>()
      {
        Factions.SocialPatriot,
        Factions.NationalLiberal
      },
      new HashSet<Factions>()
      {
        Factions.NeoTrotskyist,
        Factions.Moderate,
        Factions.Reformist,
        Factions.LiberalDemocracy
      }
    };
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter3 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    eventDrawInfo.optionsNames[optionIndex] = EventUtils.FormatOptionName(this.Id, optionIndex, $"events{this.Id}Answer{(gameState.activeModificators[93].level != optionIndex + 1 ? optionIndex : 5)}", this._additionalAttributes.ToArray());
    if (!this.IfThisEventWasEverDone(gameState))
      description.AddDecisionAvailable(121, true);
    if (!flag && optionIndex != 4)
    {
      conditionsFormatter1.AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      description.AddPoliticalPower(-250f);
    }
    if (optionIndex < 4 && !flag)
    {
      conditionsFormatter2.HasFactionsDominateByList(gameState, factionsSetList[optionIndex], 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      conditionsFormatter2.GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true);
    }
    eventDrawInfo.optionsConditions[optionIndex] = EventUtils.GenerateConditions(conditionsFormatter1, conditionsFormatter2, conditionsFormatter3);
    eventDrawInfo.optionsEnabled[optionIndex] = (EventUtils.CheckConditions(conditionsFormatter1, conditionsFormatter2, conditionsFormatter3) ? 1 : 0) != 0;
    eventDrawInfo.optionsNamesAlt[optionIndex] = EventUtils.GenerateOptionDescription(descriptionVariants, optionIndex, description) + this.AddModifies93Effect(gameState, optionIndex);
    if (optionIndex < 4)
      description.AddChangeModifies(gameState, 93, optionIndex + 1);
    else
      descriptionVariants[this._resultNumbers[optionIndex]][optionIndex].AddChangeModifies(gameState, 93, this._resultNumbers[optionIndex] + 1);
    EventUtils.FinalizeDescription(descriptionVariants, optionIndex, description, this._resultNumbers);
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    EventUtils.ExecuteEventEffects(gameState, this.Id, choice);
    EventUtils.UpdateCountryBoundaries(gameState);
    if (choice == this.lastVariant)
      return EventUtils.FormatEventOutcome(gameState, this.Id, 5, this._resultNumbers, (string) null, (string) null, false, false, this._additionalAttributes.ToArray());
    return choice < 4 ? EventUtils.FormatEventOutcome(gameState, this.Id, choice, this._resultNumbers, (string) null, (string) null, false, false, this._additionalAttributes.ToArray()) : $"<align=center><b>{LanguageManager.inst["events", $"outcomeNEW{(this._resultNumbers[choice] == 3 ? 2 : this._resultNumbers[choice])}"]}</b></align>\n{EventUtils.FormatEventOutcome(gameState, this.Id, this._resultNumbers[choice], this._resultNumbers, (string) null, (string) null, false, false, this._additionalAttributes.ToArray())}";
  }

  private string AddModifies93Effect(GameState gameState, int choice)
  {
    if (choice == this.lastVariant)
      return (string) null;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    if (choice == 4)
    {
      textFormatter.AddText(LanguageManager.inst["events", "events77Adds0"], "blue");
      textFormatter.AddChangeModifies(gameState, 93, 1).AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue");
      textFormatter.AddRadicalsPower(0.2f, true).AddText(string.Format(LanguageManager.inst["modif_desc", "modif93var4" + (DoctrineUtils.IsOneParty(gameState) ? "OP" : "MP")], (object) HighCouncilUtils.GetCurrentFactionName(gameState, Factions.SocialPatriot), (object) HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NationalLiberal)) + ": -0.5", "#FF0000");
      textFormatter.AddText(LanguageManager.inst["events", "events77Adds1"], "blue");
      textFormatter.AddChangeModifies(gameState, 93, 2).AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue");
      textFormatter.AddTraitPoliticPower(1f, Traits.Chauvinist, true).AddAllSubjectPoliticLoyality(gameState, 0.4f, Countries.USSR, true, cou2: gameState.regionsStorage[Regions.MainRussia]).AddAllSubjectPoliticPower(gameState, 0.4f, Countries.USSR, true, cou2: gameState.regionsStorage[Regions.MainRussia]).AddUnityLevel(-1f, true).AddSubjectDipVector(gameState, Countries.USSR, -0.5f, change_name: true, cou2: gameState.regionsStorage[Regions.MainRussia]);
      textFormatter.AddText(LanguageManager.inst["events", "events77Adds2"], "blue");
      textFormatter.AddChangeModifies(gameState, 93, 4).AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue");
      textFormatter.AddRadicalsPower(-1f, true).AddLiberalizationLevel(1f, true).AddAllSubjectPoliticLoyality(gameState, 0.5f, Countries.USSR, true, cou2: gameState.regionsStorage[Regions.MainRussia]).AddText(LanguageManager.inst["modif_desc", "modif93var7"] + ": +1", "#C71585", true).AddText(string.Format(LanguageManager.inst["modif_desc", "modif93var8" + (DoctrineUtils.IsOneParty(gameState) ? "OP" : "MP")], (object) HighCouncilUtils.GetCurrentFactionName(gameState, Factions.SocialPatriot), (object) HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NationalLiberal)) + ": -2", "#FF0000", true);
      return textFormatter.Finalize();
    }
    textFormatter.AddChangeModifies(gameState, 93, 1 + choice).AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue");
    switch (choice)
    {
      case 0:
        textFormatter.AddRadicalsPower(0.2f).AddText(string.Format(LanguageManager.inst["modif_desc", "modif93var4" + (DoctrineUtils.IsOneParty(gameState) ? "OP" : "MP")], (object) HighCouncilUtils.GetCurrentFactionName(gameState, Factions.SocialPatriot), (object) HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NationalLiberal)) + ": -0.5", "#FF0000");
        break;
      case 1:
        textFormatter.AddUnityLevel(-1f).AddTraitPoliticPower(1f, Traits.Chauvinist).AddAllSubjectPoliticLoyality(gameState, 0.4f, Countries.USSR, cou2: gameState.regionsStorage[Regions.MainRussia]).AddAllSubjectPoliticPower(gameState, 0.4f, Countries.USSR, cou2: gameState.regionsStorage[Regions.MainRussia]).AddSubjectDipVector(gameState, Countries.USSR, -0.5f, change_name: true, cou2: gameState.regionsStorage[Regions.MainRussia]);
        break;
      case 2:
        textFormatter.AddUnityLevel(-1f).AddRadicalsPower(1f).AddAllSubjectPoliticLoyality(gameState, -1f, Countries.USSR, cou2: gameState.regionsStorage[Regions.MainRussia]).AddAllSubjectPoliticPower(gameState, -1f, Countries.USSR, cou2: gameState.regionsStorage[Regions.MainRussia]).AddSubjectDipVector(gameState, Countries.USSR, -1f, change_name: true, cou2: gameState.regionsStorage[Regions.MainRussia]).AddSubjectRels(gameState, Countries.USSR, -1f, change_name: true, cou2: gameState.regionsStorage[Regions.MainRussia]).AddDiplomacyVector(gameState, gameState.regionsStorage[Regions.MainRussia], 1f, change_name: true).AddCountryRelations(gameState, 1f, gameState.regionsStorage[Regions.MainRussia], change_name: true).AddText(LanguageManager.inst["modif_desc", "modif93var5"] + ": +1", "#006400").AddText(LanguageManager.inst["modif_desc", "modif93var6"] + ": +1", "#C71585");
        break;
      case 3:
        textFormatter.AddRadicalsPower(-1f).AddLiberalizationLevel(1f).AddAllSubjectPoliticLoyality(gameState, 0.5f, Countries.USSR, cou2: gameState.regionsStorage[Regions.MainRussia]).AddText(LanguageManager.inst["modif_desc", "modif93var7"] + ": +1", "#C71585").AddText(string.Format(LanguageManager.inst["modif_desc", "modif93var8" + (DoctrineUtils.IsOneParty(gameState) ? "OP" : "MP")], (object) HighCouncilUtils.GetCurrentFactionName(gameState, Factions.SocialPatriot), (object) HighCouncilUtils.GetCurrentFactionName(gameState, Factions.NationalLiberal)) + ": -2", "#FF0000");
        break;
    }
    return textFormatter.NewFinalizeInColor();
  }

  private int CalculateResultNumber(int choiceIndex, GameState gameState)
  {
    if (choiceIndex != 4)
      return 0;
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    int num1 = republicsOfPlayerKeys.Count<Countries>();
    int num2 = 0;
    int num3 = 0;
    foreach (Countries key in republicsOfPlayerKeys)
    {
      Country country = gameState.countries[key];
      if (country.leaderType == Country.LeaderType.Separatist || (double) country.RelationshipWithPlayer < 25.0 || (double) country.ForeignPolicyVector < 30.0)
        ++num2;
      else if (country.leaderType == Country.LeaderType.Loyal || (double) country.RelationshipWithPlayer > 90.0 || (double) country.ForeignPolicyVector > 90.0)
        ++num3;
    }
    return num3 <= num1 ? (num2 <= num1 ? 3 : 1) : 0;
  }
}

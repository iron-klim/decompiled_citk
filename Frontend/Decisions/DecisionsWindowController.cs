using Backend.Gamedesign;
using Backend.Gamedesign.DecisionsSystem;
using Backend.Gamedesign.DecisionsSystem.Utils;
using Backend.Gamedesign.ModifsSystem;
using Backend.Gamedesign.ModifsSystem.Utils;
using Backend.Gamedesign.PseudoModifsSystem;
using Backend.Gamedesign.PseudoModifsSystem.Utils;
using Backend.Managers;
using Frontend.Modificators;
using Frontend.Tutorial;
using Frontend.UI;
using Frontend.UpPanel;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Decisions;

public class DecisionsWindowController : MonoBehaviour
{
  [SerializeField]
  private TutorialController tutorialController;
  [SerializeField]
  private Scrollbar decisionsBar;
  [SerializeField]
  private Scrollbar modifsBar;
  [SerializeField]
  private Scrollbar pseudoModifsBar;
  [SerializeField]
  private UpPanelController upPanelController;
  [SerializeField]
  private TextMeshProUGUI title;
  [SerializeField]
  private GameObject decisionsPanel;
  [SerializeField]
  private GameObject modifsPanel;
  [SerializeField]
  private GameObject pseudoModifsPanel;
  [SerializeField]
  private Sprite[] decisionsIcon;
  [SerializeField]
  private Sprite[] modifsIcon;
  [SerializeField]
  private ButtonsGroup buttonsGroup;
  [SerializeField]
  private TextMeshProUGUI decisionsFilterText;
  private int currentDecisionsFilterType = 4;
  private static DecisionsWindowController.DisplayedGroup displayedGroup = DecisionsWindowController.DisplayedGroup.AcceptedDecisions;
  public List<GameObject> decisionsEntities = new List<GameObject>();
  private List<DecisionDrawInfo> decisionDrawInfos = new List<DecisionDrawInfo>();
  public List<ModificatorEntity> modifsEntities = new List<ModificatorEntity>();
  private List<ModifDrawInfo> modifsDrawInfos = new List<ModifDrawInfo>();
  public List<GameObject> pseudoModifEntities = new List<GameObject>();
  private static int? associatedModificatorId = new int?();
  private static int? selectedModificatorId = new int?();
  private static (ScienceTree scienceTree, int technologyId)? associatedTechnology = new (ScienceTree, int)?();
  private static HashSet<int> openedDecisions = new HashSet<int>();

  public static void SetAdditionalFiltering(
    int? associatedModificatorIdForDecisions,
    (ScienceTree scienceTree, int technologyId)? technology,
    int? selectedModificatorIdForModificators)
  {
    if (selectedModificatorIdForModificators.HasValue)
    {
      DecisionsWindowController.selectedModificatorId = selectedModificatorIdForModificators;
      DecisionsWindowController.associatedModificatorId = new int?();
      DecisionsWindowController.associatedTechnology = new (ScienceTree, int)?();
      DecisionsWindowController.displayedGroup = DecisionsWindowController.DisplayedGroup.FilteredModifs;
    }
    else
    {
      DecisionsWindowController.selectedModificatorId = new int?();
      DecisionsWindowController.associatedModificatorId = associatedModificatorIdForDecisions;
      DecisionsWindowController.associatedTechnology = technology;
      DecisionsWindowController.displayedGroup = DecisionsWindowController.DisplayedGroup.FilteredDecisions;
    }
  }

  private void Start() => this.Repaint();

  public void ChangeDecisionsFilter(int delta)
  {
    int num = this.currentDecisionsFilterType + delta;
    if (num < 0)
      num = 4;
    else if (num > 4)
      num = 0;
    this.currentDecisionsFilterType = num;
    this.Repaint();
  }

  public void FilterModificators(int id)
  {
    DecisionsWindowController.SetAdditionalFiltering(new int?(), new (ScienceTree, int)?(), new int?(id));
    this.Repaint();
  }

  public void OnModificatorClick(int id)
  {
    DecisionsWindowController.SetAdditionalFiltering(new int?(id), new (ScienceTree, int)?(), new int?());
    this.Repaint();
  }

  private void PopulatePseudoModifsEntities(int length)
  {
    if (this.pseudoModifEntities.Count > length)
      return;
    for (int count = this.pseudoModifEntities.Count; count < length; ++count)
      this.pseudoModifEntities.Add(UnityEngine.Object.Instantiate<GameObject>(this.pseudoModifEntities[0], Vector3.zero, Quaternion.identity, this.pseudoModifEntities[0].transform.parent));
  }

  private void PopulateDecisionsEntities(int length)
  {
    if (this.decisionsEntities.Count > length)
      return;
    for (int count = this.decisionsEntities.Count; count < length; ++count)
    {
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.decisionsEntities[0].gameObject, Vector3.zero, Quaternion.identity, this.decisionsEntities[0].transform.parent);
      gameObject.transform.GetChild(0).GetComponent<DecisionsEntity>().number = count;
      gameObject.transform.GetChild(1).GetComponent<DecisionsEntity>().number = count;
      this.decisionsEntities.Add(gameObject);
    }
  }

  private void PopulateModifsEntities(int length)
  {
    if (this.modifsEntities.Count > length)
      return;
    for (int count = this.modifsEntities.Count; count < length; ++count)
      this.modifsEntities.Add(UnityEngine.Object.Instantiate<GameObject>(this.modifsEntities[0].gameObject, Vector3.zero, Quaternion.identity, this.modifsEntities[0].transform.parent).GetComponent<ModificatorEntity>());
  }

  private void Repaint(bool resetScroll = true)
  {
    if (DecisionsWindowController.displayedGroup == DecisionsWindowController.DisplayedGroup.FilteredDecisions && !DecisionsWindowController.associatedModificatorId.HasValue && !DecisionsWindowController.associatedTechnology.HasValue)
      DecisionsWindowController.displayedGroup = DecisionsWindowController.DisplayedGroup.AcceptedDecisions;
    if (DecisionsWindowController.displayedGroup == DecisionsWindowController.DisplayedGroup.FilteredModifs && !DecisionsWindowController.selectedModificatorId.HasValue)
      DecisionsWindowController.displayedGroup = DecisionsWindowController.DisplayedGroup.DiplomaticModifs;
    this.buttonsGroup.ChangeSelectedButtonNoUpdate((int) DecisionsWindowController.displayedGroup);
    if (DecisionsWindowController.displayedGroup <= DecisionsWindowController.DisplayedGroup.ComputerDecisions)
    {
      this.decisionsPanel.SetActive(true);
      this.modifsPanel.SetActive(false);
      this.pseudoModifsPanel.SetActive(false);
      this.RepaintDecisions(resetScroll);
    }
    else if (DecisionsWindowController.displayedGroup < DecisionsWindowController.DisplayedGroup.PseudoModifs || DecisionsWindowController.displayedGroup == DecisionsWindowController.DisplayedGroup.FilteredModifs)
    {
      this.decisionsPanel.SetActive(false);
      this.modifsPanel.SetActive(true);
      this.pseudoModifsPanel.SetActive(false);
      this.RepaintModifs(resetScroll);
    }
    else
    {
      this.decisionsPanel.SetActive(false);
      this.modifsPanel.SetActive(false);
      this.pseudoModifsPanel.SetActive(true);
      this.RepaintPseudoModifs(resetScroll);
    }
    this.tutorialController.ChangeContext(new Dictionary<string, string>()
    {
      {
        "decisionsGroup",
        ((int) DecisionsWindowController.displayedGroup).ToString()
      }
    });
    this.upPanelController.Repaint();
  }

  private bool IsInTransition(DecisionDrawInfo info)
  {
    GameState gameState = GameStateManager.inst.GameState;
    return gameState.decisionTransitions.ContainsKey(info.Id) && gameState.decisionTransitions[info.Id] > gameState.date;
  }

  private bool FilterDecision(DecisionDrawInfo info)
  {
    bool flag1 = GameStateManager.inst.GameState.acceptedDecisions.Contains(info.Id);
    bool flag2 = this.IsInTransition(info);
    if (DecisionsWindowController.displayedGroup == DecisionsWindowController.DisplayedGroup.AcceptedDecisions)
      return flag1 | flag2;
    return !flag1 && info.decisionType == (DecisionType) (DecisionsWindowController.displayedGroup - 1);
  }

  private void RepaintDecisions(bool resetScroll)
  {
    this.title.text = LanguageManager.inst["decisions_window", "decisions"];
    GameState gameState = GameStateManager.inst.GameState;
    if (this.currentDecisionsFilterType == 4)
      this.decisionsFilterText.text = LanguageManager.inst["decisions_window", "All"];
    else
      this.decisionsFilterText.text = LanguageManager.inst["decisions_window", ((DecisionClass) this.currentDecisionsFilterType).ToString()];
    if (DecisionsWindowController.displayedGroup != DecisionsWindowController.DisplayedGroup.FilteredDecisions)
    {
      DecisionsManager.inst.GetDecisionsForCountry(gameState, this.decisionDrawInfos);
      this.decisionDrawInfos = this.decisionDrawInfos.Where<DecisionDrawInfo>((Func<DecisionDrawInfo, bool>) (dec => this.FilterDecision(dec))).ToList<DecisionDrawInfo>();
    }
    else
      DecisionsManager.inst.GetDecisionsForCountry(gameState, this.decisionDrawInfos, DecisionsWindowController.associatedModificatorId, DecisionsWindowController.associatedTechnology);
    if (this.currentDecisionsFilterType != 4)
    {
      DecisionClass decisionClass = (DecisionClass) this.currentDecisionsFilterType;
      this.decisionDrawInfos = this.decisionDrawInfos.Where<DecisionDrawInfo>((Func<DecisionDrawInfo, bool>) (dec => DecisionsManager.inst.GetDecisionClass(dec.Id) == decisionClass)).ToList<DecisionDrawInfo>();
    }
    this.decisionDrawInfos = this.decisionDrawInfos.OrderByDescending<DecisionDrawInfo, bool>((Func<DecisionDrawInfo, bool>) (x => this.IsInTransition(x))).ToList<DecisionDrawInfo>();
    this.PopulateDecisionsEntities(this.decisionDrawInfos.Count);
    for (int index = 0; index < this.decisionsEntities.Count; ++index)
    {
      if (index < this.decisionDrawInfos.Count)
      {
        this.decisionsEntities[index].SetActive(true);
        DecisionDrawInfo decisionDrawInfo = this.decisionDrawInfos[index];
        bool alreadyAccepted = gameState.acceptedDecisions.Contains(decisionDrawInfo.Id);
        bool conditionsMet = decisionDrawInfo.conditionsMet;
        (ScienceTree, int)? associatedTechnology = DecisionsManager.inst.GetAssociatedTechnology(decisionDrawInfo.Id);
        int? associatedModifId = DecisionsManager.inst.GetAssociatedModificatorId(decisionDrawInfo.Id);
        if (associatedModifId.HasValue && !gameState.activeModificators.ContainsKey(associatedModifId.Value))
          associatedModifId = new int?();
        DecisionClass decisionClass = DecisionsManager.inst.GetDecisionClass(decisionDrawInfo.Id);
        bool isAltButtonName = false;
        if (decisionClass == DecisionClass.Activated && gameState.activeDecisions.ContainsKey(decisionDrawInfo.Id) && gameState.activeDecisions[decisionDrawInfo.Id].enabled)
          isAltButtonName = true;
        bool isChecked = gameState.subscribedDecisions.Contains(decisionDrawInfo.Id);
        bool supportTransition = DecisionsManager.inst.SupportsTransition(decisionDrawInfo.Id);
        bool inTransition = supportTransition && gameState.decisionTransitions.ContainsKey(decisionDrawInfo.Id);
        DecisionsEntity component;
        if (DecisionsWindowController.openedDecisions.Contains(decisionDrawInfo.Id))
        {
          component = this.decisionsEntities[index].transform.GetChild(0).GetComponent<DecisionsEntity>();
          this.decisionsEntities[index].transform.GetChild(0).gameObject.SetActive(true);
          this.decisionsEntities[index].transform.GetChild(1).gameObject.SetActive(false);
        }
        else
        {
          component = this.decisionsEntities[index].transform.GetChild(1).GetComponent<DecisionsEntity>();
          this.decisionsEntities[index].transform.GetChild(0).gameObject.SetActive(false);
          this.decisionsEntities[index].transform.GetChild(1).gameObject.SetActive(true);
        }
        DateTime? acceptDate = new DateTime?();
        if (supportTransition)
          acceptDate = !inTransition ? new DateTime?(gameState.date.AddDays((double) DecisionsManager.inst.GetTransitionDurationDays(decisionDrawInfo.Id))) : new DateTime?(gameState.decisionTransitions[decisionDrawInfo.Id]);
        component.Repaint(decisionClass, isChecked, isAltButtonName, decisionDrawInfo.title, decisionDrawInfo.description, decisionDrawInfo.result, this.decisionsIcon[decisionDrawInfo.Id], conditionsMet, alreadyAccepted, associatedTechnology, associatedModifId, inTransition, supportTransition, acceptDate);
      }
      else
        this.decisionsEntities[index].SetActive(false);
    }
    if (!resetScroll)
      return;
    this.decisionsBar.value = 1f;
  }

  private void RepaintModifs(bool resetScroll)
  {
    this.title.text = LanguageManager.inst["decisions_window", "modifs"];
    ModifsManager.inst.GetModificators(GameStateManager.inst.GameState, this.modifsDrawInfos);
    this.PopulateModifsEntities(this.modifsDrawInfos.Count);
    for (int index = 0; index < this.modifsEntities.Count; ++index)
    {
      if (index < this.modifsDrawInfos.Count)
      {
        ModifDrawInfo modifsDrawInfo = this.modifsDrawInfos[index];
        string modifiesEndDate = ModifsUtils.GetModifiesEndDate(GameStateManager.inst.GameState.activeModificators[modifsDrawInfo.Id]);
        ModificatorType modificatorType = (ModificatorType) (DecisionsWindowController.displayedGroup - 9);
        bool onModifButtonCanBePressed = DecisionsManager.inst.AreThereAssociatedDecisions(modifsDrawInfo.Id);
        bool isActive = DecisionsWindowController.displayedGroup == DecisionsWindowController.DisplayedGroup.FilteredModifs ? modifsDrawInfo.Id == DecisionsWindowController.selectedModificatorId.Value : modifsDrawInfo.modificatorType == modificatorType;
        this.modifsEntities[index].Repaint(isActive, modifsDrawInfo.title, modifsDrawInfo.descriptionOfEffectsFromModif, string.IsNullOrEmpty(modifiesEndDate) ? modifsDrawInfo.descriptionOfEffectsOnModif : $"{modifsDrawInfo.descriptionOfEffectsOnModif}\n{modifiesEndDate}", this.modifsIcon[modifsDrawInfo.Id], onModifButtonCanBePressed, modifsDrawInfo.Id);
      }
      else
        this.modifsEntities[index].Repaint(false, string.Empty, string.Empty, string.Empty, (Sprite) null, false, -1);
    }
    if (!resetScroll)
      return;
    this.modifsBar.value = 1f;
  }

  private void RepaintPseudoModifs(bool resetScroll)
  {
    GameState gameState1 = GameStateManager.inst.GameState;
    GameRules gameRules1 = GameStateManager.inst.GameRules;
    this.title.text = LanguageManager.inst["decisions_window", "pseudo_modifiers"];
    List<KeyValuePair<int, DateTime>> list = gameState1.activePseudoModificators.ToList<KeyValuePair<int, DateTime>>();
    this.PopulatePseudoModifsEntities(list.Count);
    for (int index = 0; index < this.pseudoModifEntities.Count; ++index)
    {
      if (index < list.Count)
      {
        PseudoModifsManager inst = PseudoModifsManager.inst;
        KeyValuePair<int, DateTime> keyValuePair = list[index];
        int key = keyValuePair.Key;
        GameState gameState2 = gameState1;
        GameRules gameRules2 = gameRules1;
        PseudoModifDrawInfo pseudoModifDrawInfo = inst.GetPseudoModifDrawInfo(key, gameState2, gameRules2);
        keyValuePair = list[index];
        DateTime dateTime = keyValuePair.Value;
        GameObject pseudoModifEntity = this.pseudoModifEntities[index];
        pseudoModifEntity.SetActive(true);
        TextMeshProUGUI component1 = pseudoModifEntity.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI component2 = pseudoModifEntity.transform.GetChild(1).GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>();
        component1.text = pseudoModifDrawInfo.title;
        string description = pseudoModifDrawInfo.description;
        component2.text = description;
      }
      else
        this.pseudoModifEntities[index].SetActive(false);
    }
    if (!resetScroll)
      return;
    this.pseudoModifsBar.value = 1f;
  }

  public void MouseExitModif(int number) => PopUpWindowManager.inst.Hide((MonoBehaviour) this);

  public void CheckDecision(int number)
  {
    GameState gameState = GameStateManager.inst.GameState;
    int id = this.decisionDrawInfos[number].Id;
    if (gameState.subscribedDecisions.Contains(id))
      gameState.subscribedDecisions.Remove(id);
    else
      gameState.subscribedDecisions.Add(id);
    this.Repaint();
  }

  public void ChangeDecisionCollapseState(int number)
  {
    if (DecisionsWindowController.openedDecisions.Contains(this.decisionDrawInfos[number].Id))
      DecisionsWindowController.openedDecisions.Remove(this.decisionDrawInfos[number].Id);
    else
      DecisionsWindowController.openedDecisions.Add(this.decisionDrawInfos[number].Id);
    this.Repaint(false);
  }

  public void CollapseAllDecisions()
  {
    DecisionsWindowController.openedDecisions.Clear();
    this.Repaint(false);
  }

  public void OpenAllDecisions()
  {
    DecisionsWindowController.openedDecisions.Clear();
    foreach (int num in DecisionsManager.inst.GetDecisionsIdsForCountry(GameStateManager.inst.GameState))
      DecisionsWindowController.openedDecisions.Add(num);
    this.Repaint(false);
  }

  public void MouseEnterDecision(int number)
  {
    PopUpWindowManager.inst.Show(this.decisionDrawInfos[number].conditions, this.decisionDrawInfos[number].title, (MonoBehaviour) this);
  }

  public void MouseExitDecision(int number) => PopUpWindowManager.inst.Hide((MonoBehaviour) this);

  public void PressDecision(int number)
  {
    DecisionsManager.inst.DoButton(GameStateManager.inst.GameState, this.decisionDrawInfos[number].Id);
    PopUpWindowManager.inst.Hide((MonoBehaviour) this);
    this.Repaint();
  }

  public void ChangeDisplayedGroup(int number)
  {
    DecisionsWindowController.associatedModificatorId = new int?();
    DecisionsWindowController.selectedModificatorId = new int?();
    DecisionsWindowController.associatedTechnology = new (ScienceTree, int)?();
    DecisionsWindowController.displayedGroup = (DecisionsWindowController.DisplayedGroup) number;
    this.Repaint();
  }

  private void OnDestroy()
  {
    DecisionsWindowController.associatedModificatorId = new int?();
    DecisionsWindowController.selectedModificatorId = new int?();
    DecisionsWindowController.associatedTechnology = new (ScienceTree, int)?();
  }

  private enum DisplayedGroup
  {
    FilteredDecisions = -1, // 0xFFFFFFFF
    AcceptedDecisions = 0,
    DiplomaticDecisions = 1,
    PoliticDecisions = 2,
    EconomicDecisions = 3,
    ArmyDecisions = 4,
    PartyDecisions = 5,
    FoodDecisions = 6,
    SpaceDecisions = 7,
    ComputerDecisions = 8,
    DiplomaticModifs = 9,
    PoliticalModifs = 10, // 0x0000000A
    EconomicModifs = 11, // 0x0000000B
    PartyModifs = 12, // 0x0000000C
    OtherMofifs = 13, // 0x0000000D
    PseudoModifs = 14, // 0x0000000E
    FilteredModifs = 15, // 0x0000000F
  }
}

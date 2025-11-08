using Backend.Gamedesign;
using Backend.Gamedesign.DecisionsSystem.Utils;
using Backend.Gamedesign.TechnologiesSystem;
using Backend.Gamedesign.TechnologiesSystem.Technologies;
using Backend.Gamedesign.TechnologiesSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.Decisions;
using Frontend.SceneLoadManagement;
using Frontend.Tutorial;
using Frontend.UI;
using Frontend.UpPanel;
using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Science;

public class ScieneLocalWindowController : MonoBehaviour
{
  [SerializeField]
  private ButtonsGroup treesGroup;
  [SerializeField]
  private TutorialController tutorialController;
  [SerializeField]
  private UpPanelController upPanelController;
  [SerializeField]
  private SimplePopUpShowerWithUpdate researchButtonPopup;
  [SerializeField]
  private GameObject oneLinePanel;
  [SerializeField]
  private GameObject twoLinesPanel;
  [SerializeField]
  private GameObject mutualExclusionIconActive;
  [SerializeField]
  private GameObject mutualExclusionIconNotActive;
  [SerializeField]
  private GameObject oneByOneIconActive;
  [SerializeField]
  private GameObject oneByOneIconNotActive;
  [SerializeField]
  private GameObject discountIconActive;
  [SerializeField]
  private GameObject discountIconNotActive;
  [SerializeField]
  private ScienceEntityController[] oneLineEntities;
  [SerializeField]
  private ScienceEntityController[] twoLineEntities;
  [SerializeField]
  private Sprite[] scienceIcons;
  [SerializeField]
  private GameObject rightPanel;
  [SerializeField]
  private Image currentIcon;
  [SerializeField]
  private Button researchButton;
  [SerializeField]
  private Button cancelButton;
  [SerializeField]
  private TextMeshProUGUI buttonText;
  [SerializeField]
  private TextMeshProUGUI headerText;
  [SerializeField]
  private TextMeshProUGUI descriptionText;
  [SerializeField]
  private TextMeshProUGUI impactText;
  [SerializeField]
  private TextMeshProUGUI[] costTexts;
  [SerializeField]
  private TextMeshProUGUI politicalPowerCostText;
  [SerializeField]
  public List<GameObject> scienceQueueObjects;
  [SerializeField]
  private GameObject openDecisionsButton;
  [SerializeField]
  private Scrollbar scienceDescriptionScrollbar;
  [SerializeField]
  private Scrollbar scienceEffectsScrollbar;
  private static int selectedGroup = 0;
  private static int selectedScience = -1;

  private bool IsShiftPressed => Keyboard.current.shiftKey.isPressed;

  public static void SetSelectedTechnology(ScienceTree scienceTree, int scienceNumber)
  {
    ScieneLocalWindowController.selectedGroup = (int) scienceTree;
    ScieneLocalWindowController.selectedScience = scienceNumber;
  }

  public void OnOpenDecisionsButtonPressed()
  {
    DecisionsWindowController.SetAdditionalFiltering(new int?(), new (ScienceTree, int)?(((ScienceTree) ScieneLocalWindowController.selectedGroup, ScieneLocalWindowController.selectedScience)), new int?());
    SceneLoadManager.inst.LoadScene(12, displayAnimation: false);
  }

  private void Start()
  {
    this.treesGroup.ChangeSelectedButtonNoUpdate(ScieneLocalWindowController.selectedGroup);
    this.Repaint();
  }

  private void Repaint()
  {
    this.RepaintLines();
    this.RepaintRightPanel();
    this.RepaintScienceQueue();
    this.tutorialController.ChangeContext(new Dictionary<string, string>()
    {
      ["selectedGroup"] = ScieneLocalWindowController.selectedGroup.ToString(),
      ["selectedScience"] = ScieneLocalWindowController.selectedScience.ToString()
    });
    this.upPanelController.Repaint();
  }

  public void OnQueueEntityClicked(int queuePosition)
  {
    (ScienceTree tree, int idInTree) technology = GameStateManager.inst.GameState.technologyQueue[queuePosition];
    ScieneLocalWindowController.selectedGroup = (int) technology.tree;
    ScieneLocalWindowController.selectedScience = technology.idInTree;
    this.Repaint();
  }

  public bool CanChangeQueuePosition(int oldIndex, int newIndex)
  {
    if (oldIndex == newIndex)
      return true;
    GameState gameState = GameStateManager.inst.GameState;
    (ScienceTree tree, int idInTree) technology = gameState.technologyQueue[oldIndex];
    return ResearchUtils.CanTechBePlacedAt(gameState, technology.tree, technology.idInTree, newIndex);
  }

  public void ChangeQueuePosition(int oldIndex, int newIndex)
  {
    if (oldIndex == newIndex)
      return;
    GameState gameState = GameStateManager.inst.GameState;
    (ScienceTree tree, int idInTree) technology = gameState.technologyQueue[oldIndex];
    ResearchUtils.MoveResearchTo(gameState, technology.tree, technology.idInTree, newIndex);
    this.Repaint();
  }

  private void RepaintScienceQueue()
  {
    GameState gameState = GameStateManager.inst.GameState;
    List<(ScienceTree tree, int idInTree)> technologyQueue = gameState.technologyQueue;
    Frontend.Utils.Utils.PopulateList(this.scienceQueueObjects, technologyQueue.Count);
    int num;
    for (num = 0; num < technologyQueue.Count; ++num)
    {
      GameObject scienceQueueObject = this.scienceQueueObjects[num];
      scienceQueueObject.SetActive(true);
      scienceQueueObject.transform.SetSiblingIndex(num);
      (ScienceTree tree, int idInTree) entry = technologyQueue[num];
      AbstractTechnology technology = TechnologiesManager.inst.GetTechnology(entry.tree);
      int id = entry.idInTree;
      SimplePopUpShowerWithUpdate component1 = scienceQueueObject.GetComponent<SimplePopUpShowerWithUpdate>();
      scienceQueueObject.GetComponent<ScienceQueueEntity>().SetQueuePosition(num);
      scienceQueueObject.GetComponent<ScienceQueueEntity>().Show();
      Image component2 = scienceQueueObject.transform.GetChild(0).GetComponent<Image>();
      TextMeshProUGUI component3 = scienceQueueObject.transform.GetChild(1).GetComponent<TextMeshProUGUI>();
      Button component4 = scienceQueueObject.transform.GetChild(2).GetComponent<Button>();
      Button component5 = scienceQueueObject.transform.GetChild(4).GetComponent<Button>();
      Button component6 = scienceQueueObject.transform.GetChild(5).GetComponent<Button>();
      Slider component7 = scienceQueueObject.transform.GetChild(6).GetComponent<Slider>();
      component2.sprite = this.scienceIcons[technology.SubTechnologiesIds[id]];
      component3.text = LanguageManager.inst["science_names", $"tech{technology.SubTechnologiesIds[id]}"];
      bool flag1 = technology.CheckIfTechCanBeCanceled(id, gameState);
      component4.gameObject.SetActive(flag1);
      component4.onClick.RemoveAllListeners();
      component4.onClick.AddListener((UnityAction) (() =>
      {
        this.CancelResearch(entry.tree, id);
        this.Repaint();
      }));
      component1.ChangeText(ConstructCostString(entry.tree, id), string.Empty);
      bool flag2 = ResearchUtils.CanTechBeMovedUp(gameState, entry.tree, id);
      bool flag3 = ResearchUtils.CanTechBeMovedDown(gameState, entry.tree, id);
      component5.gameObject.SetActive(flag2);
      component6.gameObject.SetActive(flag3);
      component5.onClick.RemoveAllListeners();
      component5.onClick.AddListener((UnityAction) (() => this.MoveResearchUp(entry.tree, id)));
      component6.onClick.RemoveAllListeners();
      component6.onClick.AddListener((UnityAction) (() => this.MoveResearchDown(entry.tree, id)));
      double progressNormalized = (double) ScieneLocalWindowController.GetResearchProgressNormalized(entry.tree, id);
      component7.normalizedValue = (float) progressNormalized;
    }
    for (; num < this.scienceQueueObjects.Count; ++num)
      this.scienceQueueObjects[num].SetActive(false);

    static string ConstructCostString(ScienceTree tree, int idInTree)
    {
      GameState gameState = GameStateManager.inst.GameState;
      AbstractTechnology technology1 = TechnologiesManager.inst.GetTechnology(tree);
      TechnologyStatus[] technology2 = gameState.technologies[tree];
      StringBuilder stringBuilder = new StringBuilder();
      stringBuilder.Append("<sprite index=77> ");
      stringBuilder.AppendLine($"{technology2[idInTree].investedCost.militaryPoints}/{technology1.GetTechnologyCostWithEffects(idInTree, gameState).militaryPoints} ");
      stringBuilder.Append("<sprite index=80> ");
      stringBuilder.AppendLine($"{technology2[idInTree].investedCost.cyberneticPoints}/{technology1.GetTechnologyCostWithEffects(idInTree, gameState).cyberneticPoints} ");
      stringBuilder.Append("<sprite index=78> ");
      stringBuilder.AppendLine($"{technology2[idInTree].investedCost.physicPoints}/{technology1.GetTechnologyCostWithEffects(idInTree, gameState).physicPoints} ");
      stringBuilder.Append("<sprite index=79> ");
      stringBuilder.AppendLine($"{technology2[idInTree].investedCost.civilPoints}/{technology1.GetTechnologyCostWithEffects(idInTree, gameState).civilPoints} ");
      return stringBuilder.ToString();
    }
  }

  private static float GetResearchProgressNormalized(ScienceTree tree, int idInTree)
  {
    GameState gameState1 = GameStateManager.inst.GameState;
    AbstractTechnology technology = TechnologiesManager.inst.GetTechnology(tree);
    TechnologyStatus technologyStatus = gameState1.technologies[tree][idInTree];
    int number = idInTree;
    GameState gameState2 = gameState1;
    ScienceCost technologyCostWithEffects = technology.GetTechnologyCostWithEffects(number, gameState2);
    return (float) (technologyStatus.investedCost.civilPoints + technologyStatus.investedCost.cyberneticPoints + technologyStatus.investedCost.militaryPoints + technologyStatus.investedCost.physicPoints) / (float) (technologyCostWithEffects.civilPoints + technologyCostWithEffects.cyberneticPoints + technologyCostWithEffects.militaryPoints + technologyCostWithEffects.physicPoints);
  }

  private void RepaintLines()
  {
    GameState gameState = GameStateManager.inst.GameState;
    if (ScieneLocalWindowController.selectedGroup == -1)
    {
      this.oneLinePanel.SetActive(false);
      this.twoLinesPanel.SetActive(false);
    }
    else
    {
      AbstractTechnology technology = TechnologiesManager.inst.GetTechnology(ScieneLocalWindowController.selectedGroup);
      TechnologyStatus[] technology1 = gameState.technologies[(ScienceTree) ScieneLocalWindowController.selectedGroup];
      ScienceEntityController[] entityControllerArray = technology.TreeType == TechnologyTreeType.OneLine ? this.oneLineEntities : this.twoLineEntities;
      this.oneLinePanel.SetActive(technology.TreeType == TechnologyTreeType.OneLine);
      this.twoLinesPanel.SetActive(technology.TreeType != 0);
      this.mutualExclusionIconActive.SetActive(false);
      this.mutualExclusionIconNotActive.SetActive(false);
      this.oneByOneIconActive.SetActive(false);
      this.oneByOneIconNotActive.SetActive(false);
      this.discountIconActive.SetActive(false);
      this.discountIconNotActive.SetActive(false);
      if (technology.TreeType == TechnologyTreeType.TwoLinesOneByOne)
      {
        bool flag = technology.CheckIfSecondBranchActive(gameState);
        this.oneByOneIconActive.SetActive(flag);
        this.oneByOneIconNotActive.SetActive(!flag);
      }
      else if (technology.TreeType == TechnologyTreeType.TwoLinesMutuallyExclusive)
      {
        bool flag = technology.CheckIfSecondBranchActive(gameState);
        this.mutualExclusionIconActive.SetActive(flag);
        this.mutualExclusionIconNotActive.SetActive(!flag);
      }
      else if (technology.TreeType != TechnologyTreeType.TwoLines && technology.TreeType == TechnologyTreeType.TwoLinesDiscount)
      {
        bool flag = !technology.StartedOneAndNotFinished(gameState);
        this.discountIconActive.SetActive(flag);
        this.discountIconNotActive.SetActive(!flag);
      }
      for (int i = 0; i < (technology.TreeType == TechnologyTreeType.OneLine ? 5 : 10); i++)
      {
        float progressNormalized = ScieneLocalWindowController.GetResearchProgressNormalized((ScienceTree) ScieneLocalWindowController.selectedGroup, i);
        int? researchNumberInQueue = new int?();
        ScienceEntityController.ScienceEntityState state;
        if (technology1[i].state == TechnologyStatus.TechnologyState.InProgess)
        {
          researchNumberInQueue = new int?(gameState.technologyQueue.FindIndex((Predicate<(ScienceTree, int)>) (x => x.idInTree == i && x.tree == technology.ScienceTreeCurrent)));
          state = ScienceEntityController.ScienceEntityState.Researching;
        }
        else
          state = technology1[i].state != TechnologyStatus.TechnologyState.Completed ? (!technology.CheckIfTechCanBeAddedToQueue(i, gameState) ? ScienceEntityController.ScienceEntityState.NotAvalible : ScienceEntityController.ScienceEntityState.Avalible) : ScienceEntityController.ScienceEntityState.Completed;
        string displayedName = LanguageManager.inst["science_names", $"tech{technology.SubTechnologiesIds[i]}"];
        entityControllerArray[i].Repaint(state, this.scienceIcons[technology.SubTechnologiesIds[i]], progressNormalized, ScieneLocalWindowController.selectedScience == i, researchNumberInQueue, displayedName);
      }
    }
  }

  private void RepaintRightPanel()
  {
    if (ScieneLocalWindowController.selectedScience == -1)
    {
      this.rightPanel.SetActive(false);
    }
    else
    {
      GameState gameState = GameStateManager.inst.GameState;
      this.openDecisionsButton.SetActive(DecisionsManager.inst.AreThereAssociatedDecisions(((ScienceTree) ScieneLocalWindowController.selectedGroup, ScieneLocalWindowController.selectedScience)));
      this.rightPanel.SetActive(true);
      AbstractTechnology technology1 = TechnologiesManager.inst.GetTechnology(ScieneLocalWindowController.selectedGroup);
      TechnologyStatus[] technology2 = gameState.technologies[(ScienceTree) ScieneLocalWindowController.selectedGroup];
      this.currentIcon.sprite = this.scienceIcons[technology1.SubTechnologiesIds[ScieneLocalWindowController.selectedScience]];
      string str = string.Format(LanguageManager.inst["science_descs", $"tech{technology1.SubTechnologiesIds[ScieneLocalWindowController.selectedScience]}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
      (string condition, bool satisfied) additionalConditions = technology1.GetAdditionalConditions(ScieneLocalWindowController.selectedScience, gameState);
      if (!additionalConditions.satisfied)
        str = $"{str}\n<color=#800000>{additionalConditions.condition}</color>";
      this.descriptionText.text = str;
      this.headerText.text = LanguageManager.inst["science_names", $"tech{technology1.SubTechnologiesIds[ScieneLocalWindowController.selectedScience]}"];
      this.impactText.text = ResearchUtils.GetResearchImpactDesc(gameState, technology1.SubTechnologiesIds[ScieneLocalWindowController.selectedScience]);
      this.costTexts[0].text = $"{technology2[ScieneLocalWindowController.selectedScience].investedCost.militaryPoints}/{technology1.GetTechnologyCostWithEffects(ScieneLocalWindowController.selectedScience, gameState).militaryPoints}";
      this.costTexts[1].text = $"{technology2[ScieneLocalWindowController.selectedScience].investedCost.cyberneticPoints}/{technology1.GetTechnologyCostWithEffects(ScieneLocalWindowController.selectedScience, gameState).cyberneticPoints}";
      this.costTexts[2].text = $"{technology2[ScieneLocalWindowController.selectedScience].investedCost.physicPoints}/{technology1.GetTechnologyCostWithEffects(ScieneLocalWindowController.selectedScience, gameState).physicPoints}";
      this.costTexts[3].text = $"{technology2[ScieneLocalWindowController.selectedScience].investedCost.civilPoints}/{technology1.GetTechnologyCostWithEffects(ScieneLocalWindowController.selectedScience, gameState).civilPoints}";
      bool flag1 = technology1.CheckIfTechCanBeCanceled(ScieneLocalWindowController.selectedScience, gameState);
      this.cancelButton.gameObject.SetActive(flag1);
      this.researchButton.gameObject.SetActive(!flag1);
      bool flag2 = technology2[ScieneLocalWindowController.selectedScience].state == TechnologyStatus.TechnologyState.NotStarted && technology1.CheckIfTechCanBeAddedToQueue(ScieneLocalWindowController.selectedScience, gameState);
      this.researchButton.interactable = flag2;
      this.politicalPowerCostText.text = $"{-technology1.GetPoliticalPowerResearchCostPerTick(ScieneLocalWindowController.selectedScience)}";
      if (technology2[ScieneLocalWindowController.selectedScience].state == TechnologyStatus.TechnologyState.NotStarted)
      {
        this.researchButtonPopup.enabled = true;
        this.researchButtonPopup.ChangeText(technology1.GetTechResearchStartConditions(ScieneLocalWindowController.selectedScience, gameState), string.Empty);
      }
      else
        this.researchButtonPopup.enabled = false;
      if (flag2)
        this.buttonText.text = LanguageManager.inst["science_window", "start_research"];
      else if (technology2[ScieneLocalWindowController.selectedScience].state == TechnologyStatus.TechnologyState.InProgess)
        this.buttonText.text = LanguageManager.inst["science_window", "progress_research"];
      else if (technology2[ScieneLocalWindowController.selectedScience].state == TechnologyStatus.TechnologyState.Completed)
        this.buttonText.text = LanguageManager.inst["science_window", "finished_research"];
      else
        this.buttonText.text = LanguageManager.inst["science_window", "not_avalible_research"];
    }
  }

  public void ScieneGroupChanged(int number)
  {
    ScieneLocalWindowController.selectedGroup = number;
    ScieneLocalWindowController.selectedScience = -1;
    this.Repaint();
  }

  public void ScienceEntityPressed(int number)
  {
    ScieneLocalWindowController.selectedScience = number;
    this.Repaint();
    this.scienceDescriptionScrollbar.value = 1f;
    this.scienceEffectsScrollbar.value = 1f;
  }

  private void MoveResearchUp(ScienceTree tree, int idInTree)
  {
    GameState gameState = GameStateManager.inst.GameState;
    ResearchUtils.MoveResearchUp(gameState, tree, idInTree);
    if (this.IsShiftPressed)
    {
      while (ResearchUtils.CanTechBeMovedUp(gameState, tree, idInTree))
        ResearchUtils.MoveResearchUp(gameState, tree, idInTree);
    }
    this.Repaint();
  }

  private void MoveResearchDown(ScienceTree tree, int idInTree)
  {
    GameState gameState = GameStateManager.inst.GameState;
    ResearchUtils.MoveResearchDown(gameState, tree, idInTree);
    if (this.IsShiftPressed)
    {
      while (ResearchUtils.CanTechBeMovedDown(gameState, tree, idInTree))
        ResearchUtils.MoveResearchDown(gameState, tree, idInTree);
    }
    this.Repaint();
  }

  private void CancelResearch(ScienceTree tree, int idInTree)
  {
    AbstractTechnology technology = TechnologiesManager.inst.GetTechnology(tree);
    GameState gameState = GameStateManager.inst.GameState;
    if (gameState.technologies[tree][idInTree].investedCost.Sum() > 0)
      MessageManager.inst.AddMessage(new MessageManager.Message()
      {
        callBackReceiver = (Action<int>) (button =>
        {
          if (button != 0)
            return;
          technology.CancelResearch(idInTree, gameState);
          this.Repaint();
        }),
        buttonsNumber = 2,
        messageText = LanguageManager.inst["science_window", "cancel_tech_question"],
        headerText = string.Empty,
        firstButtonText = LanguageManager.inst["science_window", "yes"],
        secondButtonText = LanguageManager.inst["science_window", "cancel"]
      });
    else
      technology.CancelResearch(idInTree, gameState);
    this.Repaint();
  }

  public void CancelResearch()
  {
    this.CancelResearch((ScienceTree) ScieneLocalWindowController.selectedGroup, ScieneLocalWindowController.selectedScience);
  }

  public void StartResearch()
  {
    AbstractTechnology technology = TechnologiesManager.inst.GetTechnology(ScieneLocalWindowController.selectedGroup);
    GameState gameState1 = GameStateManager.inst.GameState;
    int selectedScience = ScieneLocalWindowController.selectedScience;
    GameState gameState2 = gameState1;
    technology.StartResearch(selectedScience, gameState2);
    this.Repaint();
  }
}

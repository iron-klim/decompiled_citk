using Backend.Gamedesign;
using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.DoctrinesSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Backend.OtherUtils;
using Frontend.ButtonActions;
using Frontend.Interfaces;
using Frontend.Tutorial;
using Frontend.UI;
using Frontend.UpPanel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Doctrines;

public class DoctrineSceneLocalController : MonoBehaviour, IDoctrineEntityController
{
  [SerializeField]
  private List<DoctrineSelectionEntity> selectionEntities;
  [SerializeField]
  private TutorialController tutorialController;
  [SerializeField]
  private VerticalLayoutGroup descriptionLayout;
  [SerializeField]
  private UpPanelController upPanelController;
  [SerializeField]
  private string conditionsTrueColor = "#005500";
  [SerializeField]
  private string conditionsFalseColor = "#93032E";
  [SerializeField]
  private Scrollbar scrollBar;
  [SerializeField]
  private DynamicAlphaElement descPanel;
  [SerializeField]
  private DynamicAlphaElement conditionsPanel;
  [SerializeField]
  private GameObject compareWindow;
  [SerializeField]
  private GameObject acceptWindow;
  [SerializeField]
  private GameObject acceptButton;
  [SerializeField]
  private GameObject startTransitionButton;
  [SerializeField]
  private GameObject startTransitionProlongedButton;
  [SerializeField]
  private GameObject blockButton;
  [SerializeField]
  private GameObject acceptWindowOpenButton;
  [SerializeField]
  private GameObject acceptWindowAcceptButton;
  [SerializeField]
  private GameObject acceptWindowBlockButton;
  [SerializeField]
  private GameObject acceptWindowStartTransitionButton;
  [SerializeField]
  private GameObject acceptWindowStartTransitionProlongedButton;
  [SerializeField]
  private TextMeshProUGUI doctrineTypeName;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private TextMeshProUGUI description;
  [SerializeField]
  private TextMeshProUGUI conditions;
  [SerializeField]
  private TextMeshProUGUI acceptWindowHeader;
  [SerializeField]
  private TextMeshProUGUI acceptWindowText;
  [SerializeField]
  private TextMeshProUGUI compareDescription1;
  [SerializeField]
  private TextMeshProUGUI compareDescription2;
  [SerializeField]
  private TextMeshProUGUI compareHeader1;
  [SerializeField]
  private TextMeshProUGUI compareHeader2;
  [SerializeField]
  private DiagramController diagram;
  [SerializeField]
  private SimplePopUpShowerWithUpdate acceptButtonPopUp;
  [SerializeField]
  private SimplePopUpShowerWithUpdate startTransitionButtonPopUp;
  [SerializeField]
  private SimplePopUpShowerWithUpdate startTransitionProlongedButtonPopUp;
  [SerializeField]
  private SimplePopUpShowerWithUpdate acceptWindowAcceptButtonPopUp;
  [SerializeField]
  private SimplePopUpShowerWithUpdate acceptWindowBlockButtonPopUp;
  [SerializeField]
  private SimplePopUpShowerWithUpdate acceptWindowStartTransitionButtonPopUp;
  [SerializeField]
  private SimplePopUpShowerWithUpdate acceptWindowStartTransitionProlongedButtonPopUp;
  [SerializeField]
  private GameObject voteNoSystem;
  [SerializeField]
  private GameObject voteYesSystem;
  [SerializeField]
  private List<GameObject> noVoters;
  [SerializeField]
  private List<GameObject> yesVoters;
  [SerializeField]
  private Button compareButton;
  [SerializeField]
  private Button cancelCompareButton;
  [SerializeField]
  private List<GameObject> doctrineConnectionEntities = new List<GameObject>();
  public Dictionary<AbstractDoctrine.DoctrineBranchType, DoctrineSceneLocalController.VisualBranch> branches = new Dictionary<AbstractDoctrine.DoctrineBranchType, DoctrineSceneLocalController.VisualBranch>();
  public static DoctrineType currentDoctrine;
  private DoctrineState selected = new DoctrineState()
  {
    branch = AbstractDoctrine.DoctrineBranchType.Central,
    number = -1
  };
  private AbstractDoctrine currentDoctrineInfo;
  private List<(bool, string)> conditionsList = new List<(bool, string)>();
  private Dictionary<Factions, bool> voteResults;
  private bool compareMode;
  private List<(AbstractDoctrine.DoctrineBranchType, int)> compareList = new List<(AbstractDoctrine.DoctrineBranchType, int)>();
  private Dictionary<Factions, int> displayablePlaces = new Dictionary<Factions, int>();

  private string ConstructDoctrineDescription(
    AbstractDoctrine doctrineInfo,
    DoctrineState variant,
    GameState gameState,
    GameRules gameRules)
  {
    int key = doctrineInfo.Variants[variant.branch][variant.number];
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine(CountryUtils.GetFormattedPoliticalPositionDescription(gameRules.leftismOfDoctrines[key], gameRules.authismOfDoctrines[key]));
    stringBuilder.AppendLine(doctrineInfo.GetDescription(gameState, variant));
    return stringBuilder.ToString();
  }

  public void CheckButtonPress(AbstractDoctrine.DoctrineBranchType branch, int number)
  {
    if (this.compareList.Contains((branch, number)))
      this.compareList.Remove((branch, number));
    else if (this.compareList.Count < 2)
      this.compareList.Add((branch, number));
    else
      this.compareList[0] = (branch, number);
    this.Repaint();
  }

  public void DeActivateCompareMode()
  {
    this.compareMode = false;
    this.compareList.Clear();
    this.HideCompareWindow();
    this.Repaint();
  }

  public void CompareButtonPressed()
  {
    if (!this.compareMode)
    {
      this.compareMode = true;
      this.selected.number = -1;
      this.Repaint();
    }
    else
    {
      if (this.compareList.Count != 2)
        return;
      this.ShowCompareWindow(this.compareList[0], this.compareList[1]);
      this.Repaint();
    }
  }

  public void Press(AbstractDoctrine.DoctrineBranchType branch, int number)
  {
    if (this.compareMode)
      this.CheckButtonPress(branch, number);
    else if (branch == this.selected.branch && number == this.selected.number)
    {
      this.selected.number = -1;
    }
    else
    {
      this.selected.branch = branch;
      this.selected.number = number;
    }
    this.tutorialController.ChangeContext(new Dictionary<string, string>()
    {
      ["doctrineSelected"] = this.selected.number != -1 ? "true" : "false"
    });
    this.Repaint();
  }

  public void CloseAcceptWindow()
  {
    this.acceptWindow.SetActive(false);
    this.tutorialController.ChangeContext(new Dictionary<string, string>()
    {
      ["acceptWindow"] = "false"
    });
  }

  public void OpenAcceptWindow()
  {
    this.acceptWindow.SetActive(true);
    this.RepaintAcceptWindow();
    this.tutorialController.ChangeContext(new Dictionary<string, string>()
    {
      ["acceptWindow"] = "true"
    });
  }

  public void AcceptDoctrineTransition(bool prolongedTransition)
  {
    this.currentDoctrineInfo.ChangeVariant(GameStateManager.inst.GameState, this.selected, prolongedTransition);
    this.acceptWindow.SetActive(false);
    this.Repaint();
  }

  public void AcceptDoctrine()
  {
    this.currentDoctrineInfo.ChangeVariant(GameStateManager.inst.GameState, this.selected, false);
    this.acceptWindow.SetActive(false);
    this.Repaint();
  }

  public void SelectedSectorOnDiagramChanged(int sector)
  {
    if (sector == -1)
      PopUpWindowManager.inst.Hide((MonoBehaviour) this);
    else if (DoctrineUtils.GetCurrentLawEnactmentType(GameStateManager.inst.GameState) == LawEnactmentType.Parliament)
      PopUpWindowManager.inst.Show(LanguageManager.inst["doctrines_window", this.voteResults[(Factions) sector] ? "votes_yes" : "votes_no"], HighCouncilUtils.GetCurrentFactionName(GameStateManager.inst.GameState, (Factions) sector), (MonoBehaviour) this);
    else
      PopUpWindowManager.inst.Show(LanguageManager.inst["doctrines_window", sector == 0 ? "votes_yes" : "votes_no"], string.Empty, (MonoBehaviour) this);
  }

  private void Awake()
  {
    foreach (AbstractDoctrine.DoctrineBranchType key in (AbstractDoctrine.DoctrineBranchType[]) Enum.GetValues(typeof (AbstractDoctrine.DoctrineBranchType)))
      this.branches.Add(key, new DoctrineSceneLocalController.VisualBranch()
      {
        nodes = new DoctrineEntity[key == AbstractDoctrine.DoctrineBranchType.Central ? 1 : 3]
      });
  }

  private void Start() => this.PrepareForNewDoctrine();

  private void PrepareForNewDoctrine()
  {
    this.currentDoctrineInfo = DoctrinesManager.inst.GetDoctrine(DoctrineSceneLocalController.currentDoctrine);
    this.doctrineTypeName.text = LanguageManager.inst["doctrine_type_names", $"doctrine{(int) DoctrineSceneLocalController.currentDoctrine}"];
    this.Repaint();
  }

  private void Repaint()
  {
    this.RepaintBranches();
    this.RepaintLeftPanel();
    this.RepaintDoctrinesLine();
    this.RepaintButtons();
    this.RepaintConnections();
    this.upPanelController.Repaint();
  }

  private void RepaintConnections()
  {
    \u003C\u003Ef__AnonymousType4<DoctrineState, DoctrineState>[] array = this.currentDoctrineInfo.Variants.SelectMany<KeyValuePair<AbstractDoctrine.DoctrineBranchType, int[]>, DoctrineState>((Func<KeyValuePair<AbstractDoctrine.DoctrineBranchType, int[]>, IEnumerable<DoctrineState>>) (branch => Enumerable.Range(0, branch.Value.Length).Select<int, DoctrineState>((Func<int, DoctrineState>) (index => new DoctrineState(branch.Key, index))))).SelectMany(state => this.currentDoctrineInfo.GetIncidentStates(state).Where<DoctrineState>((Func<DoctrineState, bool>) (incidentState => incidentState.GetHashCode() >= state.GetHashCode())).Select(incidentState => new
    {
      first = state,
      second = incidentState
    })).ToArray();
    Frontend.Utils.Utils.PopulateList(this.doctrineConnectionEntities, array.Length);
    int index1 = 0;
    foreach (GameObject connectionEntity in this.doctrineConnectionEntities)
    {
      if (array.Length <= index1)
      {
        connectionEntity.SetActive(false);
      }
      else
      {
        connectionEntity.SetActive(true);
        var data = array[index1];
        connectionEntity.transform.SetAsFirstSibling();
        RectTransform component1 = this.branches[data.first.branch].nodes[data.first.number].GetComponent<RectTransform>();
        RectTransform component2 = this.branches[data.second.branch].nodes[data.second.number].GetComponent<RectTransform>();
        float y = Vector2.Distance((Vector2) component1.localPosition, (Vector2) component2.localPosition);
        RectTransform component3 = connectionEntity.GetComponent<RectTransform>();
        component3.position = component1.position;
        component3.sizeDelta = new Vector2(component3.sizeDelta.x, y);
        component3.localRotation = Quaternion.FromToRotation((Vector3) Vector2.up, (component2.localPosition - component1.localPosition).normalized);
      }
      ++index1;
    }
  }

  private void RepaintButtons()
  {
    this.cancelCompareButton.gameObject.SetActive(this.compareMode);
    if (this.compareMode)
    {
      this.cancelCompareButton.gameObject.SetActive(true);
      this.compareButton.gameObject.SetActive(true);
      this.compareButton.interactable = this.compareList.Count == 2;
    }
    else
    {
      this.compareButton.gameObject.SetActive(true);
      this.compareButton.interactable = true;
    }
  }

  private void ShowCompareWindow(
    (AbstractDoctrine.DoctrineBranchType branch, int number) first,
    (AbstractDoctrine.DoctrineBranchType branch, int number) second)
  {
    GameState gameState = GameStateManager.inst.GameState;
    GameRules gameRules = GameStateManager.inst.GameRules;
    this.compareWindow.SetActive(true);
    int num1 = this.currentDoctrineInfo.Variants[first.branch][first.number];
    this.compareDescription1.text = this.ConstructDoctrineDescription(this.currentDoctrineInfo, new DoctrineState()
    {
      branch = first.branch,
      number = first.number
    }, gameState, gameRules);
    this.compareHeader1.text = LanguageManager.inst["doctrine_variant_names", $"var{num1}"];
    int num2 = this.currentDoctrineInfo.Variants[second.branch][second.number];
    this.compareDescription2.text = this.ConstructDoctrineDescription(this.currentDoctrineInfo, new DoctrineState()
    {
      branch = second.branch,
      number = second.number
    }, gameState, gameRules);
    this.compareHeader2.text = LanguageManager.inst["doctrine_variant_names", $"var{num2}"];
    this.compareDescription1.ForceMeshUpdate(false, false);
    LayoutRebuilder.ForceRebuildLayoutImmediate(this.compareDescription1.gameObject.GetComponent<RectTransform>());
    this.compareDescription1.CalculateLayoutInputVertical();
    LayoutRebuilder.ForceRebuildLayoutImmediate(this.compareDescription1.gameObject.GetComponent<RectTransform>());
    this.compareDescription2.ForceMeshUpdate(false, false);
    LayoutRebuilder.ForceRebuildLayoutImmediate(this.compareDescription2.gameObject.GetComponent<RectTransform>());
    this.compareDescription2.CalculateLayoutInputVertical();
    LayoutRebuilder.ForceRebuildLayoutImmediate(this.compareDescription2.gameObject.GetComponent<RectTransform>());
  }

  private void HideCompareWindow() => this.compareWindow.SetActive(false);

  private void RepaintDoctrinesLine()
  {
    foreach (DoctrineSelectionEntity selectionEntity in this.selectionEntities)
      selectionEntity.RepaintSelected(DoctrineSceneLocalController.currentDoctrine);
  }

  private void RepaintBranches()
  {
    GameState gameState = GameStateManager.inst.GameState;
    GameRules gameRules = GameStateManager.inst.GameRules;
    foreach (KeyValuePair<AbstractDoctrine.DoctrineBranchType, DoctrineSceneLocalController.VisualBranch> branch1 in this.branches)
    {
      KeyValuePair<AbstractDoctrine.DoctrineBranchType, DoctrineSceneLocalController.VisualBranch> branch = branch1;
      for (int i = 0; i < branch.Value.nodes.Length; i++)
      {
        if (this.currentDoctrineInfo.Variants.ContainsKey(branch.Key) && this.currentDoctrineInfo.Variants[branch.Key].Length > i)
        {
          int num = this.currentDoctrineInfo.Variants[branch.Key][i];
          this.currentDoctrineInfo.GetConditions(gameState, gameRules, branch.Key, i, this.conditionsList);
          bool canBeApplied = this.conditionsList.Count == 0 || this.conditionsList.All<(bool, string)>((Func<(bool, string), bool>) (x => x.Item1));
          bool isChecked = gameState.doctrines[DoctrineSceneLocalController.currentDoctrine].branch == branch.Key && gameState.doctrines[DoctrineSceneLocalController.currentDoctrine].number == i;
          bool isSelected = this.selected.branch == branch.Key && this.selected.number == i;
          bool compareMode = this.compareMode;
          bool isCheckButtonChecked = this.compareList.Contains((branch.Key, i));
          List<Factions> list = gameRules.targetDoctrines[DoctrineSceneLocalController.currentDoctrine].Where<KeyValuePair<Factions, DoctrineState>>((Func<KeyValuePair<Factions, DoctrineState>, bool>) (kvp => kvp.Value.branch == branch.Key && kvp.Value.number == i)).Select<KeyValuePair<Factions, DoctrineState>, Factions>((Func<KeyValuePair<Factions, DoctrineState>, Factions>) (kvp => kvp.Key)).ToList<Factions>();
          branch.Value.nodes[i].Repaint(true, LanguageManager.inst["doctrine_variant_names", $"var{num}"], isSelected, isChecked, canBeApplied, compareMode, isCheckButtonChecked, list);
        }
        else
          branch.Value.nodes[i].Repaint(false, string.Empty, false, false, false, false, false, (List<Factions>) null);
      }
    }
  }

  private void RepaintLeftPanel()
  {
    GameState gameState = GameStateManager.inst.GameState;
    GameRules gameRules = GameStateManager.inst.GameRules;
    if (this.selected.number == -1)
    {
      this.descPanel.Hide();
      this.conditionsPanel.Hide();
    }
    else
    {
      DoctrineState selected = this.selected;
      this.descPanel.Show();
      this.conditionsPanel.Show();
      int num = this.currentDoctrineInfo.Variants[selected.branch][selected.number];
      this.header.text = LanguageManager.inst["doctrine_variant_names", $"var{num}"];
      this.description.text = this.ConstructDoctrineDescription(this.currentDoctrineInfo, selected, gameState, gameRules);
      this.currentDoctrineInfo.GetConditions(gameState, gameRules, selected.branch, selected.number, this.conditionsList);
      StringBuilder stringBuilder = new StringBuilder();
      for (int index = 0; index < this.conditionsList.Count; ++index)
      {
        stringBuilder.Append("<color=");
        stringBuilder.Append(this.conditionsList[index].Item1 ? this.conditionsTrueColor : this.conditionsFalseColor);
        stringBuilder.Append(">");
        stringBuilder.Append("— " + this.conditionsList[index].Item2);
        stringBuilder.AppendLine("</color>");
      }
      string newText1 = stringBuilder.ToString();
      this.conditions.text = newText1;
      (int, int) lawAcceptancePrice = DoctrineUtils.GetLawAcceptancePrice(gameState, this.currentDoctrineInfo.DoctrineNumber, selected);
      string newText2 = string.Format(LanguageManager.inst["doctrines_window", "minus_political_points_and_money"], (object) lawAcceptancePrice.Item1, (object) lawAcceptancePrice.Item2);
      this.acceptButtonPopUp.ChangeText(newText2, string.Empty);
      this.acceptWindowAcceptButtonPopUp.ChangeText(newText2, string.Empty);
      this.acceptWindowBlockButtonPopUp.ChangeText(newText1, string.Empty);
      bool supportsTransition = this.currentDoctrineInfo.SupportsTransition;
      if (supportsTransition)
      {
        string newText3 = $"{newText2}\n{this.currentDoctrineInfo.GetPotentialTransitionDescription(gameState, false, selected)}";
        string newText4 = $"{newText2}\n{this.currentDoctrineInfo.GetPotentialTransitionDescription(gameState, true, selected)}";
        this.startTransitionButtonPopUp.ChangeText(newText3, string.Empty);
        this.startTransitionProlongedButtonPopUp.ChangeText(newText4, string.Empty);
        this.acceptWindowStartTransitionButtonPopUp.ChangeText(newText3, string.Empty);
        this.acceptWindowStartTransitionProlongedButtonPopUp.ChangeText(newText4, string.Empty);
      }
      if (gameState.doctrines[DoctrineSceneLocalController.currentDoctrine] == selected)
      {
        this.acceptButton.SetActive(false);
        this.blockButton.SetActive(false);
        this.startTransitionButton.SetActive(false);
        this.startTransitionProlongedButton.SetActive(false);
        this.acceptWindowOpenButton.SetActive(false);
        this.conditions.gameObject.SetActive(false);
      }
      else if (DoctrineUtils.GetCurrentLawEnactmentType(gameState) == LawEnactmentType.Parliament || DoctrineUtils.GetCurrentLawEnactmentType(gameState) == LawEnactmentType.Party)
      {
        this.acceptButton.SetActive(false);
        this.blockButton.SetActive(false);
        this.startTransitionButton.SetActive(false);
        this.startTransitionProlongedButton.SetActive(false);
        this.acceptWindowOpenButton.SetActive(true);
        this.conditions.gameObject.SetActive(true);
      }
      else
      {
        bool flag = this.conditionsList.Count == 0 || this.conditionsList.All<(bool, string)>((Func<(bool, string), bool>) (x => x.Item1));
        this.acceptWindowOpenButton.SetActive(false);
        this.acceptButton.SetActive(flag && !supportsTransition);
        this.blockButton.SetActive(!flag);
        this.startTransitionButton.SetActive(flag & supportsTransition);
        this.startTransitionProlongedButton.SetActive(flag & supportsTransition);
        this.conditions.gameObject.SetActive(true);
      }
      this.description.ForceMeshUpdate(false, false);
      LayoutRebuilder.ForceRebuildLayoutImmediate(this.descriptionLayout.gameObject.GetComponent<RectTransform>());
      this.descriptionLayout.CalculateLayoutInputVertical();
      LayoutRebuilder.ForceRebuildLayoutImmediate(this.descriptionLayout.gameObject.GetComponent<RectTransform>());
      this.scrollBar.value = 1f;
    }
  }

  public void DeselectDoctrine()
  {
    this.selected.number = -1;
    this.Repaint();
  }

  private void RepaintAcceptByParliamentWindow()
  {
    this.voteNoSystem.SetActive(false);
    this.voteYesSystem.SetActive(false);
    GameState gameState = GameStateManager.inst.GameState;
    GameRules gameRules = GameStateManager.inst.GameRules;
    Dictionary<Factions, int> dictionary = new Dictionary<Factions, int>();
    gameState.GetDisplayableParliamentState(dictionary);
    this.voteResults = DoctrineUtils.GetVotingResults(gameRules, gameState, DoctrineSceneLocalController.currentDoctrine, this.selected);
    int num = this.currentDoctrineInfo.Variants[this.selected.branch][this.selected.number];
    this.acceptWindowHeader.text = LanguageManager.inst["doctrine_variant_names", $"var{num}"];
    bool flag = this.conditionsList.Count == 0 || this.conditionsList.All<(bool, string)>((Func<(bool, string), bool>) (x => x.Item1));
    bool supportsTransition = this.currentDoctrineInfo.SupportsTransition;
    this.acceptWindowBlockButton.SetActive(!flag);
    this.acceptWindowAcceptButton.SetActive(flag && !supportsTransition);
    this.acceptWindowStartTransitionButton.SetActive(flag & supportsTransition);
    this.acceptWindowStartTransitionProlongedButton.SetActive(flag & supportsTransition);
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append(LanguageManager.inst["doctrines_window", "votes_yes"]);
    stringBuilder.AppendLine($" ({this.voteResults.Where<KeyValuePair<Factions, bool>>((Func<KeyValuePair<Factions, bool>, bool>) (result => result.Value)).Join<KeyValuePair<Factions, bool>, KeyValuePair<Factions, int>, Factions, int>((IEnumerable<KeyValuePair<Factions, int>>) dictionary, (Func<KeyValuePair<Factions, bool>, Factions>) (result => result.Key), (Func<KeyValuePair<Factions, int>, Factions>) (places => places.Key), (Func<KeyValuePair<Factions, bool>, KeyValuePair<Factions, int>, int>) ((result, places) => places.Value)).Sum()}) :");
    foreach (Factions factions in (Factions[]) Enum.GetValues(typeof (Factions)))
    {
      if (this.voteResults[factions])
        stringBuilder.AppendLine($"{HighCouncilUtils.GetCurrentFactionName(GameStateManager.inst.GameState, factions)} - {dictionary[factions]}");
    }
    stringBuilder.AppendLine(string.Empty);
    stringBuilder.Append(LanguageManager.inst["doctrines_window", "votes_no"]);
    stringBuilder.AppendLine($" ({this.voteResults.Where<KeyValuePair<Factions, bool>>((Func<KeyValuePair<Factions, bool>, bool>) (result => !result.Value)).Join<KeyValuePair<Factions, bool>, KeyValuePair<Factions, int>, Factions, int>((IEnumerable<KeyValuePair<Factions, int>>) dictionary, (Func<KeyValuePair<Factions, bool>, Factions>) (result => result.Key), (Func<KeyValuePair<Factions, int>, Factions>) (places => places.Key), (Func<KeyValuePair<Factions, bool>, KeyValuePair<Factions, int>, int>) ((result, places) => places.Value)).Sum()}) :");
    foreach (Factions factions in (Factions[]) Enum.GetValues(typeof (Factions)))
    {
      if (!this.voteResults[factions])
        stringBuilder.AppendLine($"{HighCouncilUtils.GetCurrentFactionName(GameStateManager.inst.GameState, factions)} - {dictionary[factions]}");
    }
    this.acceptWindowText.text = stringBuilder.ToString();
    GameStateManager.inst.GameState.GetDisplayableParliamentState(this.displayablePlaces);
    this.diagram.Repaint(this.displayablePlaces.OrderBy<KeyValuePair<Factions, int>, Factions>((Func<KeyValuePair<Factions, int>, Factions>) (pair => pair.Key)).Select<KeyValuePair<Factions, int>, float>((Func<KeyValuePair<Factions, int>, float>) (pair => (float) pair.Value)).ToArray<float>(), GameStateManager.inst.GameRules.factionsColors.OrderBy<KeyValuePair<Factions, (byte, byte, byte)>, int>((Func<KeyValuePair<Factions, (byte, byte, byte)>, int>) (keyvalue => (int) keyvalue.Key)).Select<KeyValuePair<Factions, (byte, byte, byte)>, Color>((Func<KeyValuePair<Factions, (byte, byte, byte)>, Color>) (keyValue => keyValue.Value.FromTupleToColor())).ToArray<Color>());
  }

  private void RepaintAcceptByPartyWindow()
  {
    this.voteNoSystem.SetActive(true);
    this.voteYesSystem.SetActive(true);
    GameState gameState = GameStateManager.inst.GameState;
    GameRules gameRules = GameStateManager.inst.GameRules;
    (bool result, float powerYes, float powerNo, int countYes, int countNo, List<Characters> yesVotes, List<Characters> noVotes) acceptanceByParty = DoctrineUtils.GetLawAcceptanceByParty(gameRules, gameState, DoctrineSceneLocalController.currentDoctrine, this.selected);
    int num = this.currentDoctrineInfo.Variants[this.selected.branch][this.selected.number];
    this.acceptWindowHeader.text = LanguageManager.inst["doctrine_variant_names", $"var{num}"];
    bool flag = this.conditionsList.Count == 0 || this.conditionsList.All<(bool, string)>((Func<(bool, string), bool>) (x => x.Item1));
    bool supportsTransition = this.currentDoctrineInfo.SupportsTransition;
    this.acceptWindowBlockButton.SetActive(!flag);
    this.acceptWindowAcceptButton.SetActive(flag && !supportsTransition);
    this.acceptWindowStartTransitionButton.SetActive(flag & supportsTransition);
    this.acceptWindowStartTransitionProlongedButton.SetActive(flag & supportsTransition);
    this.acceptWindowText.text = string.Format(LanguageManager.inst["doctrines_window", "party_voting_results"], (object) acceptanceByParty.countYes, (object) acceptanceByParty.countNo, (object) acceptanceByParty.powerYes, (object) acceptanceByParty.powerNo);
    DiagramController diagram = this.diagram;
    float[] segmentsValues = new float[8];
    segmentsValues[0] = acceptanceByParty.powerYes;
    segmentsValues[1] = acceptanceByParty.powerNo;
    Color[] colors = new Color[8]
    {
      Color.green,
      Color.red,
      Color.clear,
      Color.clear,
      Color.clear,
      Color.clear,
      Color.clear,
      Color.clear
    };
    diagram.Repaint(segmentsValues, colors);
    Frontend.Utils.Utils.PopulateList(this.yesVoters, acceptanceByParty.yesVotes.Count);
    Frontend.Utils.Utils.PopulateList(this.noVoters, acceptanceByParty.noVotes.Count);
    int index1 = 0;
    foreach (Characters characters in (IEnumerable<Characters>) acceptanceByParty.yesVotes.OrderByDescending<Characters, float>((Func<Characters, float>) (politic => gameState.characters[politic].Power)))
    {
      GameObject yesVoter = this.yesVoters[index1];
      yesVoter.SetActive(true);
      yesVoter.transform.GetChild(0).GetComponent<Image>().sprite = PortraitsManager.inst.GetPortrait(gameState, characters);
      yesVoter.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = PoliticUtils.GetPoliticFullName(gameState, characters);
      yesVoter.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = $"#{PoliticUtils.GetRankOfPoliticianByPower(gameState, characters)} {gameState.characters[characters].Power}/100";
      yesVoter.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = characters.GetRelationsTo(gameState.gameCharacter, gameState, gameRules).ToString();
      yesVoter.transform.GetChild(4).GetComponent<Slider>().value = characters.GetRelationsTo(gameState.gameCharacter, gameState, gameRules);
      ++index1;
    }
    for (; index1 < this.yesVoters.Count; ++index1)
      this.yesVoters[index1].SetActive(false);
    int index2 = 0;
    foreach (Characters characters in (IEnumerable<Characters>) acceptanceByParty.noVotes.OrderByDescending<Characters, float>((Func<Characters, float>) (politic => gameState.characters[politic].Power)))
    {
      GameObject noVoter = this.noVoters[index2];
      noVoter.SetActive(true);
      noVoter.transform.GetChild(0).GetComponent<Image>().sprite = PortraitsManager.inst.GetPortrait(gameState, characters);
      noVoter.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = PoliticUtils.GetPoliticFullName(gameState, characters);
      noVoter.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = $"#{PoliticUtils.GetRankOfPoliticianByPower(gameState, characters)} {gameState.characters[characters].Power}/100";
      noVoter.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = characters.GetRelationsTo(gameState.gameCharacter, gameState, gameRules).ToString();
      noVoter.transform.GetChild(4).GetComponent<Slider>().value = characters.GetRelationsTo(gameState.gameCharacter, gameState, gameRules);
      ++index2;
    }
    for (; index2 < this.noVoters.Count; ++index2)
      this.noVoters[index2].SetActive(false);
  }

  private void RepaintAcceptWindow()
  {
    if (DoctrineUtils.GetCurrentLawEnactmentType(GameStateManager.inst.GameState) == LawEnactmentType.Parliament)
      this.RepaintAcceptByParliamentWindow();
    else
      this.RepaintAcceptByPartyWindow();
  }

  public void ShowPopUp(DoctrineType doctrine)
  {
    PopUpWindowManager.inst.Show(LanguageManager.inst["doctrine_type_names", $"doctrine{(int) doctrine}"], string.Empty, (MonoBehaviour) this);
  }

  public void HidePopUp(DoctrineType doctrine)
  {
    PopUpWindowManager.inst.Hide((MonoBehaviour) this);
  }

  public void Press(DoctrineType doctrine)
  {
    DoctrineSceneLocalController.currentDoctrine = doctrine;
    this.selected.number = -1;
    this.selected.branch = AbstractDoctrine.DoctrineBranchType.Central;
    this.DeActivateCompareMode();
    this.PrepareForNewDoctrine();
  }

  [Serializable]
  public class VisualBranch
  {
    public DoctrineEntity[] nodes = new DoctrineEntity[3];
  }
}

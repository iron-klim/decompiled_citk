using Backend.Gamedesign.TutorialSystem.TutorialParts;
using Backend.Gamedesign.TutorialSystem.Utils;
using Backend.Managers;
using Frontend.SceneLoadManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Tutorial;

public class TutorialController : MonoBehaviour
{
  [SerializeField]
  private Scrollbar scrollbar;
  [SerializeField]
  public List<TutorialController.ArrowEntry> arrowEntries;
  [SerializeField]
  private TextMeshProUGUI tutorialText;
  [SerializeField]
  private TextMeshProUGUI idText;
  [SerializeField]
  private GameObject nextButton;
  [SerializeField]
  private GameObject prevButton;
  [SerializeField]
  private RectTransform[] tutorialPlaces;
  private List<int> displayedTutorialParts = new List<int>();
  private static int displayedIndex;
  private static Dictionary<string, string> context;
  private static Dictionary<string, string> contextPrevious;

  private Dictionary<string, string> Context
  {
    get
    {
      return ((IEnumerable<KeyValuePair<string, string>>) TutorialController.context ?? Enumerable.Empty<KeyValuePair<string, string>>()).Union<KeyValuePair<string, string>>((IEnumerable<KeyValuePair<string, string>>) TutorialController.contextPrevious ?? Enumerable.Empty<KeyValuePair<string, string>>()).ToDictionary<KeyValuePair<string, string>, string, string>((Func<KeyValuePair<string, string>, string>) (pair => pair.Key), (Func<KeyValuePair<string, string>, string>) (pair => pair.Value));
    }
  }

  public static void ClearContext()
  {
    TutorialController.displayedIndex = 0;
    TutorialController.context = (Dictionary<string, string>) null;
    TutorialController.contextPrevious = new Dictionary<string, string>();
  }

  private void WriteToPreviousContext()
  {
    if (TutorialController.context == null)
      return;
    foreach (KeyValuePair<string, string> keyValuePair in TutorialController.context)
      TutorialController.contextPrevious[keyValuePair.Key + "_prev"] = keyValuePair.Value;
  }

  public void ChangeContext(Dictionary<string, string> newContext)
  {
    TutorialController.context = newContext;
    this.WriteToPreviousContext();
    this.Repaint();
  }

  private void UpdateTutorialParts()
  {
    this.displayedTutorialParts = TutorialManager.inst.GetDisplayedTutorialParts(SceneLoadManager.inst.CurrentScene, GameStateManager.inst.GameState, this.Context);
  }

  public void Repaint()
  {
    GlobalTimeManager.inst.RemoveProhibition(GlobalTimeManager.TimeFlowProhibition.Tutorial);
    if (!GamedesignSettingsManager.inst.IsTutorialEnabled())
      this.gameObject.SetActive(false);
    else if (!GameStateManager.inst.GameState.tutorialEnabled.HasValue)
      this.ProcessTutorialQuestion();
    else
      this.RepaintTutorial();
  }

  private void RepaintArrowEntries(int id)
  {
    foreach (TutorialController.ArrowEntry arrowEntry in this.arrowEntries)
      arrowEntry.arrowObj.SetActive(arrowEntry.tutorialPartId == id);
  }

  private void ProcessTutorialQuestion()
  {
    MessageManager.inst.AddMessage(new MessageManager.Message()
    {
      messageText = LanguageManager.inst["tutorial", "tutorial_question"],
      buttonsNumber = 2,
      firstButtonText = LanguageManager.inst["tutorial", "yes"],
      secondButtonText = LanguageManager.inst["tutorial", "no"],
      callBackReceiver = (Action<int>) (buttonIndex =>
      {
        GameStateManager.inst.GameState.tutorialEnabled = new bool?(buttonIndex == 0);
        this.Repaint();
      })
    });
  }

  private void PlaceTutorialWindowInCorrectPlace(AbstractTutorialPart.TutorialPartPlace place)
  {
    int index = (int) place;
    this.GetComponent<RectTransform>().SetParent((Transform) this.tutorialPlaces[index]);
    this.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
  }

  private void RepaintTutorial()
  {
    this.UpdateTutorialParts();
    GlobalTimeManager.inst.RemoveProhibition(GlobalTimeManager.TimeFlowProhibition.Tutorial);
    if (this.displayedTutorialParts.Count == 0)
    {
      this.RepaintArrowEntries(-1);
      TutorialController.displayedIndex = 0;
      this.gameObject.SetActive(false);
    }
    else
    {
      if (!this.gameObject.activeSelf)
        this.scrollbar.value = 1f;
      if (TutorialController.displayedIndex < 0)
        TutorialController.displayedIndex = this.displayedTutorialParts.Count - 1;
      TutorialController.displayedIndex %= this.displayedTutorialParts.Count;
      this.gameObject.SetActive(true);
      this.PlaceTutorialWindowInCorrectPlace(TutorialManager.inst.GetTutorialPartPlace(this.displayedTutorialParts[TutorialController.displayedIndex]));
      this.tutorialText.text = TutorialManager.inst.GetTutorialText(this.displayedTutorialParts[TutorialController.displayedIndex], SceneLoadManager.inst.CurrentScene, GameStateManager.inst.GameState, this.Context);
      this.idText.text = $"#{TutorialController.displayedIndex + 1}/{this.displayedTutorialParts.Count}";
      this.nextButton.SetActive(this.displayedTutorialParts.Count > 1);
      this.prevButton.SetActive(this.displayedTutorialParts.Count > 1);
      this.RepaintArrowEntries(this.displayedTutorialParts[TutorialController.displayedIndex]);
      if (!TutorialManager.inst.IfPartBlocksTime(this.displayedTutorialParts[TutorialController.displayedIndex]))
        return;
      GlobalTimeManager.inst.AddProhibition(GlobalTimeManager.TimeFlowProhibition.Tutorial);
    }
  }

  public void NextTutorial()
  {
    ++TutorialController.displayedIndex;
    this.scrollbar.value = 1f;
    this.RepaintTutorial();
  }

  public void PrevTutorial()
  {
    --TutorialController.displayedIndex;
    this.scrollbar.value = 1f;
    this.RepaintTutorial();
  }

  public void CloseTutorialPart()
  {
    TutorialManager.inst.CloseTutorialPart(this.displayedTutorialParts[TutorialController.displayedIndex], GameStateManager.inst.GameState);
    this.RepaintTutorial();
  }

  [Serializable]
  public class ArrowEntry
  {
    public int tutorialPartId;
    public GameObject arrowObj;
  }
}

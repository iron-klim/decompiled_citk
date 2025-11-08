using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Backend.Managers.Steam;
using Frontend.ButtonActions;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Ending;

public class EndingSceneController : MonoBehaviour
{
  private static bool canContinue;
  private static List<EndingDrawInfo> endings;
  [SerializeField]
  private List<GameObject> bookMarksObjectsTop;
  [SerializeField]
  private List<GameObject> bookMarksObjectsBottom;
  [SerializeField]
  private TextMeshProUGUI text;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private Image icon;
  [SerializeField]
  private Sprite[] icons;
  [SerializeField]
  private Sprite regularBack;
  [SerializeField]
  private Sprite oldBack;
  [SerializeField]
  private Image backgroundImage;
  [SerializeField]
  private Scrollbar textScrollbar;
  [SerializeField]
  private RectTransform scrollViewRect;
  [SerializeField]
  private GameObject continueButton;
  [SerializeField]
  private SceneSwitcher sceneSwitcher;
  private int selectedBookMark;

  public static void PrepareToDrawEnding(List<EndingDrawInfo> endingsToDisplay, bool canContinue)
  {
    EndingSceneController.endings = endingsToDisplay;
    EndingSceneController.canContinue = canContinue;
  }

  private void ResetScrollbar() => this.textScrollbar.value = 1f;

  private void Start()
  {
    GameState gameState = GameStateManager.inst.GameState;
    int endingLeaderPoints = EndingsUtils.CalculateEndingLeaderPoints(gameState, GameStateManager.inst.GameRules);
    if (AchievmentUtils.CanUnlockAchievments(gameState))
      LeaderboardManager.inst.UploadData(endingLeaderPoints);
    Frontend.Utils.Utils.PopulateList(this.bookMarksObjectsTop, EndingSceneController.endings.Count);
    Frontend.Utils.Utils.PopulateList(this.bookMarksObjectsBottom, EndingSceneController.endings.Count);
    for (int index = 0; index < EndingSceneController.endings.Count; ++index)
    {
      int j = index;
      this.bookMarksObjectsTop[index].GetComponent<Image>().color = this.bookMarksObjectsBottom[index].GetComponent<Image>().color = EndingSceneController.endings[index].markColor;
      this.bookMarksObjectsBottom[index].GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ChangeSelectedBookMark(j)));
      this.bookMarksObjectsBottom[index].GetComponent<Button>().onClick.AddListener(new UnityAction(this.bookMarksObjectsBottom[index].GetComponent<SimplePopUpShowerWithUpdate>().Hide));
      this.bookMarksObjectsBottom[index].GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(EndingSceneController.endings[index].text, string.Empty);
    }
    this.Repaint();
  }

  private void Repaint()
  {
    for (int index = 0; index < EndingSceneController.endings.Count; ++index)
    {
      this.bookMarksObjectsTop[index].GetComponent<Image>().enabled = index == this.selectedBookMark;
      this.bookMarksObjectsBottom[index].GetComponent<Button>().interactable = index != this.selectedBookMark;
    }
    LayoutRebuilder.ForceRebuildLayoutImmediate(this.scrollViewRect);
    this.text.text = EndingSceneController.endings[this.selectedBookMark].text;
    this.text.ForceMeshUpdate(false, false);
    this.header.text = EndingSceneController.endings[this.selectedBookMark].header;
    LayoutRebuilder.ForceRebuildLayoutImmediate(this.scrollViewRect);
    this.icon.sprite = this.icons[EndingSceneController.endings[this.selectedBookMark].iconId];
    this.backgroundImage.sprite = EndingSceneController.endings.Any<EndingDrawInfo>((Func<EndingDrawInfo, bool>) (e => e.useOldBackground)) ? this.oldBack : this.regularBack;
    this.continueButton.SetActive(EndingSceneController.canContinue);
  }

  public void ChangeSelectedBookMark(int newNumber)
  {
    this.selectedBookMark = newNumber;
    this.Repaint();
    this.ResetScrollbar();
  }

  public void Continue()
  {
    GameStateManager.inst.GameState.continuedGameAfterTheEnding = true;
    this.sceneSwitcher.SwitchScene(6);
  }
}

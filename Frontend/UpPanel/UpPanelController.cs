using Backend.Gamedesign;
using Backend.Gamedesign.EndingsSystem.Utils;
using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.NotificationsSystem.Notifications;
using Backend.Gamedesign.NotificationsSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.InputManagement;
using Frontend.SceneLoadManagement;
using Frontend.Tutorial;
using Frontend.UI;
using Frontend.UI.Buttons;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UpPanel;

public class UpPanelController : MonoBehaviour
{
  [SerializeField]
  private GameObject additionalPanel;
  [SerializeField]
  private GameObject notificationsPanel;
  [SerializeField]
  private GameObject notificationsPositionUp;
  [SerializeField]
  private GameObject notificationsPositionDown;
  [SerializeField]
  private GameObject finishGameButton;
  [SerializeField]
  private TutorialController tutorialController;
  [SerializeField]
  private bool canSwitchFromThisScene = true;
  [SerializeField]
  private GameObject buttonsActive;
  [SerializeField]
  private GameObject buttonsUnactive;
  [SerializeField]
  private bool displayMenuButton = true;
  [SerializeField]
  private bool displayEventButton = true;
  [SerializeField]
  private GameObject eventButton;
  [SerializeField]
  private GameObject eventBlockedButton;
  [SerializeField]
  private GameObject menuButton;
  [SerializeField]
  private GameObject eventAnimation;
  [SerializeField]
  private bool repaintOnStart;
  [SerializeField]
  private TextMeshProUGUI dateText;
  [SerializeField]
  private GameObject[] indicators;
  [SerializeField]
  private GameObject[] notifications;
  [SerializeField]
  private UpPanelController.UpPanelValue[] upPanelValues;
  public UnityEvent<HashSet<Countries>> onHighlightCountries = new UnityEvent<HashSet<Countries>>();
  private static bool isAdditionalPanelActive;

  public void EventClick()
  {
    if (GameStateManager.inst.GameState.currentEventsIds.Count <= 0 || !InputManager.inst.CanPerformUI)
      return;
    EventManager.inst.OpenEventWindow();
  }

  private void Start()
  {
    if (!this.repaintOnStart)
      return;
    this.Repaint();
  }

  private void RepaintDate(GameState gameState)
  {
    this.dateText.text = gameState.date.ToString("dd-MM-yyyy");
  }

  private void NotificaionRightClick(int id)
  {
    GameState gameState = GameStateManager.inst.GameState;
    GameRules gameRules = GameStateManager.inst.GameRules;
    gameState.notificationsDisabledDate[id] = gameState.date;
    this.RepaintNotifications(gameState, gameRules);
  }

  private IEnumerable<AbstractNotification> GetActiveNotifications(
    GameState gameState,
    GameRules gameRules)
  {
    return NotificationsManager.inst.GetActiveNotifications(gameState, gameRules);
  }

  private void RepaintNotifications(GameState gameState, GameRules gameRules)
  {
    IEnumerable<AbstractNotification> activeNotifications = this.GetActiveNotifications(gameState, gameRules);
    IEnumerable<int> addedNotifications = GetNewlyAddedNotifications(gameState, activeNotifications.Select<AbstractNotification, int>((Func<AbstractNotification, int>) (not => not.Id)));
    int num = activeNotifications.Any<AbstractNotification>((Func<AbstractNotification, bool>) (not => not.IsBlocking(gameState, gameRules))) ? 1 : 0;
    GlobalTimeManager.inst.RemoveProhibition(GlobalTimeManager.TimeFlowProhibition.Notification);
    if (num != 0)
      GlobalTimeManager.inst.AddProhibition(GlobalTimeManager.TimeFlowProhibition.Notification);
    foreach (int index in Enumerable.Range(0, this.notifications.Length).Where<int>((Func<int, bool>) (i => activeNotifications.All<AbstractNotification>((Func<AbstractNotification, bool>) (not => not.Id != i)))))
      this.notifications[index].SetActive(false);
    foreach (AbstractNotification abstractNotification in activeNotifications)
    {
      AbstractNotification activeNotification = abstractNotification;
      GameObject currentObj = this.notifications[activeNotification.Id];
      currentObj.SetActive(true);
      NotificationDrawInfo drawInfo = activeNotification.GetTitleDescriptionTargetScene(gameState, gameRules);
      if (addedNotifications.Contains<int>(activeNotification.Id) && drawInfo.soundOnDisplay.HasValue)
      {
        Debug.Log((object) drawInfo.soundOnDisplay.Value);
        NoiseController.inst.Switch(drawInfo.soundOnDisplay.Value);
      }
      currentObj.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(drawInfo.description, drawInfo.title);
      currentObj.GetComponent<AdvancedButtonEvents>().m_OnEnter.RemoveAllListeners();
      currentObj.GetComponent<AdvancedButtonEvents>().m_OnExit.RemoveAllListeners();
      if (drawInfo.highlightedCountries.Count > 0)
      {
        currentObj.GetComponent<AdvancedButtonEvents>().m_OnEnter.AddListener((UnityAction) (() => this.onHighlightCountries.Invoke(drawInfo.highlightedCountries)));
        currentObj.GetComponent<AdvancedButtonEvents>().m_OnExit.AddListener((UnityAction) (() => this.onHighlightCountries.Invoke(new HashSet<Countries>())));
      }
      currentObj.GetComponent<AdvancedButtonEvents>().m_OnEnter.AddListener(new UnityAction(currentObj.GetComponent<SimplePopUpShowerWithUpdate>().Show));
      currentObj.GetComponent<AdvancedButtonEvents>().m_OnExit.AddListener(new UnityAction(currentObj.GetComponent<SimplePopUpShowerWithUpdate>().Hide));
      currentObj.GetComponent<Button>().onClick.RemoveAllListeners();
      if (this.canSwitchFromThisScene && drawInfo.targetScene.HasValue && drawInfo.targetScene.Value != SceneLoadManager.inst.CurrentScene)
      {
        currentObj.GetComponent<Button>().onClick.AddListener((UnityAction) (() => currentObj.GetComponent<SimplePopUpShowerWithUpdate>().Hide()));
        currentObj.GetComponent<Button>().onClick.AddListener((UnityAction) (() => SceneLoadManager.inst.LoadScene(drawInfo.targetScene.Value, 0.0f, displayAnimation: false)));
      }
      currentObj.GetComponent<AdvancedButton>().m_OnRightButtonClick.AddListener((UnityAction) (() => this.NotificaionRightClick(activeNotification.Id)));
    }

    static IEnumerable<int> GetNewlyAddedNotifications(
      GameState gameState,
      IEnumerable<int> notificationsIds)
    {
      List<int> list = notificationsIds.Except<int>((IEnumerable<int>) gameState.displayedNotifications).ToList<int>();
      gameState.displayedNotifications = new HashSet<int>(notificationsIds);
      return (IEnumerable<int>) list;
    }
  }

  private void RepaintVal(
    UpPanelController.UpPanelValue settings,
    GameObject obj,
    GameState gameState,
    GameRules gameRules)
  {
    GameObject gameObject;
    string name;
    bool needToDisplayChange;
    if (settings.hasAlternativ && settings.excludeCountry == gameState.playerCountry)
    {
      obj.SetActive(false);
      settings.alternativObj.SetActive(true);
      gameObject = settings.alternativObj;
      name = settings.alternativName;
      needToDisplayChange = settings.needToDisplayChange;
    }
    else
    {
      obj.SetActive(true);
      if ((UnityEngine.Object) settings.alternativObj != (UnityEngine.Object) null)
        settings.alternativObj.SetActive(false);
      gameObject = obj;
      name = settings.name;
      needToDisplayChange = settings.needToDisplayChange;
    }
    string valueDisplayPattern = StatisticUtils.GetStatisticValueDisplayPattern(name, gameState, gameRules, needToDisplayChange);
    DynamicFloatNumber component = gameObject.GetComponent<DynamicFloatNumber>();
    component.displayPattern = valueDisplayPattern;
    component.ChangeValue(StatisticUtils.GetStatisticValueByItsName(name, gameState));
    string statisticValueDesc = StatisticUtils.GetStatisticValueDesc(name, gameState);
    gameObject.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(statisticValueDesc, LanguageManager.inst["statistic_values_names", name]);
  }

  private void RepaintUpPanelValues(GameState gameState, GameRules gameRules)
  {
    for (int index = 0; index < this.indicators.Length; ++index)
      this.RepaintVal(this.upPanelValues[index], this.indicators[index], gameState, gameRules);
  }

  private void RepaintEvents(GameState gameState, GameRules gameRules)
  {
    if (this.displayEventButton)
    {
      IEnumerable<AbstractNotification> activeNotifications = this.GetActiveNotifications(gameState, gameRules);
      bool flag1 = activeNotifications.Any<AbstractNotification>((Func<AbstractNotification, bool>) (not => not.IsBlocking(gameState, gameRules)));
      int num = gameState.currentEventsIds.Count > 0 ? 1 : 0;
      bool flag2 = num != 0 && gameState.currentEventsIds.First<(int, bool)>().shouldNotConditionsBeCheckedAfterItsAdded;
      if (num != 0 && (flag2 || !flag1))
      {
        this.eventAnimation.SetActive(true);
        this.eventButton.SetActive(true);
        this.eventBlockedButton.SetActive(false);
        this.eventButton.GetComponent<Button>().interactable = true;
      }
      else if (flag1)
      {
        string title = activeNotifications.Where<AbstractNotification>((Func<AbstractNotification, bool>) (n => n.IsBlocking(gameState, gameRules))).First<AbstractNotification>().GetTitleDescriptionTargetScene(gameState, gameRules).title;
        this.eventButton.SetActive(false);
        this.eventAnimation.SetActive(false);
        this.eventBlockedButton.SetActive(true);
        this.eventBlockedButton.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(title, string.Empty);
      }
      else
      {
        this.eventButton.SetActive(true);
        this.eventAnimation.SetActive(false);
        this.eventBlockedButton.SetActive(false);
        this.eventButton.GetComponent<Button>().interactable = false;
      }
    }
    else
    {
      this.eventButton.SetActive(false);
      this.eventBlockedButton.SetActive(false);
      this.eventAnimation.SetActive(false);
    }
  }

  public void SwitchAdditionalPanel()
  {
    UpPanelController.isAdditionalPanelActive = !UpPanelController.isAdditionalPanelActive;
    this.Repaint();
  }

  private void RepaintFinishButton(GameState gameState)
  {
    if (gameState.continuedGameAfterTheEnding)
      this.finishGameButton.SetActive(true);
    else
      this.finishGameButton.SetActive(false);
  }

  public void FinishGame()
  {
    EndingsManager.inst.ExecuteEnding(18, GameStateManager.inst.GameState);
  }

  public void Repaint()
  {
    GameState gameState = GameStateManager.inst.GameState;
    GameRules gameRules = GameStateManager.inst.GameRules;
    this.RepaintFinishButton(gameState);
    this.additionalPanel.SetActive(UpPanelController.isAdditionalPanelActive);
    if (UpPanelController.isAdditionalPanelActive)
    {
      this.notificationsPanel.GetComponent<RectTransform>().SetParent(this.notificationsPositionDown.transform);
      this.notificationsPanel.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }
    else
    {
      this.notificationsPanel.GetComponent<RectTransform>().SetParent(this.notificationsPositionUp.transform);
      this.notificationsPanel.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }
    EconomyUtils.RecalculateFixedExpenses(gameState);
    EventUtils.ClearInvalidEvents(gameState);
    this.RepaintDate(gameState);
    this.RepaintNotifications(gameState, gameRules);
    this.RepaintUpPanelValues(gameState, gameRules);
    this.RepaintEvents(gameState, gameRules);
    this.menuButton.SetActive(this.displayMenuButton);
    this.RepaintSpeedButtons();
    this.tutorialController.Repaint();
  }

  private void RepaintSpeedButtons()
  {
    this.buttonsActive.SetActive(GameStateManager.inst.GameState.currentEventsIds.Count == 0 && GlobalTimeManager.inst.CanRunTime());
    this.buttonsUnactive.SetActive(GameStateManager.inst.GameState.currentEventsIds.Count != 0 || !GlobalTimeManager.inst.CanRunTime());
  }

  private void Awake()
  {
    GlobalTimeManager.inst.ProhibitonsListChanged += new Action(this.RepaintSpeedButtons);
  }

  private void OnDestroy()
  {
    GlobalTimeManager.inst.ProhibitonsListChanged -= new Action(this.RepaintSpeedButtons);
  }

  [Serializable]
  public class UpPanelValue
  {
    public bool needToDisplayChange;
    public string name;
    [SerializeField]
    public bool hasAlternativ;
    [SerializeField]
    public Countries excludeCountry;
    [SerializeField]
    public string alternativName;
    [SerializeField]
    public GameObject alternativObj;
  }
}

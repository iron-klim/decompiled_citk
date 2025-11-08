using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.Tutorial;
using Frontend.UI;
using Frontend.UpPanel;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

#nullable disable
namespace Frontend.WarsScene;

public class WarsSceneController : MonoBehaviour
{
  [SerializeField]
  private GameObject canvas;
  [SerializeField]
  private TutorialController tutorialController;
  [SerializeField]
  private WarSectorPanelController warSectorPanelController;
  [SerializeField]
  private List<WarsSceneController.FlagEntity> flagEntities = new List<WarsSceneController.FlagEntity>();
  [SerializeField]
  private DynamicElementSize firstSideControl;
  [SerializeField]
  private DynamicElementSize secondSideControl;
  [SerializeField]
  private DynamicElementSize firstSubSideControl;
  [SerializeField]
  private DynamicElementSize secondSubSideControl;
  [SerializeField]
  private DynamicPercentage firstSideControlPercent;
  [SerializeField]
  private DynamicPercentage secondSideControlPercent;
  [SerializeField]
  private DynamicPercentage firstSubSideControlPercent;
  [SerializeField]
  private DynamicPercentage secondSubSideControlPercent;
  [SerializeField]
  private SimplePopUpShowerWithUpdate firstSideControlPopUp;
  [SerializeField]
  private SimplePopUpShowerWithUpdate secondSideControlPopUp;
  [SerializeField]
  private GameObject subSidesPanel;
  [SerializeField]
  private TextMeshProUGUI warTitle;
  [SerializeField]
  private TextMeshProUGUI firstSideTitle;
  [SerializeField]
  private TextMeshProUGUI secondSideTitle;
  [SerializeField]
  private TextMeshProUGUI firstSubSideTitle;
  [SerializeField]
  private TextMeshProUGUI secondSubSideTitle;
  [SerializeField]
  private TextMeshProUGUI selectedSideTitle;
  [SerializeField]
  private WarSectorPanelController sectorPanelController;
  [SerializeField]
  private GameObject sectorPanel;
  [SerializeField]
  private UpPanelController upPanelController;
  [SerializeField]
  private SimplePopUpShowerWithUpdate sidesDescriptionPopUp;
  private WarRegionEntity regionEntity;
  private GameObject loaded;
  public static Wars currentWar;
  private int? selectedSector;

  private void Awake()
  {
    this.LoadNew((int) GameStateManager.inst.GameState.currentWars[WarsSceneController.currentWar].region);
  }

  public void LoadNew(int number) => this.StartCoroutine(this.LoadNewAsync(number));

  private IEnumerator LoadNewAsync(int number)
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    WarsSceneController warsSceneController = this;
    AsyncOperationHandle<GameObject> result;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      warsSceneController.loaded = result.Result;
      warsSceneController.regionEntity = warsSceneController.loaded.GetComponent<WarRegionEntity>();
      warsSceneController.regionEntity.controller = warsSceneController;
      warsSceneController.Repaint();
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    result = Addressables.InstantiateAsync((object) $"WarMap{number}");
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) result;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void DeselectSector() => this.OnSectorPress(new int?());

  public void OnSectorPress(int? number)
  {
    int? selectedSector = this.selectedSector;
    int? nullable = number;
    if (selectedSector.GetValueOrDefault() == nullable.GetValueOrDefault() & selectedSector.HasValue == nullable.HasValue)
      number = new int?();
    this.selectedSector = number;
    if (!GameStateManager.inst.GameState.currentWars[WarsSceneController.currentWar].PlayersSide(GameStateManager.inst.GameState).HasValue)
      this.selectedSector = new int?();
    this.Repaint();
  }

  private void Repaint()
  {
    this.canvas.SetActive(true);
    GameState gameState = GameStateManager.inst.GameState;
    GameRules gameRules = GameStateManager.inst.GameRules;
    WarInfo currentWar = gameState.currentWars[WarsSceneController.currentWar];
    WarPhysicalRegionInfo warRegion = gameRules.warRegions[currentWar.region];
    this.sectorPanel.SetActive(this.selectedSector.HasValue);
    if (this.selectedSector.HasValue)
      this.sectorPanelController.SwitchSector(this.selectedSector.Value);
    this.warTitle.text = LanguageManager.inst["wars", "war" + WarsSceneController.currentWar.ToString()];
    this.firstSideTitle.text = LanguageManager.inst["war_sides_names", $"war_{WarsSceneController.currentWar.ToString()}_side1"];
    this.secondSideTitle.text = LanguageManager.inst["war_sides_names", $"war_{WarsSceneController.currentWar.ToString()}_side2"];
    float num1 = (float) WarsUtils.GetTotalWarControl(gameState, WarsSceneController.currentWar) / 100f;
    this.firstSideControl.ChangeValue(new Vector2(1f - num1, 0.0f));
    this.firstSideControlPercent.ChangeValue(1f - num1);
    this.secondSideControl.ChangeValue(new Vector2(num1, 0.0f));
    this.secondSideControlPercent.ChangeValue(num1);
    float warControlChange = StatisticUtils.GetLastTotalWarControlChange(gameState, gameRules, WarsSceneController.currentWar);
    if ((double) warControlChange != 0.0)
    {
      this.firstSideControlPopUp.ChangeText($"{(ValueType) (float) -(double) warControlChange:+#;-#;0}", string.Empty);
      this.secondSideControlPopUp.ChangeText($"{warControlChange:+#;-#;0}", string.Empty);
    }
    else
    {
      this.firstSideControlPopUp.ChangeText(string.Empty, string.Empty);
      this.secondSideControlPopUp.ChangeText(string.Empty, string.Empty);
    }
    int? nullable = currentWar.PlayersSide(gameState);
    if (nullable.HasValue)
    {
      int side = nullable.Value;
      this.subSidesPanel.SetActive(true);
      this.selectedSideTitle.text = LanguageManager.inst["war_sides_names", $"war_{WarsSceneController.currentWar.ToString()}_side{side}"];
      this.firstSubSideTitle.text = LanguageManager.inst["war_sides_names", $"war_{WarsSceneController.currentWar.ToString()}_side{side}_subside1"];
      this.secondSubSideTitle.text = LanguageManager.inst["war_sides_names", $"war_{WarsSceneController.currentWar.ToString()}_side{side}_subside2"];
      float num2 = (float) currentWar.GetSideBalance(side) / 100f;
      this.firstSubSideControl.ChangeValue(new Vector2(num2, 0.0f));
      this.firstSubSideControlPercent.ChangeValue(num2);
      this.secondSubSideControl.ChangeValue(new Vector2(1f - num2, 0.0f));
      this.secondSubSideControlPercent.ChangeValue(1f - num2);
      (string title, string description) sidesDescription = WarsUtils.GetSidesDescription(gameState, WarsSceneController.currentWar, side);
      this.sidesDescriptionPopUp.ChangeText(sidesDescription.description, sidesDescription.title);
    }
    else
      this.subSidesPanel.SetActive(false);
    foreach (WarsSceneController.FlagEntity flagEntity in this.flagEntities)
    {
      if (!flagEntity.isPlayersCountry && flagEntity.country == gameState.playerCountry)
        flagEntity.obj.SetActive(false);
      else
        flagEntity.obj.SetActive(flagEntity.side == 1 ? currentWar.firstSideSupporters.Contains(flagEntity.isPlayersCountry ? gameState.playerCountry : flagEntity.country) : currentWar.secondSideSupporters.Contains(flagEntity.isPlayersCountry ? gameState.playerCountry : flagEntity.country));
    }
    this.tutorialController.ChangeContext(new Dictionary<string, string>()
    {
      ["sectorSelected"] = this.selectedSector.HasValue.ToString()
    });
    this.upPanelController.Repaint();
    this.regionEntity.Repaint(gameState, WarsSceneController.currentWar, currentWar, this.selectedSector, warRegion.sectorsTypes);
  }

  [Serializable]
  public class FlagEntity
  {
    [SerializeField]
    public GameObject obj;
    [SerializeField]
    public Countries country;
    [SerializeField]
    public bool isPlayersCountry;
    [SerializeField]
    public int side = 1;
  }
}

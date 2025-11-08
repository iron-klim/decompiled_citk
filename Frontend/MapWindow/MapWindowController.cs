using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.Map;
using Frontend.UI;
using Frontend.UpPanel;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

#nullable disable
namespace Frontend.MapWindow;

public class MapWindowController : MonoBehaviour
{
  public List<WarEntity> wars;
  [SerializeField]
  private static int currentSpeed;
  [SerializeField]
  private static int lastSpeed;
  [SerializeField]
  private UpPanelController upPanelController;
  [SerializeField]
  private CountryInfoPanelController countryInfoPanelController;
  [SerializeField]
  private MapController mapController;
  private float timeToNextTick;
  [SerializeField]
  [Range(0.01f, 2f)]
  private float tickTime = 2f;
  [SerializeField]
  private ButtonsGroup speedButtons;

  public static void ResetGameSpeed()
  {
    MapWindowController.lastSpeed = MapWindowController.currentSpeed = 0;
  }

  public void SetPause(InputAction.CallbackContext context)
  {
    if (!context.performed || !this.CanRunTimeInMapScene)
      return;
    if (MapWindowController.currentSpeed == 0)
    {
      if (MapWindowController.lastSpeed == 0)
        MapWindowController.lastSpeed = 1;
      this.ChangeSpeedFromHotkeys(MapWindowController.lastSpeed);
    }
    else
      this.ChangeSpeedFromHotkeys(0);
  }

  public void ChangeSpeed(int newSpeed)
  {
    if (newSpeed == 0)
      MapWindowController.lastSpeed = MapWindowController.currentSpeed;
    MapWindowController.currentSpeed = newSpeed;
  }

  public void ChangeSpeedFromHotkeys(int newSpeed)
  {
    this.speedButtons.Selected = newSpeed;
    if (newSpeed <= 0)
      return;
    this.countryInfoPanelController.Close();
  }

  public void SpeedUp(InputAction.CallbackContext context)
  {
    if (!context.performed)
      return;
    this.ChangeSpeedFromHotkeys(Mathf.Clamp(MapWindowController.currentSpeed + 1, 0, 3));
  }

  public void SpeedDown(InputAction.CallbackContext context)
  {
    if (!context.performed)
      return;
    this.ChangeSpeedFromHotkeys(Mathf.Clamp(MapWindowController.currentSpeed - 1, 0, 3));
  }

  private void Start()
  {
    this.upPanelController.onHighlightCountries.AddListener(new UnityAction<HashSet<Countries>>(this.mapController.SetHighLightedCountries));
    this.Repaint(true);
    if (MapWindowController.currentSpeed == 0)
      return;
    this.ChangeSpeedFromHotkeys(MapWindowController.currentSpeed);
  }

  private bool CanRunTimeInMapScene
  {
    get
    {
      return GameStateManager.inst.GameState.currentEventsIds.Count == 0 && GlobalTimeManager.inst.CanRunTime();
    }
  }

  private void Update()
  {
    if (!this.CanRunTimeInMapScene)
      return;
    this.timeToNextTick += Time.deltaTime * (float) MapWindowController.currentSpeed;
    if ((double) this.timeToNextTick < (double) this.tickTime)
      return;
    this.timeToNextTick = 0.0f;
    this.TimeTick();
  }

  private void TimeTick()
  {
    this.Repaint(TickUtils.ProcessTick(GameStateManager.inst.GameState, GameStateManager.inst.GameScenario, GameStateManager.inst.GameRules));
  }

  private void RepaintWars()
  {
    foreach (WarEntity war in this.wars)
      war.Repaint();
  }

  public void Repaint(bool needToRepaintEverything)
  {
    this.RepaintWars();
    this.upPanelController.Repaint();
    if (needToRepaintEverything)
    {
      this.mapController.Repaint();
      this.countryInfoPanelController.Repaint();
    }
    SteamStatusUtils.SetDynamicSteamStatus(GameStateManager.inst.GameState);
    DiscordManager.inst.SetDynamicStatus(GameStateManager.inst.GameState);
  }

  private void OnDestroy()
  {
    this.upPanelController.onHighlightCountries.RemoveListener(new UnityAction<HashSet<Countries>>(this.mapController.SetHighLightedCountries));
  }
}

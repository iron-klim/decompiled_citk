using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Backend.OtherUtils;
using Frontend.UI;
using Frontend.UpPanel;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Frontend.HighCouncil;

public class HighCouncilWindowController : MonoBehaviour
{
  [SerializeField]
  private UpPanelController upPanelController;
  [SerializeField]
  private GameObject diagramPopUpPos;
  [SerializeField]
  private DiagramController diagramController;
  [SerializeField]
  private HighCouncilPanelController highCouncilPanelController;

  private void Start() => this.Repaint();

  private void Repaint()
  {
    GameState gameState = GameStateManager.inst.GameState;
    GameRules gameRules = GameStateManager.inst.GameRules;
    Dictionary<Factions, int> source = new Dictionary<Factions, int>();
    Dictionary<Factions, int> places = source;
    gameState.GetDisplayableParliamentState(places);
    this.diagramController.Repaint(source.OrderBy<KeyValuePair<Factions, int>, Factions>((Func<KeyValuePair<Factions, int>, Factions>) (pair => pair.Key)).Select<KeyValuePair<Factions, int>, float>((Func<KeyValuePair<Factions, int>, float>) (pair => (float) pair.Value)).ToArray<float>(), gameRules.factionsColors.OrderBy<KeyValuePair<Factions, (byte, byte, byte)>, Factions>((Func<KeyValuePair<Factions, (byte, byte, byte)>, Factions>) (pair => pair.Key)).Select<KeyValuePair<Factions, (byte, byte, byte)>, Color>((Func<KeyValuePair<Factions, (byte, byte, byte)>, Color>) (pair => pair.Value.FromTupleToColor())).ToArray<Color>());
    this.upPanelController.Repaint();
    this.highCouncilPanelController.Repaint();
  }

  public void Ban(Factions faction)
  {
    HighCouncilUtils.ChangeFactionBanState(GameStateManager.inst.GameState, faction, FactionState.FactionBanState.Banned);
    this.Repaint();
  }

  public void UnBan(Factions faction)
  {
    HighCouncilUtils.ChangeFactionBanState(GameStateManager.inst.GameState, faction, FactionState.FactionBanState.Legal);
    this.Repaint();
  }

  public void Support(Factions faction)
  {
    HighCouncilUtils.ChangeFactionSupportState(GameStateManager.inst.GameState, faction, true);
    this.Repaint();
  }

  public void StopSupport(Factions faction)
  {
    HighCouncilUtils.ChangeFactionSupportState(GameStateManager.inst.GameState, faction, false);
    this.Repaint();
  }

  public void Investigate()
  {
    HighCouncilUtils.ProcessInvestigateButton(GameStateManager.inst.GameState);
  }

  public void SectorSelectionChanged(int sector)
  {
    if (sector == -1)
      PopUpWindowManager.inst.Hide((MonoBehaviour) this);
    else
      PopUpWindowManager.inst.Show(HighCouncilUtils.GetCurrentFactionName(GameStateManager.inst.GameState, (Factions) sector), string.Empty, (MonoBehaviour) this, new Vector3?(this.diagramPopUpPos.transform.position));
  }
}

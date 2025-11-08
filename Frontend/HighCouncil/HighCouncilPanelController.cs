using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Frontend.HighCouncil;

public class HighCouncilPanelController : MonoBehaviour
{
  [SerializeField]
  private GameObject investigateButton;
  [SerializeField]
  private GameObject investigateButtonDisabled;
  [SerializeField]
  private HighCouncilEntity[] entities;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private UnityEvent<Factions> banAction;
  [SerializeField]
  private UnityEvent<Factions> unbanAction;
  [SerializeField]
  private UnityEvent<Factions> supportAction;
  [SerializeField]
  private UnityEvent<Factions> stopSupportAction;
  [SerializeField]
  private UnityEvent investigateAction;
  [SerializeField]
  private GameObject highCouncilPanelSystem;
  [SerializeField]
  private bool isDisplayed;
  [SerializeField]
  private bool displayActions = true;

  public void ChangeDisplayState(bool state)
  {
    this.isDisplayed = state;
    this.Repaint();
  }

  public void Ban(Factions faction) => this.banAction?.Invoke(faction);

  public void UnBan(Factions faction) => this.unbanAction?.Invoke(faction);

  public void Support(Factions faction) => this.supportAction?.Invoke(faction);

  public void StopSupport(Factions faction) => this.stopSupportAction?.Invoke(faction);

  public void Investigate() => this.investigateAction?.Invoke();

  public void Repaint()
  {
    if (!this.isDisplayed)
    {
      this.highCouncilPanelSystem.SetActive(false);
    }
    else
    {
      this.highCouncilPanelSystem.SetActive(true);
      GameState gameState = GameStateManager.inst.GameState;
      this.header.text = HighCouncilUtils.GetCurrentHighCounciName(gameState);
      Dictionary<Factions, int> dictionary = new Dictionary<Factions, int>();
      gameState.GetDisplayableParliamentState(dictionary);
      Factions leadingFaction = HighCouncilUtils.GetLeadingFaction(gameState);
      dictionary.Sum<KeyValuePair<Factions, int>>((Func<KeyValuePair<Factions, int>, int>) (pair => pair.Value));
      for (int key = 0; key < this.entities.Length; ++key)
        this.entities[key].Repaint(dictionary[(Factions) key], leadingFaction == (Factions) key, this.displayActions, this, gameState);
      this.InvestigationRepaint(gameState, this.displayActions);
    }
  }

  private void InvestigationRepaint(GameState gameState, bool displayActions)
  {
    (bool status, string desc, string header) investigateButtonState = HighCouncilUtils.GetInvestigateButtonState(gameState);
    if (displayActions)
    {
      if (investigateButtonState.status)
      {
        this.investigateButton.SetActive(true);
        this.investigateButtonDisabled.SetActive(false);
        this.investigateButton.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(investigateButtonState.desc, investigateButtonState.header);
      }
      else
      {
        this.investigateButton.SetActive(false);
        this.investigateButtonDisabled.SetActive(true);
        this.investigateButtonDisabled.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(investigateButtonState.desc, investigateButtonState.header);
      }
    }
    else
    {
      this.investigateButton.SetActive(false);
      this.investigateButtonDisabled.SetActive(false);
    }
  }
}

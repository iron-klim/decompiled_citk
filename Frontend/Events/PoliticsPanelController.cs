using Backend.Gamedesign;
using Backend.Managers;
using Frontend.PoliticsWindow;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Frontend.Events;

public class PoliticsPanelController : MonoBehaviour
{
  [SerializeField]
  private Sprite[] positions;
  [SerializeField]
  private List<GameObject> politicsEntities;
  [SerializeField]
  private GameObject politicianDetailsSystem;
  [SerializeField]
  private GameObject politicianListSystem;
  [SerializeField]
  private PoliticEntity politicEntity;
  [SerializeField]
  private DetailedPoliticWindowController detailedPoliticWindow;
  private Characters? selectedPolitician;
  private bool selectedDetailedPoliticWindow;
  private bool isDisplayed;

  public void ChangeDisplayState(bool state)
  {
    this.selectedDetailedPoliticWindow = false;
    this.isDisplayed = state;
    this.Repaint();
  }

  public void Repaint()
  {
    if (!this.isDisplayed)
    {
      this.politicianDetailsSystem.SetActive(false);
      this.politicianListSystem.SetActive(false);
    }
    else
    {
      this.politicianListSystem.SetActive(true);
      this.RepaintPoliticians();
      this.RepaintSelectedPolitican();
    }
  }

  private void RepaintPoliticians()
  {
    GameState gameState = GameStateManager.inst.GameState;
    PoliticComparer politicComparer = new PoliticComparer();
    IEnumerable<KeyValuePair<Characters, CharacterInfo>> source = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (keyValue => keyValue.Value.status == CharacterInfo.PoliticStatus.Alive));
    Frontend.Utils.Utils.PopulateList(this.politicsEntities, source.Count<KeyValuePair<Characters, CharacterInfo>>());
    int index = 0;
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in source)
    {
      GameObject politicsEntity = this.politicsEntities[index];
      politicsEntity.SetActive(true);
      this.RepaintPolitician(gameState, politicsEntity, keyValuePair.Key, keyValuePair.Value);
      ++index;
    }
    for (; index < this.politicsEntities.Count; ++index)
      this.politicsEntities[index].SetActive(false);
  }

  private void RepaintPolitician(
    GameState gameState,
    GameObject gameObject,
    Characters currentCharacter,
    CharacterInfo currentInfo)
  {
    // ISSUE: unable to decompile the method.
  }

  private void RepaintSelectedPolitican()
  {
    if (this.selectedPolitician.HasValue)
    {
      this.politicianDetailsSystem.SetActive(true);
      if (this.selectedDetailedPoliticWindow)
      {
        this.politicEntity.gameObject.SetActive(false);
        this.detailedPoliticWindow.gameObject.SetActive(true);
        this.detailedPoliticWindow.ChangeCharacter(this.selectedPolitician.Value);
      }
      else
      {
        this.politicEntity.gameObject.SetActive(true);
        this.detailedPoliticWindow.gameObject.SetActive(false);
        this.politicEntity.Repaint(true, this.selectedPolitician.Value, new Characters?());
      }
    }
    else
      this.politicianDetailsSystem.SetActive(false);
  }

  public void ChangeSelectedWindow()
  {
    this.selectedDetailedPoliticWindow = !this.selectedDetailedPoliticWindow;
    this.Repaint();
  }

  public void OnSelectedPolitician(Characters character)
  {
    this.selectedDetailedPoliticWindow = false;
    this.selectedPolitician = new Characters?(character);
    this.Repaint();
  }

  public void OnDeselectedPolitician()
  {
    this.selectedDetailedPoliticWindow = false;
    this.selectedPolitician = new Characters?();
    this.Repaint();
  }
}

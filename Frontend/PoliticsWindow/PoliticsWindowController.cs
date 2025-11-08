using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.Tutorial;
using Frontend.UI;
using Frontend.UpPanel;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Frontend.PoliticsWindow;

public class PoliticsWindowController : MonoBehaviour
{
  [SerializeField]
  private TutorialController tutorialController;
  [SerializeField]
  private UpPanelController upPanelController;
  [SerializeField]
  private ButtonsGroup sortingGroup;
  [SerializeField]
  private ButtonsGroupMultiSelection filterGroup;
  [SerializeField]
  private ButtonsGroupMultiSelection factionGroup;
  [SerializeField]
  private PositionChangeWindowController positionChangeWindowController;
  [SerializeField]
  private DetailedPoliticWindowController detailedPoliticWindowController;
  public Sprite[] traits;
  public Sprite[] positions;
  [SerializeField]
  private List<PoliticEntity> entities = new List<PoliticEntity>();
  private Characters? selectedCharacter;

  private void Start()
  {
    this.selectedCharacter = new Characters?();
    this.Repaint();
  }

  public void ConspiraciesWindowOpen()
  {
    this.tutorialController.ChangeContext(new Dictionary<string, string>()
    {
      {
        "conspiraciesWindow",
        "true"
      }
    });
  }

  public void ConspiraciesWindowHide()
  {
    this.tutorialController.ChangeContext((Dictionary<string, string>) null);
    this.Repaint();
  }

  public void DetailedWindowHide()
  {
    this.detailedPoliticWindowController.gameObject.SetActive(false);
    this.tutorialController.ChangeContext((Dictionary<string, string>) null);
    this.Repaint();
  }

  public void PoliticDeselect()
  {
    this.selectedCharacter = new Characters?();
    this.Repaint();
  }

  public void PoliticPress(Characters character)
  {
    int num = (int) character;
    Characters? selectedCharacter = this.selectedCharacter;
    int valueOrDefault = (int) selectedCharacter.GetValueOrDefault();
    if (num == valueOrDefault & selectedCharacter.HasValue)
    {
      this.PoliticDeselect();
    }
    else
    {
      this.selectedCharacter = new Characters?(character);
      this.Repaint();
    }
  }

  public void PoliticPositionsButtonsPress(Characters character)
  {
    this.positionChangeWindowController.gameObject.SetActive(true);
    this.positionChangeWindowController.SetCharacter(character);
    this.tutorialController.ChangeContext(new Dictionary<string, string>()
    {
      {
        "positionWindow",
        "true"
      }
    });
  }

  public void PoliticPositionsWindowClosed()
  {
    this.tutorialController.ChangeContext((Dictionary<string, string>) null);
    this.Repaint();
  }

  public void PoliticMoreInfoButtonPress(Characters character)
  {
    this.detailedPoliticWindowController.gameObject.SetActive(true);
    this.detailedPoliticWindowController.ChangeCharacter(character);
    this.tutorialController.ChangeContext(new Dictionary<string, string>()
    {
      {
        "detailedWindow",
        "true"
      }
    });
  }

  public void PoliticMouseEnter(Characters character)
  {
  }

  public void PoliticMouseExit(Characters character)
  {
  }

  private void PopulateEntities(int count)
  {
    while (count > this.entities.Count)
      this.entities.Add(UnityEngine.Object.Instantiate<GameObject>(this.entities[0].gameObject, Vector3.zero, Quaternion.identity, this.entities[0].transform.parent).GetComponent<PoliticEntity>());
  }

  public void Repaint()
  {
    GameState gameState = GameStateManager.inst.GameState;
    PoliticComparer politicComparer = new PoliticComparer();
    IEnumerable<KeyValuePair<Characters, CharacterInfo>> source1 = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (keyValue => keyValue.Value.status == CharacterInfo.PoliticStatus.Alive));
    foreach (int num in this.filterGroup.Selected)
    {
      switch (num)
      {
        case 1:
          source1 = source1.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => gameState.politicPositions[pol.Key].HasValue));
          continue;
        case 2:
          source1 = source1.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => gameState.conspiracies.Any<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (consp => consp.GetVisibilityStatus(gameState) && consp.members.Contains(pol.Key)))));
          continue;
        case 3:
          source1 = source1.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => gameState.conspiracies.All<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (consp =>
          {
            if (!consp.GetVisibilityStatus(gameState) || !consp.members.Contains(pol.Key))
              return true;
            Characters? conspiracyPoliticTarget = consp.conspiracyPoliticTarget;
            Characters gameCharacter = gameState.gameCharacter;
            return !(conspiracyPoliticTarget.GetValueOrDefault() == gameCharacter & conspiracyPoliticTarget.HasValue);
          }))));
          continue;
        case 4:
          source1 = source1.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => gameState.politBuro.Contains(pol.Key)));
          continue;
        default:
          continue;
      }
    }
    foreach (int num in this.factionGroup.Selected)
    {
      int selectedFaction = num;
      source1 = source1.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => PoliticUtils.GetFactionFromPolitician(pol.Value) == (Factions) selectedFaction));
    }
    switch (this.sortingGroup.Selected)
    {
      case 0:
        source1 = (IEnumerable<KeyValuePair<Characters, CharacterInfo>>) source1.OrderByDescending<KeyValuePair<Characters, CharacterInfo>, (Characters, CharacterInfo)>((Func<KeyValuePair<Characters, CharacterInfo>, (Characters, CharacterInfo)>) (pair => (pair.Key, pair.Value)), (IComparer<(Characters, CharacterInfo)>) politicComparer);
        break;
      case 1:
        source1 = (IEnumerable<KeyValuePair<Characters, CharacterInfo>>) source1.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Key != gameState.gameCharacter)).OrderByDescending<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pair => pair.Key.GetRelationsTo(gameState.gameCharacter, gameState, GameStateManager.inst.GameRules)));
        break;
      case 2:
        source1 = (IEnumerable<KeyValuePair<Characters, CharacterInfo>>) source1.OrderByDescending<KeyValuePair<Characters, CharacterInfo>, int>((Func<KeyValuePair<Characters, CharacterInfo>, int>) (pair => pair.Value.charLevel[CharacterInfo.PoliticCharacteristic.Thrift]));
        break;
      case 3:
        source1 = (IEnumerable<KeyValuePair<Characters, CharacterInfo>>) source1.OrderByDescending<KeyValuePair<Characters, CharacterInfo>, int>((Func<KeyValuePair<Characters, CharacterInfo>, int>) (pair => pair.Value.charLevel[CharacterInfo.PoliticCharacteristic.Intrigue]));
        break;
      case 4:
        source1 = (IEnumerable<KeyValuePair<Characters, CharacterInfo>>) source1.OrderByDescending<KeyValuePair<Characters, CharacterInfo>, int>((Func<KeyValuePair<Characters, CharacterInfo>, int>) (pair => pair.Value.charLevel[CharacterInfo.PoliticCharacteristic.Diplomacy]));
        break;
    }
    IEnumerable<Characters> source2 = source1.Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pair => pair.Key));
    this.PopulateEntities(source2.Count<Characters>());
    int index = 0;
    foreach (Characters characters in source2)
    {
      PoliticEntity entity = this.entities[index];
      int currentCharacter = (int) characters;
      Characters? selectedCharacter1 = this.selectedCharacter;
      Characters? selectedCharacter2 = new Characters?((Characters) ((int) selectedCharacter1 ?? (int) gameState.gameCharacter));
      int num1 = (int) characters;
      selectedCharacter1 = this.selectedCharacter;
      int valueOrDefault = (int) selectedCharacter1.GetValueOrDefault();
      int num2 = num1 == valueOrDefault & selectedCharacter1.HasValue ? 1 : 0;
      entity.Repaint(true, (Characters) currentCharacter, selectedCharacter2, num2 != 0);
      ++index;
    }
    for (; index < this.entities.Count; ++index)
      this.entities[index].Repaint(false, Characters.CustomCharacter, new Characters?(Characters.CustomCharacter));
    this.upPanelController.Repaint();
  }
}

using Backend.Gamedesign;
using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Doctrines;

public class DoctrineEntity : MonoBehaviour
{
  public AbstractDoctrine.DoctrineBranchType branch;
  public int number;
  [SerializeField]
  private Sprite[] factionsSprites;
  [SerializeField]
  private List<GameObject> factionIcons;
  [SerializeField]
  private Button buttonChecked;
  [SerializeField]
  private Button buttonUnchecked;
  [SerializeField]
  private ColorBlock normalColors;
  [SerializeField]
  private ColorBlock deactivatedColor;
  [SerializeField]
  private DoctrineSceneLocalController controller;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private GameObject checkedIco;
  [SerializeField]
  private GameObject selectedFrame;
  [SerializeField]
  private Button button;

  private void Awake() => this.controller.branches[this.branch].nodes[this.number] = this;

  public void Press() => this.controller.Press(this.branch, this.number);

  private void CheckButtonPress() => this.controller.CheckButtonPress(this.branch, this.number);

  public void Repaint(
    bool displayed,
    string text,
    bool isSelected,
    bool isChecked,
    bool canBeApplied,
    bool checkButtonDisplayed,
    bool isCheckButtonChecked,
    List<Factions> displayedFactions)
  {
    this.gameObject.SetActive(displayed);
    if (!displayed)
      return;
    this.header.text = text;
    this.selectedFrame.SetActive(isSelected);
    this.checkedIco.SetActive(isChecked);
    this.button.interactable = true;
    this.button.colors = canBeApplied | isChecked ? this.normalColors : this.deactivatedColor;
    this.button.targetGraphic.color = this.button.colors.normalColor;
    this.buttonChecked.gameObject.SetActive(checkButtonDisplayed & isCheckButtonChecked);
    this.buttonUnchecked.gameObject.SetActive(checkButtonDisplayed && !isCheckButtonChecked);
    this.buttonChecked.onClick.RemoveAllListeners();
    this.buttonUnchecked.onClick.RemoveAllListeners();
    this.buttonChecked.onClick.AddListener(new UnityAction(this.CheckButtonPress));
    this.buttonUnchecked.onClick.AddListener(new UnityAction(this.CheckButtonPress));
    Frontend.Utils.Utils.PopulateList(this.factionIcons, this.factionsSprites.Length);
    for (int index = 0; index < this.factionIcons.Count; ++index)
    {
      if (index < this.factionsSprites.Length)
      {
        this.factionIcons[index].SetActive(displayedFactions.Contains((Factions) index));
        this.factionIcons[index].GetComponent<Image>().sprite = this.factionsSprites[index];
        this.factionIcons[index].GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(HighCouncilUtils.GetCurrentFactionName(GameStateManager.inst.GameState, (Factions) index), string.Empty);
      }
      else
        this.factionIcons[index].SetActive(false);
    }
  }
}

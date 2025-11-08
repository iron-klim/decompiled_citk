using Backend.Gamedesign;
using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.SceneLoadManagement;
using Frontend.Science;
using Frontend.UI.Buttons;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Decisions;

public class DecisionsEntity : MonoBehaviour
{
  [SerializeField]
  private GameObject transitionOn;
  [SerializeField]
  private GameObject transitionOff;
  [SerializeField]
  private string effectsColorCode = "#E7C14A";
  [SerializeField]
  private DecisionsWindowController controller;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private TextMeshProUGUI mainText;
  [SerializeField]
  private Image iconImage;
  [SerializeField]
  private GameObject acceptButton;
  [SerializeField]
  private GameObject notAciveButton;
  [SerializeField]
  private TextMeshProUGUI acceptButtonText;
  [SerializeField]
  private TextMeshProUGUI notActiveButtonText;
  [SerializeField]
  private Button openScienceButton;
  [SerializeField]
  private Button openModifButton;
  [SerializeField]
  private AdvancedButton checkbox;
  public int number = -1;

  public void Repaint(
    DecisionClass decisionClass,
    bool isChecked,
    bool isAltButtonName,
    string textHeader,
    string textMain,
    string textEffects,
    Sprite icon,
    bool buttonActive,
    bool alreadyAccepted,
    (ScienceTree scienceTree, int technologyId)? associatedScience,
    int? associatedModifId,
    bool inTransition,
    bool supportTransition,
    DateTime? acceptDate)
  {
    this.gameObject.SetActive(true);
    this.acceptButton.SetActive(buttonActive && !alreadyAccepted);
    this.notAciveButton.SetActive(!buttonActive && !alreadyAccepted);
    string str1 = isAltButtonName ? "_Alt" : "";
    this.acceptButtonText.text = LanguageManager.inst["decisions_window", $"button_{decisionClass}_True{str1}"];
    this.notActiveButtonText.text = LanguageManager.inst["decisions_window", $"button_{decisionClass}_False{str1}"];
    this.header.text = textHeader;
    if ((UnityEngine.Object) this.mainText != (UnityEngine.Object) null)
      this.mainText.text = $"{textMain}\n<color={this.effectsColorCode}>{textEffects}</color>";
    if ((UnityEngine.Object) this.iconImage != (UnityEngine.Object) null)
      this.iconImage.sprite = icon;
    if (associatedScience.HasValue)
    {
      this.openScienceButton.gameObject.SetActive(true);
      this.openScienceButton.onClick.RemoveAllListeners();
      this.openScienceButton.onClick.AddListener((UnityAction) (() => this.OpenAssociatedScience(associatedScience.Value.scienceTree, associatedScience.Value.technologyId)));
    }
    else
      this.openScienceButton.gameObject.SetActive(false);
    if (associatedModifId.HasValue)
    {
      this.openModifButton.gameObject.SetActive(true);
      this.openModifButton.onClick.RemoveAllListeners();
      this.openModifButton.onClick.AddListener((UnityAction) (() => this.OpenAssociatedModificator(associatedModifId.Value)));
    }
    else
      this.openModifButton.gameObject.SetActive(false);
    this.checkbox.interactable = !isChecked;
    this.checkbox.onClick.RemoveAllListeners();
    this.checkbox.onClick.AddListener(new UnityAction(this.Check));
    this.checkbox.m_OnNonInteractableClick.RemoveAllListeners();
    this.checkbox.m_OnNonInteractableClick.AddListener(new UnityAction(this.Check));
    if (supportTransition)
    {
      this.transitionOn.SetActive(inTransition);
      this.transitionOff.SetActive(!inTransition);
      SimplePopUpShowerWithUpdate component1 = this.transitionOn.GetComponent<SimplePopUpShowerWithUpdate>();
      SimplePopUpShowerWithUpdate component2 = this.transitionOff.GetComponent<SimplePopUpShowerWithUpdate>();
      if (acceptDate.HasValue)
      {
        component1.enabled = true;
        component2.enabled = true;
        SimplePopUpShowerWithUpdate showerWithUpdate1 = component1;
        string format1 = LanguageManager.inst["decisions_window", "transit_decision_in_progress"];
        DateTime dateTime = acceptDate.Value;
        string str2 = dateTime.ToString("dd.MM.yyyy");
        string newText1 = string.Format(format1, (object) str2);
        string empty1 = string.Empty;
        showerWithUpdate1.ChangeText(newText1, empty1);
        SimplePopUpShowerWithUpdate showerWithUpdate2 = component2;
        string format2 = LanguageManager.inst["decisions_window", "transit_decision"];
        dateTime = acceptDate.Value;
        string str3 = dateTime.ToString("dd.MM.yyyy");
        string newText2 = string.Format(format2, (object) str3);
        string empty2 = string.Empty;
        showerWithUpdate2.ChangeText(newText2, empty2);
      }
      else
      {
        component1.enabled = false;
        component2.enabled = false;
      }
    }
    else
    {
      this.transitionOn.SetActive(false);
      this.transitionOff.SetActive(false);
    }
  }

  private void Check() => this.controller.CheckDecision(this.number);

  public void Press() => this.controller.PressDecision(this.number);

  public void MouseEnter() => this.controller.MouseEnterDecision(this.number);

  public void MouseExit() => this.controller.MouseExitDecision(this.number);

  private void OpenAssociatedScience(ScienceTree scienceTree, int technologyId)
  {
    ScieneLocalWindowController.SetSelectedTechnology(scienceTree, technologyId);
    SceneLoadManager.inst.LoadScene(7, displayAnimation: false);
  }

  private void OpenAssociatedModificator(int modificatorId)
  {
    this.controller.FilterModificators(modificatorId);
  }

  public void ChangeCollapseState() => this.controller.ChangeDecisionCollapseState(this.number);
}

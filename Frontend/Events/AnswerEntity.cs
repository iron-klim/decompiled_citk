using Backend.Managers;
using Frontend.ButtonActions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Events;

public class AnswerEntity : MonoBehaviour
{
  [SerializeField]
  private Button button;
  [SerializeField]
  private TextMeshProUGUI textMesh;
  public int number;
  [SerializeField]
  private EventsWindowController controller;
  [SerializeField]
  private GameObject conditionsGreen;
  [SerializeField]
  private GameObject conditionsRed;
  [SerializeField]
  private GameObject conditionsGrey;
  [SerializeField]
  private SimplePopUpShowerWithUpdate descriptionPopUp;
  [SerializeField]
  private SimplePopUpShowerWithUpdate conditionsGreenPopUp;
  [SerializeField]
  private SimplePopUpShowerWithUpdate conditionsRedPopUp;

  public void Press() => this.controller.OnAnswerPress(this.number);

  public void Repaint(
    bool isActive,
    Color textColor,
    string text,
    string textTag,
    bool isInteractable,
    bool displayConditions,
    string conditionsText,
    string description)
  {
    this.textMesh.enabled = false;
    this.gameObject.SetActive(isActive);
    if (!isActive)
      return;
    this.textMesh.text = $"<{textTag}>{text}</{textTag}>";
    this.textMesh.fontSize = (float) ResolutionManager.inst.CurrentEventFontSize;
    this.textMesh.color = textColor;
    this.textMesh.enabled = true;
    this.textMesh.ForceMeshUpdate(false, false);
    this.button.interactable = true;
    this.button.interactable = isInteractable;
    if (string.IsNullOrEmpty(description))
    {
      this.descriptionPopUp.enabled = false;
    }
    else
    {
      this.descriptionPopUp.enabled = true;
      this.descriptionPopUp.ChangeText(description, string.Empty);
    }
    if (!displayConditions)
    {
      this.conditionsGreen.SetActive(false);
      this.conditionsRed.SetActive(false);
      this.conditionsGrey.SetActive(true);
    }
    else if (isInteractable)
    {
      this.conditionsGreen.SetActive(true);
      this.conditionsRed.SetActive(false);
      this.conditionsGrey.SetActive(false);
      this.conditionsGreenPopUp.ChangeText(conditionsText, string.Empty);
    }
    else
    {
      this.conditionsGreen.SetActive(false);
      this.conditionsRed.SetActive(true);
      this.conditionsGrey.SetActive(false);
      this.conditionsRedPopUp.ChangeText(conditionsText, string.Empty);
    }
  }
}

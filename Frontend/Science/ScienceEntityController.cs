using Frontend.ButtonActions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Science;

public class ScienceEntityController : MonoBehaviour
{
  [SerializeField]
  private ScieneLocalWindowController controller;
  [SerializeField]
  private ColorBlock colorsForCompleteResearch;
  [SerializeField]
  private ColorBlock colorsForAvalibleResearch;
  [SerializeField]
  private ColorBlock colorsForNotAvalibleResearch;
  [SerializeField]
  private Slider progressBar;
  [SerializeField]
  private Image image;
  [SerializeField]
  private Image selectedBackground;
  [SerializeField]
  private Button button;
  [SerializeField]
  private int scieneNumber;
  [SerializeField]
  private GameObject researchNumberPanel;
  [SerializeField]
  private TextMeshProUGUI researchNumber;

  public void Pressed() => this.controller.ScienceEntityPressed(this.scieneNumber);

  public void Repaint(
    ScienceEntityController.ScienceEntityState state,
    Sprite iconSprite,
    float progress,
    bool selected,
    int? researchNumberInQueue,
    string displayedName)
  {
    if (researchNumberInQueue.HasValue)
    {
      this.researchNumberPanel.SetActive(true);
      this.researchNumber.text = researchNumberInQueue.Value.ToString();
    }
    else
      this.researchNumberPanel.SetActive(false);
    switch (state)
    {
      case ScienceEntityController.ScienceEntityState.Completed:
        this.progressBar.gameObject.SetActive(true);
        this.progressBar.value = 1f;
        this.button.colors = this.colorsForCompleteResearch;
        break;
      case ScienceEntityController.ScienceEntityState.Avalible:
        this.progressBar.gameObject.SetActive(false);
        this.button.colors = this.colorsForAvalibleResearch;
        break;
      case ScienceEntityController.ScienceEntityState.Researching:
        this.progressBar.gameObject.SetActive(true);
        this.progressBar.value = progress;
        this.button.colors = this.colorsForAvalibleResearch;
        break;
      case ScienceEntityController.ScienceEntityState.NotAvalible:
        this.progressBar.gameObject.SetActive(false);
        this.button.colors = this.colorsForNotAvalibleResearch;
        break;
    }
    this.image.sprite = iconSprite;
    this.image.color = this.button.colors.normalColor;
    this.selectedBackground.enabled = selected;
    this.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(displayedName, string.Empty);
  }

  public enum ScienceEntityState
  {
    Completed,
    Avalible,
    Researching,
    NotAvalible,
  }
}

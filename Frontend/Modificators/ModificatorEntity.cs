using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.Decisions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Modificators;

public class ModificatorEntity : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI title;
  [SerializeField]
  private Image image;
  [SerializeField]
  private DecisionsWindowController controller;
  [SerializeField]
  private SimplePopUpShowerWithUpdate popUpEffectsFromModif;
  [SerializeField]
  private SimplePopUpShowerWithUpdate popUpEffectsOnModif;
  [SerializeField]
  private Button button;

  public void Repaint(
    bool isActive,
    string titleText,
    string descriptionOfEffectsFromModif,
    string descriptionOfEffectsOnModif,
    Sprite icon,
    bool onModifButtonCanBePressed,
    int id)
  {
    if (!isActive)
    {
      this.gameObject.SetActive(false);
    }
    else
    {
      this.gameObject.SetActive(true);
      this.title.text = titleText;
      this.image.sprite = icon;
      this.button.onClick.RemoveAllListeners();
      if (onModifButtonCanBePressed)
      {
        this.button.onClick.AddListener((UnityAction) (() => this.popUpEffectsOnModif.Hide()));
        this.button.onClick.AddListener((UnityAction) (() => this.controller.OnModificatorClick(id)));
        descriptionOfEffectsOnModif = $"{descriptionOfEffectsOnModif}\n{LanguageManager.inst["decisions_window", "press_to_open_decisions"]}";
      }
      this.popUpEffectsFromModif.ChangeText(descriptionOfEffectsFromModif, string.Empty);
      this.popUpEffectsOnModif.ChangeText(descriptionOfEffectsOnModif, string.Empty);
    }
  }
}

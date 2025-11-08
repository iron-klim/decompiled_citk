using Frontend.UI.Buttons;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Frontend.UI;

public class ButtonsGroupMultiSelection : MonoBehaviour
{
  [SerializeField]
  private bool selectionLimit;
  [SerializeField]
  private int selectionLimitValue;
  [SerializeField]
  private UnityEvent<List<int>> selectedButtonsChanged;
  [SerializeField]
  private AdvancedButton[] buttons;
  [SerializeField]
  private List<int> selected = new List<int>();

  public List<int> Selected
  {
    get => new List<int>((IEnumerable<int>) this.selected);
    set
    {
      this.selected = new List<int>((IEnumerable<int>) value);
      this.Repaint();
      this.selectedButtonsChanged.Invoke(new List<int>((IEnumerable<int>) this.selected));
    }
  }

  private void Awake() => this.Repaint();

  private void Repaint()
  {
    for (int index = 0; index < this.buttons.Length; ++index)
    {
      int currentIndex = index;
      this.buttons[index].interactable = !this.selected.Contains(index);
      this.buttons[index].onClick.RemoveAllListeners();
      this.buttons[index].onClick.AddListener((UnityAction) (() => this.OnButtonClicked(currentIndex)));
      this.buttons[index].m_OnNonInteractableClick.RemoveAllListeners();
      this.buttons[index].m_OnNonInteractableClick.AddListener((UnityAction) (() => this.OnButtonClicked(currentIndex)));
    }
  }

  private void OnButtonClicked(int i)
  {
    if (this.selected.Contains(i))
    {
      this.selected.Remove(i);
    }
    else
    {
      this.selected.Add(i);
      if (this.selectionLimit && this.selected.Count > this.selectionLimitValue)
        this.selected.RemoveAt(0);
    }
    this.Repaint();
    this.selectedButtonsChanged.Invoke(new List<int>((IEnumerable<int>) this.selected));
  }

  public void ChangeSelectedButtonsWithoutNotification(List<int> selected)
  {
    this.selected = new List<int>((IEnumerable<int>) selected);
    this.Repaint();
  }
}

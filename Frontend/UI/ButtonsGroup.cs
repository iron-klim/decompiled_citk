using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UI;

public class ButtonsGroup : MonoBehaviour
{
  [SerializeField]
  private UnityEvent<int> selectedButtonChanged;
  [SerializeField]
  private Button[] buttons;
  [SerializeField]
  private int selected;

  public int Selected
  {
    get => this.selected;
    set
    {
      this.selected = value;
      this.Repaint();
      this.selectedButtonChanged.Invoke(this.selected);
    }
  }

  private void Awake() => this.Repaint();

  private void Repaint()
  {
    for (int index = 0; index < this.buttons.Length; ++index)
      this.buttons[index].interactable = index != this.selected;
  }

  public void ChangeSelectedButton(int num) => this.Selected = num;

  public void ChangeSelectedButtonNoUpdate(int num)
  {
    this.selected = num;
    this.Repaint();
  }
}

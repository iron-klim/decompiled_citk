using UnityEngine;

#nullable disable
namespace Frontend.UIElement.Output;

public class StarsIndicator : MonoBehaviour
{
  [SerializeField]
  private int currentValue;

  public void ChangeValue(int newValue)
  {
    this.currentValue = newValue;
    for (int index = 0; index < this.transform.childCount; ++index)
      this.transform.GetChild(index).gameObject.SetActive(index < this.currentValue);
  }
}

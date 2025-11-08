using Frontend.ButtonActions;
using UnityEngine;

#nullable disable
namespace Frontend.WarsScene;

public class WarSectorEntity : MonoBehaviour
{
  [SerializeField]
  private WarRegionEntity controller;
  [SerializeField]
  private int number;
  [SerializeField]
  private GameObject agricultural;
  [SerializeField]
  private GameObject industry;
  private Color currentColor = Color.white;
  private bool isSelected;

  public void Press() => this.controller.OnSectorPress(this.number);

  public void Repaint(
    float control,
    bool isSelected,
    bool isAgricultural,
    bool isIndustry,
    string desc,
    string title)
  {
    this.isSelected = isSelected;
    SpriteRenderer component = this.GetComponent<SpriteRenderer>();
    Color color1 = new Color(Mathf.Clamp01(control), 1f, 1f, 1f);
    Color color2 = color1;
    component.color = color2;
    this.currentColor = color1;
    this.agricultural.SetActive(isAgricultural);
    this.industry.SetActive(isIndustry);
    if (isAgricultural)
    {
      this.agricultural.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(desc, title);
    }
    else
    {
      if (!isIndustry)
        return;
      this.industry.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(desc, title);
    }
  }

  private void Update()
  {
    if (!this.isSelected)
      return;
    this.GetComponent<SpriteRenderer>().color = new Color(this.currentColor.r, this.currentColor.g, (float) ((double) Mathf.Sin(Time.time * 10f) * 0.5 + 1.0), this.currentColor.a);
  }
}

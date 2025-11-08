using System;
using UnityEngine;

#nullable disable
namespace Frontend.DataStructures;

[Serializable]
public struct ButtonSettings
{
  public MonoBehaviour receiver;
  public int number;
  public bool sendCallbackOnPress;
  public bool sendCallbackOnEnter;
  public bool sendCallbackOnExit;
  public bool sendCallbackOnDrag;
  public bool sendCallbackOnOver;
  public bool sendCallbackOnUp;
  public ButtonSettings.ButtonState defaultState;
  public ButtonSettings.ButtonState pressedState;
  public ButtonSettings.ButtonState enteredState;

  [Serializable]
  public class ButtonState
  {
    public bool changeColor;
    [SerializeField]
    private Color color = Color.white;
    public bool changeTextColor;
    public Color textColor = Color.white;
    public bool changeSprite;
    public Sprite sprite;
    public bool changeText;
    public string text;
    [Range(-1f, 1000f)]
    public int inSound;
    [Range(-1f, 1000f)]
    public int outSound;
    public bool enaled;

    public Color ColorOfSprite => !this.changeColor ? Color.white : this.color;
  }
}

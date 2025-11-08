using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UI.Buttons;

[RequireComponent(typeof (AdvancedButtonEvents))]
public class AdvancedButton : Button
{
  [FormerlySerializedAs("onEnter")]
  [SerializeField]
  public AdvancedButton.ButtonTouchedEvent m_OnEnter = new AdvancedButton.ButtonTouchedEvent();
  [FormerlySerializedAs("onExit")]
  [SerializeField]
  public AdvancedButton.ButtonTouchedEvent m_OnExit = new AdvancedButton.ButtonTouchedEvent();
  [SerializeField]
  public Button.ButtonClickedEvent m_OnNonInteractableClick = new Button.ButtonClickedEvent();
  [SerializeField]
  public Button.ButtonClickedEvent m_OnRightButtonClick = new Button.ButtonClickedEvent();
  [SerializeField]
  private bool playMouseEnterSound = true;
  [SerializeField]
  private bool playMouseClickSound = true;
  [SerializeField]
  private bool playMouseErrorSoundOnClickIfNotInteractable = true;
  private AdvancedButtonEvents currentEventsButtonSystem;

  private void ProcessClickSound()
  {
    if (!this.IsActive())
      return;
    if (this.IsInteractable() && this.playMouseClickSound)
    {
      NoiseController.inst.Switch(2);
    }
    else
    {
      if (this.IsInteractable() || !this.playMouseErrorSoundOnClickIfNotInteractable)
        return;
      NoiseController.inst.Switch(3);
    }
  }

  private AdvancedButtonEvents CurrentEventsButtonSystem
  {
    get
    {
      if ((UnityEngine.Object) this.currentEventsButtonSystem == (UnityEngine.Object) null)
        this.currentEventsButtonSystem = this.GetComponent<AdvancedButtonEvents>();
      return this.currentEventsButtonSystem;
    }
  }

  protected AdvancedButton()
  {
  }

  private void Enter()
  {
    if (!this.IsActive() || !this.IsInteractable())
      return;
    this.CurrentEventsButtonSystem.m_OnEnter.Invoke();
  }

  private void Exit()
  {
    if (!this.IsActive() || !this.IsInteractable())
      return;
    this.CurrentEventsButtonSystem.m_OnExit.Invoke();
  }

  public override void OnPointerEnter(PointerEventData eventData)
  {
    base.OnPointerEnter(eventData);
    this.Enter();
    if (!this.IsActive() || !this.IsInteractable() || !this.playMouseEnterSound)
      return;
    NoiseController.inst.Switch(0);
  }

  public override void OnPointerExit(PointerEventData eventData)
  {
    base.OnPointerExit(eventData);
    this.Exit();
  }

  public override void OnPointerClick(PointerEventData eventData)
  {
    if (eventData.button == PointerEventData.InputButton.Left)
      this.ProcessClickSound();
    if (eventData.button == PointerEventData.InputButton.Left && !this.IsInteractable() && this.IsActive())
      this.m_OnNonInteractableClick.Invoke();
    else if (eventData.button == PointerEventData.InputButton.Right && this.IsInteractable() && this.IsActive())
      this.m_OnRightButtonClick.Invoke();
    else
      base.OnPointerClick(eventData);
  }

  public override void OnSubmit(BaseEventData eventData)
  {
    this.ProcessClickSound();
    base.OnSubmit(eventData);
  }

  [Serializable]
  public class ButtonTouchedEvent : UnityEvent
  {
  }
}

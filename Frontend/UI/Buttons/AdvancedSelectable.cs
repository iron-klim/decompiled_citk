using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UI.Buttons;

public class AdvancedSelectable : Selectable
{
  [FormerlySerializedAs("onEnter")]
  [SerializeField]
  public AdvancedSelectable.SelectableTouchedEvent m_OnEnter = new AdvancedSelectable.SelectableTouchedEvent();
  [FormerlySerializedAs("onExit")]
  [SerializeField]
  public AdvancedSelectable.SelectableTouchedEvent m_OnExit = new AdvancedSelectable.SelectableTouchedEvent();

  protected AdvancedSelectable()
  {
  }

  private void Enter()
  {
    if (!this.IsActive() || !this.IsInteractable())
      return;
    this.m_OnEnter.Invoke();
  }

  private void Exit()
  {
    if (!this.IsActive() || !this.IsInteractable())
      return;
    this.m_OnExit.Invoke();
  }

  public override void OnPointerEnter(PointerEventData eventData)
  {
    base.OnPointerEnter(eventData);
    this.Enter();
  }

  public override void OnPointerExit(PointerEventData eventData)
  {
    base.OnPointerExit(eventData);
    this.Exit();
  }

  [Serializable]
  public class SelectableTouchedEvent : UnityEvent
  {
  }
}

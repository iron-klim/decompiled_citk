using Backend.Managers;
using UnityEngine;

#nullable disable
namespace Frontend.ButtonActions;

public class SimpleTimeRestrictionHandler : MonoBehaviour
{
  [SerializeField]
  private GlobalTimeManager.TimeFlowProhibition prohibition;

  public void PlaceProhibition() => GlobalTimeManager.inst.AddProhibition(this.prohibition);

  public void RemoveProhibition() => GlobalTimeManager.inst.RemoveProhibition(this.prohibition);

  private void OnDestroy() => this.RemoveProhibition();
}

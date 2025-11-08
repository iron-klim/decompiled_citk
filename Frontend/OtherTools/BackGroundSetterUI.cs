using Backend.Managers;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.OtherTools;

[RequireComponent(typeof (Image))]
public class BackGroundSetterUI : MonoBehaviour
{
  private void Start() => this.GetComponent<Image>().sprite = BackGroundLoadManager.inst.Backgorund;
}

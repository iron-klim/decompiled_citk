using Backend.Managers.Steam;
using UnityEngine;

#nullable disable
namespace Frontend.UI;

public class SteamStatusSetter : MonoBehaviour
{
  [SerializeField]
  private string status;

  private void Awake() => SteamStatusManager.inst.SetStatus(this.status);
}

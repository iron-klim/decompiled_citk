using Backend.Managers;
using UnityEngine;

#nullable disable
namespace Frontend.UI;

public class DiscordStatusSetter : MonoBehaviour
{
  private void Start() => DiscordManager.inst.SetMenuStatus();
}

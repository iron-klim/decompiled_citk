using Backend.Managers.Steam;
using UnityEngine;

#nullable disable
namespace Frontend.UI;

public class SteamDeckInputShower : MonoBehaviour
{
  public void ShowInput() => SteamManager.Instance.ShowDeckKeyBoard();
}

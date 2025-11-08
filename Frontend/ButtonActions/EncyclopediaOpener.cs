using Backend.Managers;
using UnityEngine;

#nullable disable
namespace Frontend.ButtonActions;

public class EncyclopediaOpener : MonoBehaviour
{
  public void OpenEncyclopedia(string section)
  {
    EncyclopediaManager.inst.Show(section, string.Empty);
  }
}

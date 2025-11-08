using UnityEngine;

#nullable disable
namespace Frontend.ButtonActions;

public class URLOpener : MonoBehaviour
{
  public void OpenURL(string url) => Application.OpenURL(url);
}

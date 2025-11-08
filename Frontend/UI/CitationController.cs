using Backend.Managers;
using TMPro;
using UnityEngine;

#nullable disable
namespace Frontend.UI;

public class CitationController : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI textMesh;

  public void Initialize() => this.textMesh.text = LanguageManager.inst.GetRandomItem("citations");
}

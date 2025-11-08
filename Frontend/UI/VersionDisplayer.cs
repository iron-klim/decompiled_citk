using Backend.Managers;
using TMPro;
using UnityEngine;

#nullable disable
namespace Frontend.UI;

public class VersionDisplayer : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI textMesh;

  private void Start() => this.textMesh.text = VersionManager.inst.Version;
}

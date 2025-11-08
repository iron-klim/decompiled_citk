using UnityEngine;

#nullable disable
namespace Frontend.OtherTools;

[RequireComponent(typeof (Camera))]
public class ObjectRenderHider : MonoBehaviour
{
  [SerializeField]
  private Material material;
  private int id;

  private void Awake() => this.id = Shader.PropertyToID("_Alpha");

  private void OnPreRender() => this.material.SetFloat(this.id, 0.0f);

  private void OnPostRender() => this.material.SetFloat(this.id, 1f);
}

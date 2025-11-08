using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Frontend.Map;

public class MapRenderTextureSetter : MonoBehaviour
{
  public List<Material> materials;
  public Camera mapCamera;
  private RenderTexture rt;
  [SerializeField]
  private string texName = "_EffTex";

  private void Awake()
  {
    this.rt = RenderTexture.GetTemporary(Screen.width, Screen.height, 0);
    this.mapCamera.targetTexture = this.rt;
    foreach (Material material in this.materials)
      material.SetTexture(this.texName, (Texture) this.rt);
  }

  private void OnDestroy() => RenderTexture.ReleaseTemporary(this.rt);
}

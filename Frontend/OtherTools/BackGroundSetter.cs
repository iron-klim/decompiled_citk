using Backend.Managers;
using UnityEngine;

#nullable disable
namespace Frontend.OtherTools;

[RequireComponent(typeof (SpriteRenderer))]
public class BackGroundSetter : MonoBehaviour
{
  private void Start()
  {
    SpriteRenderer component = this.GetComponent<SpriteRenderer>();
    component.sprite = BackGroundLoadManager.inst.Backgorund;
    this.transform.position = Vector3.zero;
    component.drawMode = SpriteDrawMode.Simple;
    Vector2 vector2 = new Vector2(Camera.main.orthographicSize * Camera.main.aspect, Camera.main.orthographicSize) * 2f;
    float num = Mathf.Max(vector2.y / (component.sprite.rect.height / component.sprite.pixelsPerUnit), vector2.x / (component.sprite.rect.width / component.sprite.pixelsPerUnit));
    this.transform.localScale = new Vector3(num, num, 1f);
  }
}

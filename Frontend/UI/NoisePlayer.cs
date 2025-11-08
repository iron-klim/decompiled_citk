using UnityEngine;

#nullable disable
namespace Frontend.UI;

[ExecuteAlways]
public class NoisePlayer : MonoBehaviour
{
  [SerializeField]
  private int enterNoiseID;
  [SerializeField]
  private int exitNoiseID;

  public void OnEnter()
  {
    if (this.enterNoiseID < 0)
      return;
    this.PlayNoise(this.enterNoiseID);
  }

  public void OnExit()
  {
    if (this.exitNoiseID < 0)
      return;
    this.PlayNoise(this.exitNoiseID);
  }

  private void PlayNoise(int i) => NoiseController.inst.Switch(i);
}

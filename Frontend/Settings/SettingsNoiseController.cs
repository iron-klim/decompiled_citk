using Backend.Managers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Settings;

public class SettingsNoiseController : MonoBehaviour
{
  public Slider scrollerNoise;
  public Slider scrollerMusic;
  public TextMeshProUGUI indicatorNoise;
  public TextMeshProUGUI indicatorMusic;

  private void SetIndicators()
  {
    this.indicatorNoise.SetText($"{Mathf.RoundToInt(NoiseController.inst.GetVolume() * 100f)}");
    this.indicatorMusic.SetText($"{Mathf.RoundToInt(MusicController.inst.GetVolume() * 100f)}");
  }

  private void Start()
  {
    this.scrollerNoise.value = NoiseController.inst.GetVolume();
    this.scrollerMusic.value = MusicController.inst.GetVolume();
    this.SetIndicators();
  }

  public void ReceiveInputFormNoise()
  {
    NoiseController.inst.ChangeVolume(this.scrollerNoise.value);
    this.SetIndicators();
  }

  public void ReceiveInputFormMusic()
  {
    MusicController.inst.ChangeVolume(this.scrollerMusic.value);
    this.SetIndicators();
  }
}

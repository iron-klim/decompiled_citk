using Backend.Managers;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.OtherTools;

public class AudioPlayerController : MonoBehaviour
{
  [SerializeField]
  private GameObject system;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private TextMeshProUGUI timeValue;
  [SerializeField]
  private GameObject PlayButton;
  [SerializeField]
  private GameObject PauseButtom;
  [SerializeField]
  private GameObject RandomOnButtom;
  [SerializeField]
  private GameObject RandomOffButton;
  [SerializeField]
  private GameObject SkipButton;
  [SerializeField]
  private GameObject trackSample;
  [SerializeField]
  private Slider trackProgressSlider;
  [SerializeField]
  private Slider volumeSlider;
  private GameObject[] tracks;
  [SerializeField]
  private GameObject[] albums = new GameObject[2];
  private int lastCurrentTrack = -1;

  private void RepaintCurrentTrack()
  {
    if (this.lastCurrentTrack == -1)
    {
      this.header.gameObject.SetActive(false);
    }
    else
    {
      this.header.gameObject.SetActive(true);
      this.header.text = MusicController.inst.GetTracksTitle(this.lastCurrentTrack);
    }
  }

  private void PopulateTracks()
  {
    this.tracks = new GameObject[MusicController.inst.ClipsCount];
    for (int num = 0; num < this.tracks.Length; ++num)
    {
      this.tracks[num] = Object.Instantiate<GameObject>(this.trackSample, this.trackSample.transform.parent);
      this.tracks[num].transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = MusicController.inst.GetTracksTitle(num);
      int tracksLength = MusicController.inst.GetTracksLength(num);
      this.tracks[num].transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = $"{tracksLength / 60:D2}:{tracksLength % 60:D2}";
      int currentNum = num;
      this.tracks[num].GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.OnTrackClick(currentNum)));
      this.tracks[num].transform.GetChild(4).GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.OnTrackRemove(currentNum)));
    }
  }

  private void RepaintTracks()
  {
    for (int num = 0; num < this.tracks.Length; ++num)
    {
      bool flag1 = MusicController.inst.IsTrackPresent(num);
      bool flag2 = MusicController.inst.CheckTrackAvaliability(num);
      bool flag3 = MusicController.inst.CheckTrackRemoved(num);
      this.tracks[num].GetComponent<Image>().enabled = num == MusicController.inst.NowPlaying;
      this.tracks[num].SetActive(flag1 && flag2 | flag3);
      this.tracks[num].GetComponent<CanvasGroup>().alpha = flag2 ? 1f : 0.5f;
    }
  }

  private void RepaintButtons()
  {
    this.RandomOffButton.SetActive(MusicController.inst.randomOrder);
    this.RandomOnButtom.SetActive(!MusicController.inst.randomOrder);
    this.PlayButton.SetActive(MusicController.inst.CurrentState == MusicController.MusicControllerState.Paused);
    this.PauseButtom.SetActive(MusicController.inst.CurrentState == MusicController.MusicControllerState.Playing);
    this.SkipButton.SetActive(MusicController.inst.CurrentState == MusicController.MusicControllerState.Playing || MusicController.inst.CurrentState == MusicController.MusicControllerState.Paused);
  }

  private void RepaintVolumeSlider() => this.volumeSlider.value = MusicController.inst.GetVolume();

  private void RepaintProgressSlider()
  {
    if (MusicController.inst.CurrentState == MusicController.MusicControllerState.Playing || MusicController.inst.CurrentState == MusicController.MusicControllerState.Paused)
    {
      this.trackProgressSlider.gameObject.SetActive(true);
      this.timeValue.gameObject.SetActive(true);
      this.trackProgressSlider.value = MusicController.inst.Position;
      int timeInSeconds = MusicController.inst.TimeInSeconds;
      this.timeValue.text = $"{timeInSeconds / 60:D2}:{timeInSeconds % 60:D2}";
    }
    else
    {
      this.trackProgressSlider.gameObject.SetActive(false);
      this.timeValue.gameObject.SetActive(false);
    }
  }

  private void RepaintAlbums()
  {
    for (int tag = 0; tag < this.albums.Length; ++tag)
      this.albums[tag].GetComponent<CanvasGroup>().alpha = MusicController.inst.IsTagActive(tag) ? 1f : 0.5f;
  }

  public void SwitchAlbum(int num)
  {
    if (MusicController.inst.IsTagActive(num))
      MusicController.inst.DeleteTag(num);
    else
      MusicController.inst.AddTag(num);
    this.RepaintAlbums();
  }

  private void OnTrackRemove(int num)
  {
    MusicController.inst.RemoveTrack(num);
    this.RepaintTracks();
  }

  private void OnTrackClick(int num)
  {
    int num1 = MusicController.inst.CheckTrackAvaliability(num) ? 1 : 0;
    bool flag = MusicController.inst.CheckTrackRemoved(num);
    if (num1 != 0)
      MusicController.inst.Switch(num);
    else if (flag)
      MusicController.inst.AddTrack(num);
    this.RepaintTracks();
  }

  public void ChangeVolume()
  {
    float newVolume = this.volumeSlider.value;
    MusicController.inst.ChangeVolume(newVolume);
    MusicController.inst.ApplyVolume();
  }

  public void UnPause()
  {
    MusicController.inst.UnPause();
    this.RepaintButtons();
  }

  public void Pause()
  {
    MusicController.inst.Pause();
    this.RepaintButtons();
  }

  public void Skip()
  {
    MusicController.inst.Skip();
    this.RepaintButtons();
  }

  public void OnRandom()
  {
    MusicController.inst.randomOrder = true;
    this.RepaintButtons();
  }

  public void OffRandom()
  {
    MusicController.inst.randomOrder = false;
    this.RepaintButtons();
  }

  private void Start()
  {
    this.PopulateTracks();
    this.RepaintVolumeSlider();
    this.RepaintAlbums();
  }

  private void Update()
  {
    if (!this.system.activeInHierarchy)
      return;
    this.RepaintTracks();
    this.RepaintProgressSlider();
    if (this.lastCurrentTrack != MusicController.inst.NowPlaying)
    {
      this.lastCurrentTrack = MusicController.inst.NowPlaying;
      this.RepaintCurrentTrack();
    }
    this.RepaintButtons();
  }
}

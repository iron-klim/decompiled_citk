using Backend.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;

#nullable disable
namespace Backend.Managers;

[RequireComponent(typeof (AudioSource))]
public class MusicController : MonoBehaviour, IInitializable
{
  public bool randomOrder;
  private float stepTime;
  private float timeToNextStep;
  private int nextTrack = -1;
  private MusicController.MusicControllerState state;
  private float prevVolume;
  private float currentVolume;
  public static MusicController inst;
  [SerializeField]
  [FormerlySerializedAs("clips")]
  private MusicController.MusicTrackInfo[] includedClips;
  private MusicController.MusicTrackInfo[] allClips;
  private bool completedCurrentTrack;
  private AudioSource source;
  [SerializeField]
  private List<MusicController.MusicTrackInfo.MusicTag> activeTags = new List<MusicController.MusicTrackInfo.MusicTag>()
  {
    MusicController.MusicTrackInfo.MusicTag.OST,
    MusicController.MusicTrackInfo.MusicTag.SovietMusic
  };
  private HashSet<int> removedTracks = new HashSet<int>();
  private int nowPlaying = -1;

  public int ClipsCount => this.allClips.Length;

  public static string CustomTracksPath
  {
    get => Path.Combine(Application.persistentDataPath, "custom_tracks");
  }

  private void SaveTagsToPlayerPrefs()
  {
    PlayerPrefs.SetString("mus_tags", JsonConvert.SerializeObject((object) this.activeTags));
  }

  private void LoadTagsFromPlayerPrefs()
  {
    if (PlayerPrefs.HasKey("mus_tags"))
      this.activeTags = JsonConvert.DeserializeObject<List<MusicController.MusicTrackInfo.MusicTag>>(PlayerPrefs.GetString("mus_tags"));
    else
      this.SaveTagsToPlayerPrefs();
  }

  public string GetTracksTitle(int num)
  {
    return !this.allClips[num].isCustom ? LanguageManager.inst["track_names", $"track{num}"] : this.allClips[num].customTitle;
  }

  public int GetTracksLength(int num)
  {
    return (UnityEngine.Object) this.allClips[num].clip == (UnityEngine.Object) null ? 0 : Mathf.RoundToInt(this.allClips[num].clip.length);
  }

  public bool IsTrackPresent(int num) => (UnityEngine.Object) this.allClips[num].clip != (UnityEngine.Object) null;

  public bool CheckTrackAvaliability(int num)
  {
    return this.activeTags.Contains(this.allClips[num].tag) && !this.removedTracks.Contains(num);
  }

  public void RemoveTrack(int num) => this.removedTracks.Add(num);

  public void AddTrack(int num) => this.removedTracks.Remove(num);

  public bool IsTagActive(int tag)
  {
    return this.IsTagActive((MusicController.MusicTrackInfo.MusicTag) tag);
  }

  public bool IsTagActive(MusicController.MusicTrackInfo.MusicTag tag)
  {
    return this.activeTags.Contains(tag);
  }

  public void AddTag(MusicController.MusicTrackInfo.MusicTag tag)
  {
    if (this.activeTags.Contains(tag))
      return;
    this.activeTags.Add(tag);
    this.SaveTagsToPlayerPrefs();
    this.removedTracks.RemoveWhere((Predicate<int>) (i => this.allClips[i].tag == tag));
  }

  public void AddTag(int tag) => this.AddTag((MusicController.MusicTrackInfo.MusicTag) tag);

  public void DeleteTag(MusicController.MusicTrackInfo.MusicTag tag)
  {
    if (!this.activeTags.Contains(tag))
      return;
    this.activeTags.Remove(tag);
    this.SaveTagsToPlayerPrefs();
  }

  public void DeleteTag(int tag) => this.DeleteTag((MusicController.MusicTrackInfo.MusicTag) tag);

  private IEnumerable<int> GetAvailableTracks()
  {
    return Enumerable.Range(0, this.allClips.Length).Where<int>((Func<int, bool>) (i => (UnityEngine.Object) this.allClips[i].clip != (UnityEngine.Object) null)).Where<int>((Func<int, bool>) (i => this.CheckTrackAvaliability(i)));
  }

  public bool CheckTrackRemoved(int num) => this.removedTracks.Contains(num);

  private IEnumerable<int> GetRemovedTracks(MusicController.MusicTrackInfo.MusicTag tag)
  {
    return Enumerable.Range(0, this.allClips.Length).Where<int>((Func<int, bool>) (i => this.allClips[i].tag == tag && this.removedTracks.Contains(i)));
  }

  private int GetNextTrack(int prevTrackIndex)
  {
    if (this.randomOrder)
    {
      IEnumerable<int> availableTracks = this.GetAvailableTracks();
      IEnumerable<int> source = availableTracks.Where<int>((Func<int, bool>) (i => i != prevTrackIndex));
      if (availableTracks.Count<int>() == 0)
        return -1;
      return source.Count<int>() > 0 ? source.Skip<int>(UnityEngine.Random.Range(0, source.Count<int>())).First<int>() : availableTracks.Skip<int>(UnityEngine.Random.Range(0, availableTracks.Count<int>())).First<int>();
    }
    IEnumerable<int> availableTracks1 = this.GetAvailableTracks();
    if (availableTracks1.Count<int>() == 0)
      return -1;
    int nextTrack = availableTracks1.FirstOrDefault<int>((Func<int, bool>) (i => i > prevTrackIndex));
    if (nextTrack == 0)
      nextTrack = availableTracks1.First<int>();
    return nextTrack;
  }

  public int NowPlaying => this.nowPlaying;

  public MusicController.MusicControllerState CurrentState => this.state;

  public float GetVolume() => this.currentVolume;

  public void Skip()
  {
    if (this.state != MusicController.MusicControllerState.Playing && MusicController.inst.CurrentState != MusicController.MusicControllerState.Paused)
      return;
    this.Switch(this.GetNextTrack(this.nowPlaying));
  }

  public void Stop() => this.Switch(-1);

  public void Pause()
  {
    if (this.state != MusicController.MusicControllerState.Playing)
      return;
    this.state = MusicController.MusicControllerState.Paused;
    this.source.Pause();
  }

  public void UnPause()
  {
    if (this.state != MusicController.MusicControllerState.Paused)
      return;
    this.state = MusicController.MusicControllerState.Playing;
    this.source.UnPause();
  }

  private void UnloadAudioData(int num)
  {
    if (this.allClips[num].isCustom || (UnityEngine.Object) this.allClips[num].clip == (UnityEngine.Object) null)
      return;
    this.allClips[num].clip.UnloadAudioData();
  }

  public void Switch(int num, float timeToStart = 0.0f)
  {
    this.completedCurrentTrack = false;
    if (num != this.nowPlaying)
    {
      if ((double) timeToStart > 0.019999999552965164)
      {
        if (this.state != MusicController.MusicControllerState.Playing)
        {
          this.source.Stop();
          this.source.clip = (AudioClip) null;
          if (this.nowPlaying != -1)
          {
            this.UnloadAudioData(this.nowPlaying);
            this.nowPlaying = -1;
          }
          if (num == -1)
          {
            this.state = MusicController.MusicControllerState.Nothing;
          }
          else
          {
            this.stepTime = timeToStart * 0.5f;
            this.timeToNextStep = 0.0f;
            this.nowPlaying = num;
            this.allClips[this.nowPlaying].clip.LoadAudioData();
            this.SetVolume(0.0f);
            this.source.clip = this.allClips[this.nowPlaying].clip;
            this.source.Play();
            this.state = MusicController.MusicControllerState.StartingWithAnimation;
          }
        }
        else
        {
          this.stepTime = timeToStart * 0.5f;
          this.timeToNextStep = 0.0f;
          this.nextTrack = num;
          if (this.nextTrack != -1)
            this.allClips[this.nextTrack].clip.LoadAudioData();
          this.state = MusicController.MusicControllerState.StoppingWithAnimation;
        }
      }
      else
      {
        this.source.Stop();
        this.source.clip = (AudioClip) null;
        if (this.nowPlaying >= 0)
          this.UnloadAudioData(this.nowPlaying);
        this.nowPlaying = num;
        if (num != -1)
        {
          this.state = MusicController.MusicControllerState.Loading;
          this.allClips[num].clip.LoadAudioData();
        }
        else
          this.state = MusicController.MusicControllerState.Nothing;
      }
    }
    else if (this.state == MusicController.MusicControllerState.StoppingWithAnimation)
    {
      this.state = MusicController.MusicControllerState.Playing;
      if (this.nextTrack == -1)
        return;
      this.UnloadAudioData(this.nextTrack);
      this.nextTrack = -1;
    }
    else if (this.state == MusicController.MusicControllerState.Paused)
    {
      this.UnPause();
    }
    else
    {
      if (this.state != MusicController.MusicControllerState.Playing)
        return;
      this.Position = 0.0f;
      this.source.Play();
    }
  }

  public void ChangeVolume(float newVolume) => this.currentVolume = newVolume;

  public void GoBackToPrevVolume() => this.currentVolume = this.prevVolume;

  public void ApplyVolume()
  {
    this.prevVolume = this.currentVolume;
    PlayerPrefs.SetFloat("mus_v", this.prevVolume);
  }

  private void SetVolume(float volume) => this.source.volume = Mathf.Log10(volume + 1f);

  public int TimeInSeconds
  {
    get
    {
      return this.state != MusicController.MusicControllerState.Playing && MusicController.inst.CurrentState != MusicController.MusicControllerState.Paused ? 0 : Mathf.FloorToInt(this.source.time);
    }
  }

  public float Position
  {
    get
    {
      return this.state == MusicController.MusicControllerState.Playing || MusicController.inst.CurrentState == MusicController.MusicControllerState.Paused ? this.source.time / this.allClips[this.nowPlaying].clip.length : 0.0f;
    }
    set
    {
      if (this.state != MusicController.MusicControllerState.Playing && MusicController.inst.CurrentState != MusicController.MusicControllerState.Paused)
        return;
      this.source.time = Mathf.Clamp(this.allClips[this.nowPlaying].clip.length * Mathf.Clamp01(value), 0.0f, this.allClips[this.nowPlaying].clip.length - 1f);
    }
  }

  IEnumerator IInitializable.Initialize()
  {
    MusicController musicController = this;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) musicController.gameObject);
    musicController.source = musicController.GetComponent<AudioSource>();
    musicController.source.loop = false;
    MusicController.inst = musicController;
    MessageManager.inst.AddMessage(new MessageManager.Message(string.Format(LanguageManager.inst["system", "custom_music"], (object) MusicController.CustomTracksPath)));
    if (PlayerPrefs.HasKey("mus_v"))
    {
      musicController.prevVolume = musicController.currentVolume = PlayerPrefs.GetFloat("mus_v");
    }
    else
    {
      PlayerPrefs.SetFloat("mus_v", 0.1f);
      musicController.prevVolume = musicController.currentVolume = 0.1f;
    }
    musicController.state = MusicController.MusicControllerState.Nothing;
    musicController.LoadTagsFromPlayerPrefs();
    yield return (object) musicController.PrepareTracks();
    if (musicController.GetAvailableTracks().Count<int>() > 0)
      musicController.Switch(musicController.GetAvailableTracks().First<int>(), 1f);
    yield return (object) null;
  }

  private IEnumerator PrepareTracks()
  {
    List<MusicController.MusicTrackInfo> tracks = new List<MusicController.MusicTrackInfo>();
    tracks.AddRange((IEnumerable<MusicController.MusicTrackInfo>) this.includedClips);
    DirectoryInfo directoryInfo = new DirectoryInfo(MusicController.CustomTracksPath);
    if (!directoryInfo.Exists)
      directoryInfo.Create();
    IOrderedEnumerable<FileInfo> orderedEnumerable = directoryInfo.EnumerateFiles("*.ogg").OrderBy<FileInfo, string>((Func<FileInfo, string>) (file => file.Name));
    List<MusicController.MusicTrackInfo> customTracks = new List<MusicController.MusicTrackInfo>();
    foreach (FileInfo file in (IEnumerable<FileInfo>) orderedEnumerable)
    {
      using (UnityWebRequest requ = UnityWebRequestMultimedia.GetAudioClip("file:///" + file.FullName, AudioType.OGGVORBIS))
      {
        requ.timeout = 10;
        yield return (object) requ.SendWebRequest();
        if (requ.result != UnityWebRequest.Result.Success)
        {
          Debug.Log((object) ("Error while loading custom track " + requ.error));
        }
        else
        {
          try
          {
            AudioClip content = DownloadHandlerAudioClip.GetContent(requ);
            customTracks.Add(new MusicController.MusicTrackInfo()
            {
              clip = content,
              tag = MusicController.MusicTrackInfo.MusicTag.Custom,
              customTitle = Path.GetFileNameWithoutExtension(file.Name),
              isCustom = true
            });
          }
          catch (Exception ex)
          {
            Debug.Log((object) ("Error while loading custom track: " + ex.Message));
          }
        }
      }
    }
    tracks.AddRange((IEnumerable<MusicController.MusicTrackInfo>) customTracks);
    this.allClips = tracks.ToArray();
  }

  private void Update()
  {
    if (this.allClips == null || this.allClips.Length == 0 || (UnityEngine.Object) this.source == (UnityEngine.Object) null)
      return;
    if (this.state == MusicController.MusicControllerState.Loading && this.allClips[this.nowPlaying].clip.loadState == AudioDataLoadState.Loaded)
    {
      this.source.clip = this.allClips[this.nowPlaying].clip;
      this.source.Play();
      this.state = MusicController.MusicControllerState.Playing;
      this.SetVolume(this.currentVolume);
    }
    else if (this.state == MusicController.MusicControllerState.StoppingWithAnimation)
    {
      this.timeToNextStep += Time.deltaTime;
      if ((double) this.timeToNextStep <= (double) this.stepTime)
      {
        this.SetVolume(this.currentVolume * (float) (1.0 - (double) this.timeToNextStep / (double) this.stepTime));
      }
      else
      {
        if (this.nowPlaying != -1)
        {
          this.source.Stop();
          this.source.clip = (AudioClip) null;
          this.UnloadAudioData(this.nowPlaying);
        }
        if (this.nextTrack == -1)
        {
          this.state = MusicController.MusicControllerState.Nothing;
        }
        else
        {
          this.state = MusicController.MusicControllerState.StartingWithAnimation;
          this.nowPlaying = this.nextTrack;
          this.timeToNextStep = 0.0f;
          this.SetVolume(0.0f);
          this.allClips[this.nowPlaying].clip.LoadAudioData();
          this.source.clip = this.allClips[this.nowPlaying].clip;
          this.source.Play();
        }
      }
    }
    else if (this.state == MusicController.MusicControllerState.StartingWithAnimation)
    {
      this.timeToNextStep += Time.deltaTime;
      if ((double) this.timeToNextStep <= (double) this.stepTime)
      {
        this.SetVolume(this.currentVolume * (this.timeToNextStep / this.stepTime));
      }
      else
      {
        this.SetVolume(this.currentVolume);
        this.state = MusicController.MusicControllerState.Playing;
      }
    }
    else
    {
      if (this.state != MusicController.MusicControllerState.Playing)
        return;
      if ((double) this.source.timeSamples / (double) this.allClips[this.nowPlaying].clip.samples >= 0.949999988079071)
        this.completedCurrentTrack = true;
      this.SetVolume(this.currentVolume);
      if (this.source.isPlaying || !((UnityEngine.Object) this.source.clip == (UnityEngine.Object) null) && !this.completedCurrentTrack)
        return;
      this.Switch(this.GetNextTrack(this.nowPlaying), 1f);
    }
  }

  [Serializable]
  public class MusicTrackInfo
  {
    public AudioClip clip;
    public MusicController.MusicTrackInfo.MusicTag tag;
    public string customTitle;
    public bool isCustom;

    public enum MusicTag
    {
      OST,
      SovietMusic,
      UVT,
      MR,
      AP,
      SovietInstrumental,
      Custom,
    }
  }

  public enum MusicControllerState
  {
    Nothing,
    Loading,
    Playing,
    Paused,
    StoppingWithAnimation,
    StartingWithAnimation,
  }
}

using Backend.Gamedesign.WarButtonsSystem;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign;

public class WarInfo
{
  [JsonProperty]
  public WarInfo.WarResultStatus warResultStatus;
  [JsonProperty]
  public HashSet<WarButtonsTypes> activateButtons = new HashSet<WarButtonsTypes>();
  [JsonProperty]
  public Dictionary<WarButtonsTypes, DateTime> dateEndButtons = new Dictionary<WarButtonsTypes, DateTime>();
  [JsonProperty]
  public Characters? playersAdvisor;
  public HashSet<Countries> firstSideSupporters = new HashSet<Countries>();
  public HashSet<Countries> secondSideSupporters = new HashSet<Countries>();
  public Countries firstSideMapCountry;
  public Countries secondSideMapCountry;
  public WarInfo.WarSectorInfo[] sectors;
  [JsonProperty]
  private int firstSideBalance;
  [JsonProperty]
  private int secondSideBalance;
  public WarRegions region;

  public float GetTotalControl(int side)
  {
    float num = 0.0f;
    foreach (WarInfo.WarSectorInfo sector in this.sectors)
      num += sector.ControlBySide(side);
    return num / (float) this.sectors.Length;
  }

  public bool IsTheSameSideWithPlayer(GameState gameState, Countries country)
  {
    return this.firstSideSupporters.Contains(gameState.playerCountry) && this.firstSideSupporters.Contains(country) || this.secondSideSupporters.Contains(gameState.playerCountry) && this.secondSideSupporters.Contains(country);
  }

  public bool IsTheWrongSideWithPlayer(GameState gameState, Countries country)
  {
    return this.firstSideSupporters.Contains(gameState.playerCountry) && this.secondSideSupporters.Contains(country) || this.secondSideSupporters.Contains(gameState.playerCountry) && this.firstSideSupporters.Contains(country);
  }

  public int? PlayersSide(GameState gameState)
  {
    if (this.firstSideSupporters.Contains(gameState.playerCountry))
      return new int?(1);
    return this.secondSideSupporters.Contains(gameState.playerCountry) ? new int?(2) : new int?();
  }

  public int? OpponentSide(GameState gameState)
  {
    if (this.firstSideSupporters.Contains(gameState.playerCountry))
      return new int?(2);
    return this.secondSideSupporters.Contains(gameState.playerCountry) ? new int?(1) : new int?();
  }

  public int GetSideBalance(int side) => side == 1 ? this.FirstSideBalance : this.SecondSideBalance;

  public void AddOurSideSectorsMoraleWithBuildings(
    GameState gameState,
    GameRules gameRules,
    float num,
    WarPhysicalRegionInfo.RegionType? regionType = null)
  {
    WarPhysicalRegionInfo currentRegionInfo = gameRules.warRegions[this.region];
    WarInfo.WarSectorInfo[] warSectorInfoArray = !regionType.HasValue ? ((IEnumerable<WarInfo.WarSectorInfo>) this.sectors).Where<WarInfo.WarSectorInfo>((Func<WarInfo.WarSectorInfo, int, bool>) ((s, i) => currentRegionInfo.sectorsTypes[i] != 0)).ToArray<WarInfo.WarSectorInfo>() : ((IEnumerable<WarInfo.WarSectorInfo>) this.sectors).Where<WarInfo.WarSectorInfo>((Func<WarInfo.WarSectorInfo, int, bool>) ((s, i) =>
    {
      int sectorsType = (int) currentRegionInfo.sectorsTypes[i];
      WarPhysicalRegionInfo.RegionType? nullable = regionType;
      int valueOrDefault = (int) nullable.GetValueOrDefault();
      return sectorsType == valueOrDefault & nullable.HasValue;
    })).ToArray<WarInfo.WarSectorInfo>();
    if (this.firstSideSupporters.Contains(gameState.playerCountry))
    {
      foreach (WarInfo.WarSectorInfo warSectorInfo in warSectorInfoArray)
        warSectorInfo.FirstSideMorale += num;
    }
    else
    {
      foreach (WarInfo.WarSectorInfo warSectorInfo in warSectorInfoArray)
        warSectorInfo.SecondSideMorale += num;
    }
  }

  public void AddOurSideSectorsMorale(GameState gameState, float num)
  {
    if (this.firstSideSupporters.Contains(gameState.playerCountry))
    {
      foreach (WarInfo.WarSectorInfo sector in this.sectors)
        sector.FirstSideMorale += num;
    }
    else
    {
      foreach (WarInfo.WarSectorInfo sector in this.sectors)
        sector.SecondSideMorale += num;
    }
  }

  public void AddOurSideSectorsControl(GameState gameState, float num)
  {
    if (this.firstSideSupporters.Contains(gameState.playerCountry))
    {
      foreach (WarInfo.WarSectorInfo sector in this.sectors)
        sector.Control -= num;
    }
    else
    {
      foreach (WarInfo.WarSectorInfo sector in this.sectors)
        sector.Control += num;
    }
  }

  public void AddEnemySideSectorsMorale(GameState gameState, float num)
  {
    if (!this.firstSideSupporters.Contains(gameState.playerCountry))
    {
      foreach (WarInfo.WarSectorInfo sector in this.sectors)
        sector.FirstSideMorale += num;
    }
    else
    {
      foreach (WarInfo.WarSectorInfo sector in this.sectors)
        sector.SecondSideMorale += num;
    }
  }

  public void AddEnemySideSectorsMoraleWithBuildings(
    GameState gameState,
    GameRules gameRules,
    float num,
    WarPhysicalRegionInfo.RegionType? regionType = null)
  {
    WarPhysicalRegionInfo currentRegionInfo = gameRules.warRegions[this.region];
    WarInfo.WarSectorInfo[] warSectorInfoArray = !regionType.HasValue ? ((IEnumerable<WarInfo.WarSectorInfo>) this.sectors).Where<WarInfo.WarSectorInfo>((Func<WarInfo.WarSectorInfo, int, bool>) ((s, i) => currentRegionInfo.sectorsTypes[i] != 0)).ToArray<WarInfo.WarSectorInfo>() : ((IEnumerable<WarInfo.WarSectorInfo>) this.sectors).Where<WarInfo.WarSectorInfo>((Func<WarInfo.WarSectorInfo, int, bool>) ((s, i) =>
    {
      int sectorsType = (int) currentRegionInfo.sectorsTypes[i];
      WarPhysicalRegionInfo.RegionType? nullable = regionType;
      int valueOrDefault = (int) nullable.GetValueOrDefault();
      return sectorsType == valueOrDefault & nullable.HasValue;
    })).ToArray<WarInfo.WarSectorInfo>();
    if (!this.firstSideSupporters.Contains(gameState.playerCountry))
    {
      foreach (WarInfo.WarSectorInfo warSectorInfo in warSectorInfoArray)
        warSectorInfo.FirstSideMorale += num;
    }
    else
    {
      foreach (WarInfo.WarSectorInfo warSectorInfo in warSectorInfoArray)
        warSectorInfo.SecondSideMorale += num;
    }
  }

  [JsonIgnore]
  public int FirstSideBalance
  {
    get => this.firstSideBalance;
    set => this.firstSideBalance = Mathf.Clamp(value, 0, 100);
  }

  [JsonIgnore]
  public int SecondSideBalance
  {
    get => this.secondSideBalance;
    set => this.secondSideBalance = Mathf.Clamp(value, 0, 100);
  }

  public class WarSectorInfo
  {
    [JsonProperty]
    public bool wasDestroyed;
    [JsonProperty]
    public bool chemicalAttacked;
    [JsonProperty]
    public bool napalmAttacked;
    [JsonProperty]
    public HashSet<WarButtonsTypes> activateButtons = new HashSet<WarButtonsTypes>();
    [JsonProperty]
    private float control;
    [JsonProperty]
    private float firstSideMorale;
    [JsonProperty]
    private float secondSideMorale;

    [JsonIgnore]
    public float Control
    {
      get => this.control;
      set => this.control = (float) Math.Round((double) Mathf.Clamp(value, 0.0f, 100f), 2);
    }

    public float ControlBySide(int side) => side != 1 ? this.Control : 100f - this.Control;

    [JsonIgnore]
    public int ControlledBy => (double) this.Control >= 50.0 ? 2 : 1;

    [JsonIgnore]
    public float FirstSideMorale
    {
      get => this.firstSideMorale;
      set => this.firstSideMorale = (float) Math.Round((double) Mathf.Clamp(value, 0.0f, 100f), 2);
    }

    [JsonIgnore]
    public float SecondSideMorale
    {
      get => this.secondSideMorale;
      set => this.secondSideMorale = (float) Math.Round((double) Mathf.Clamp(value, 0.0f, 100f), 2);
    }

    public float MoraleBySide(int side) => side != 1 ? this.secondSideMorale : this.firstSideMorale;

    public void AddSectorLeaderMorale(float num)
    {
      if (this.ControlledBy == 1)
        this.FirstSideMorale += num;
      else
        this.SecondSideMorale += num;
    }

    public float GetSectorLeaderMorale()
    {
      return this.ControlledBy == 1 ? this.firstSideMorale : this.secondSideMorale;
    }
  }

  public enum WarResultStatus
  {
    None = 0,
    FirstSideWin = 2,
    SecondSideWin = 3,
    StatusQuo = 4,
  }
}

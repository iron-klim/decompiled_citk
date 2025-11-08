using Backend.Managers.Steam;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Menu;

public class LeaderboardUIManager : MonoBehaviour
{
  [SerializeField]
  private GameObject leaderBoardSystem;
  [SerializeField]
  private GameObject leaderBoard;
  [SerializeField]
  private GameObject loadingAnimation;
  [SerializeField]
  private GameObject rowsSystem;
  [SerializeField]
  private GameObject openButton;
  [SerializeField]
  private GameObject closeButton;
  [SerializeField]
  private List<GameObject> rows = new List<GameObject>();
  private LeaderboardUIManager.LeaderBoardUIState state = LeaderboardUIManager.LeaderBoardUIState.SteamDisabled;
  [SerializeField]
  private Sprite oddSprite;
  [SerializeField]
  private Sprite evenSprite;
  [SerializeField]
  private Sprite playerSprite;

  private void Awake()
  {
    if (!SteamManager.Initialized)
    {
      this.state = LeaderboardUIManager.LeaderBoardUIState.SteamDisabled;
      this.leaderBoardSystem.SetActive(false);
    }
    else
    {
      this.state = !LeaderboardManager.inst.IsDataAvalible ? LeaderboardUIManager.LeaderBoardUIState.WaitingForUpdate : LeaderboardUIManager.LeaderBoardUIState.Operational;
      this.Repaint();
      LeaderboardManager.inst.newDataArrived.Add(new Action(this.NewDataArrived));
    }
  }

  private void NewDataArrived()
  {
    if (this.state != LeaderboardUIManager.LeaderBoardUIState.WaitingForUpdate)
      return;
    this.state = LeaderboardUIManager.LeaderBoardUIState.Operational;
    this.Repaint();
  }

  private void Repaint()
  {
    if (this.state == LeaderboardUIManager.LeaderBoardUIState.SteamDisabled)
      this.leaderBoardSystem.SetActive(false);
    else if (this.state == LeaderboardUIManager.LeaderBoardUIState.Hidden)
    {
      this.leaderBoardSystem.SetActive(true);
      this.leaderBoard.SetActive(false);
      this.openButton.SetActive(true);
      this.closeButton.SetActive(false);
    }
    else if (this.state == LeaderboardUIManager.LeaderBoardUIState.WaitingForUpdate)
    {
      this.leaderBoardSystem.SetActive(true);
      this.leaderBoard.SetActive(true);
      this.loadingAnimation.SetActive(true);
      this.rowsSystem.SetActive(false);
      this.openButton.SetActive(false);
      this.closeButton.SetActive(true);
    }
    else
    {
      if (this.state != LeaderboardUIManager.LeaderBoardUIState.Operational)
        return;
      this.leaderBoardSystem.SetActive(true);
      this.leaderBoard.SetActive(true);
      this.loadingAnimation.SetActive(false);
      this.rowsSystem.SetActive(true);
      this.openButton.SetActive(false);
      this.closeButton.SetActive(true);
      this.RepaintRows();
    }
  }

  private void RepaintRows()
  {
    List<LeaderboardManager.LeaderboardPosition> list = LeaderboardManager.inst.GetCurrentData().OrderByDescending<LeaderboardManager.LeaderboardPosition, int>((Func<LeaderboardManager.LeaderboardPosition, int>) (d => d.score)).ToList<LeaderboardManager.LeaderboardPosition>();
    Frontend.Utils.Utils.PopulateList(this.rows, list.Count<LeaderboardManager.LeaderboardPosition>());
    for (int index = 0; index < this.rows.Count; ++index)
    {
      this.rows[index].SetActive(index < list.Count);
      if (index < list.Count)
        this.FillRow(list[index], this.rows[index], index);
    }
  }

  private void FillRow(LeaderboardManager.LeaderboardPosition info, GameObject row, int index)
  {
    if (info.isPlayer)
      row.GetComponent<Image>().sprite = this.playerSprite;
    else
      row.GetComponent<Image>().sprite = index % 2 == 0 ? this.oddSprite : this.evenSprite;
    row.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = (index + 1).ToString();
    row.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = info.steamName;
    row.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = info.score.ToString();
  }

  public void Show()
  {
    if (this.state != LeaderboardUIManager.LeaderBoardUIState.Hidden)
      return;
    this.state = LeaderboardUIManager.LeaderBoardUIState.Operational;
    this.Repaint();
  }

  public void Hide()
  {
    if (this.state != LeaderboardUIManager.LeaderBoardUIState.WaitingForUpdate && this.state != LeaderboardUIManager.LeaderBoardUIState.Operational)
      return;
    this.state = LeaderboardUIManager.LeaderBoardUIState.Hidden;
    this.Repaint();
  }

  public void RequestUpdate()
  {
    if (this.state != LeaderboardUIManager.LeaderBoardUIState.Operational)
      return;
    this.state = LeaderboardUIManager.LeaderBoardUIState.WaitingForUpdate;
    this.Repaint();
    LeaderboardManager.inst.UpdateData();
  }

  private void OnDestroy()
  {
    if (this.state == LeaderboardUIManager.LeaderBoardUIState.SteamDisabled)
      return;
    LeaderboardManager.inst.newDataArrived.Remove(new Action(this.NewDataArrived));
  }

  private enum LeaderBoardUIState
  {
    WaitingForUpdate,
    SteamDisabled,
    Hidden,
    Operational,
  }
}

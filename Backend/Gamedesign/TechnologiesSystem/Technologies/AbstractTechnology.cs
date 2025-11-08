using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Reflection;

#nullable disable
namespace Backend.Gamedesign.TechnologiesSystem.Technologies;

public abstract class AbstractTechnology
{
  public abstract bool CanBeResearchedByPlayer { get; }

  public ScienceTree ScienceTreeCurrent
  {
    get
    {
      return ((TechnologyAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (TechnologyAttribute))).scienceTree;
    }
  }

  public ScienceCost GetTechnologyCostWithEffects(int number, GameState gameState)
  {
    ScienceCost technologyCostWithEffects = this.GetTechnologyCost(number).Clone();
    if (this.TreeType == TechnologyTreeType.TwoLinesDiscount)
    {
      int index1 = number < 5 ? 5 : 0;
      int index2 = number < 5 ? 9 : 4;
      int num = gameState.technologies[this.ScienceTreeCurrent][index1].investedCost.Sum() > 0 ? 1 : 0;
      bool flag = gameState.technologies[this.ScienceTreeCurrent][index2].state == TechnologyStatus.TechnologyState.Completed;
      if (num != 0 && !flag)
      {
        technologyCostWithEffects.civilPoints = (int) ((double) technologyCostWithEffects.civilPoints * 1.2000000476837158);
        technologyCostWithEffects.cyberneticPoints = (int) ((double) technologyCostWithEffects.cyberneticPoints * 1.2000000476837158);
        technologyCostWithEffects.militaryPoints = (int) ((double) technologyCostWithEffects.militaryPoints * 1.2000000476837158);
        technologyCostWithEffects.physicPoints = (int) ((double) technologyCostWithEffects.physicPoints * 1.2000000476837158);
      }
    }
    return technologyCostWithEffects;
  }

  protected abstract ScienceCost GetTechnologyCost(int number);

  public abstract TechnologyTreeType TreeType { get; }

  public abstract int[] SubTechnologiesIds { get; }

  public virtual int GetPoliticalPowerResearchCostPerTick(int number) => 5;

  public virtual void CompleteTechnology(int number, GameState gameState)
  {
    if (!gameState.technologyQueue.Contains((this.ScienceTreeCurrent, number)) && this.ScienceTreeCurrent != ScienceTree.American)
      throw new Exception("Technology is not in progress, but Complete was called on it");
    gameState.technologies[this.ScienceTreeCurrent][number].state = TechnologyStatus.TechnologyState.Completed;
    gameState.technologies[this.ScienceTreeCurrent][number].researchEndDate = new DateTime?(gameState.date);
    gameState.technologyQueue.Remove((this.ScienceTreeCurrent, number));
  }

  public int GetTotalSubTechnologiesCount => this.TreeType != TechnologyTreeType.OneLine ? 10 : 5;

  public virtual (string condition, bool satisfied) GetAdditionalConditions(
    int number,
    GameState gameState)
  {
    return ((string) null, true);
  }

  public abstract void DoInfluence(GameState gameState);

  public virtual void DeleteResearch(int number, GameState gameState)
  {
    if (gameState.technologies[this.ScienceTreeCurrent][number].state != TechnologyStatus.TechnologyState.InProgess && gameState.technologies[this.ScienceTreeCurrent][number].state != TechnologyStatus.TechnologyState.Completed && !gameState.technologyQueue.Contains((this.ScienceTreeCurrent, number)))
      throw new Exception("Technology is not researched");
    gameState.technologies[this.ScienceTreeCurrent][number].state = TechnologyStatus.TechnologyState.NotStarted;
    gameState.technologies[this.ScienceTreeCurrent][number].researchEndDate = new DateTime?();
    gameState.technologies[this.ScienceTreeCurrent][number].investedCost.civilPoints = 0;
    gameState.technologies[this.ScienceTreeCurrent][number].investedCost.cyberneticPoints = 0;
    gameState.technologies[this.ScienceTreeCurrent][number].investedCost.militaryPoints = 0;
    gameState.technologies[this.ScienceTreeCurrent][number].investedCost.physicPoints = 0;
    if (gameState.technologyQueue.Contains((this.ScienceTreeCurrent, number)))
      gameState.technologyQueue.Remove((this.ScienceTreeCurrent, number));
    ResearchUtils.ProcessResearchQueue(gameState);
  }

  public virtual void CancelResearch(int number, GameState gameState)
  {
    if (gameState.technologies[this.ScienceTreeCurrent][number].state != TechnologyStatus.TechnologyState.InProgess || !gameState.technologyQueue.Contains((this.ScienceTreeCurrent, number)))
      throw new Exception("Technology is not in progress");
    if (gameState.technologies[this.ScienceTreeCurrent][number].investedCost.Sum() == 0)
      gameState.PoliticalPower += 5f;
    gameState.technologies[this.ScienceTreeCurrent][number].state = TechnologyStatus.TechnologyState.NotStarted;
    gameState.technologies[this.ScienceTreeCurrent][number].investedCost.civilPoints = 0;
    gameState.technologies[this.ScienceTreeCurrent][number].investedCost.cyberneticPoints = 0;
    gameState.technologies[this.ScienceTreeCurrent][number].investedCost.militaryPoints = 0;
    gameState.technologies[this.ScienceTreeCurrent][number].investedCost.physicPoints = 0;
    gameState.technologyQueue.Remove((this.ScienceTreeCurrent, number));
    ResearchUtils.ProcessResearchQueue(gameState);
  }

  public virtual void StartResearch(int number, GameState gameState)
  {
    if (gameState.technologies[this.ScienceTreeCurrent][number].state == TechnologyStatus.TechnologyState.InProgess || gameState.technologyQueue.Contains((this.ScienceTreeCurrent, number)))
      throw new Exception("Technology is already in progress");
    gameState.PoliticalPower -= 5f;
    gameState.technologyQueue.Add((this.ScienceTreeCurrent, number));
    gameState.technologies[this.ScienceTreeCurrent][number].state = TechnologyStatus.TechnologyState.InProgess;
  }

  public virtual string GetTechResearchStartConditions(int number, GameState gameState)
  {
    return string.Format(LanguageManager.inst["science_window", "political_points_required"], (object) 5);
  }

  public virtual bool CheckIfTechCanBeCanceled(int number, GameState gameState)
  {
    return gameState.technologyQueue.Contains((this.ScienceTreeCurrent, number));
  }

  private bool IsTechAboveIndexOrCompleted(
    int techNumber,
    int queueIndexToCompare,
    List<(ScienceTree tree, int idInTree)> technologyQueue,
    GameState gameState)
  {
    int index = technologyQueue.FindIndex((Predicate<(ScienceTree, int)>) (x =>
    {
      (ScienceTree tree, int idInTree) tuple = x;
      ScienceTree scienceTreeCurrent = this.ScienceTreeCurrent;
      int num = techNumber;
      return tuple.tree == scienceTreeCurrent && tuple.idInTree == num;
    }));
    return index == -1 ? gameState.technologies[this.ScienceTreeCurrent][techNumber].state == TechnologyStatus.TechnologyState.Completed : index < queueIndexToCompare;
  }

  public bool CheckIfTechCanStayInQueueWithSpecifiedIndex(
    int number,
    List<(ScienceTree tree, int idInTree)> technologyQueue,
    GameState gameState,
    int targetIndex)
  {
    if (this.TreeType == TechnologyTreeType.OneLine)
      return number == 0 || this.IsTechAboveIndexOrCompleted(number - 1, targetIndex, technologyQueue, gameState);
    if (this.TreeType == TechnologyTreeType.TwoLines || this.TreeType == TechnologyTreeType.TwoLinesDiscount)
      return number == 0 || number == 5 || this.IsTechAboveIndexOrCompleted(number - 1, targetIndex, technologyQueue, gameState);
    if (this.TreeType == TechnologyTreeType.TwoLinesOneByOne)
    {
      if (number < 5)
      {
        if (this.IsTechAboveIndexOrCompleted(5, targetIndex, technologyQueue, gameState))
        {
          if (!this.IsTechAboveIndexOrCompleted(9, targetIndex, technologyQueue, gameState))
            return false;
          return number == 0 || this.IsTechAboveIndexOrCompleted(number - 1, targetIndex, technologyQueue, gameState);
        }
        return number == 0 || this.IsTechAboveIndexOrCompleted(number - 1, targetIndex, technologyQueue, gameState);
      }
      if (this.IsTechAboveIndexOrCompleted(0, targetIndex, technologyQueue, gameState))
      {
        if (!this.IsTechAboveIndexOrCompleted(4, targetIndex, technologyQueue, gameState))
          return false;
        return number == 5 || this.IsTechAboveIndexOrCompleted(number - 1, targetIndex, technologyQueue, gameState);
      }
      return number == 5 || this.IsTechAboveIndexOrCompleted(number - 1, targetIndex, technologyQueue, gameState);
    }
    if (this.TreeType != TechnologyTreeType.TwoLinesMutuallyExclusive)
      throw new NotImplementedException();
    if (number < 5)
    {
      if (this.IsTechAboveIndexOrCompleted(5, targetIndex, technologyQueue, gameState))
        return false;
      return number == 0 || this.IsTechAboveIndexOrCompleted(number - 1, targetIndex, technologyQueue, gameState);
    }
    if (this.IsTechAboveIndexOrCompleted(0, targetIndex, technologyQueue, gameState))
      return false;
    return number == 5 || this.IsTechAboveIndexOrCompleted(number - 1, targetIndex, technologyQueue, gameState);
  }

  public bool CheckIfTechCanStayInQueue(int number, GameState gameState)
  {
    int index = gameState.technologyQueue.FindIndex((Predicate<(ScienceTree, int)>) (x =>
    {
      (ScienceTree tree, int idInTree) tuple = x;
      ScienceTree scienceTreeCurrent = this.ScienceTreeCurrent;
      int num = number;
      return tuple.tree == scienceTreeCurrent && tuple.idInTree == num;
    }));
    if (index == -1)
      throw new InvalidOperationException("Technology is not in queue");
    return this.CheckIfTechCanStayInQueueWithSpecifiedIndex(number, gameState.technologyQueue, gameState, index);
  }

  public bool CheckIfTechCanBeAddedToQueue(int number, GameState gameState)
  {
    return (double) gameState.PoliticalPower >= 5.0 && this.CanBeResearchedByPlayer && this.GetAdditionalConditions(number, gameState).satisfied && this.CheckIfTechCanStayInQueueWithSpecifiedIndex(number, gameState.technologyQueue, gameState, gameState.technologyQueue.Count);
  }

  public bool CheckIfSciencePointsCanBeInvested(int number, GameState gameState)
  {
    if (this.TreeType == TechnologyTreeType.OneLine)
      return number == 0 || gameState.technologies[this.ScienceTreeCurrent][number - 1].state == TechnologyStatus.TechnologyState.Completed;
    if (this.TreeType == TechnologyTreeType.TwoLines || this.TreeType == TechnologyTreeType.TwoLinesDiscount)
      return number == 0 || number == 5 || gameState.technologies[this.ScienceTreeCurrent][number - 1].state == TechnologyStatus.TechnologyState.Completed;
    if (this.TreeType == TechnologyTreeType.TwoLinesOneByOne)
    {
      if (number < 5)
      {
        if (IsTechAboveInQueue(5, number))
        {
          if (gameState.technologies[this.ScienceTreeCurrent][9].state != TechnologyStatus.TechnologyState.Completed)
            return false;
          return number == 0 || gameState.technologies[this.ScienceTreeCurrent][number - 1].state == TechnologyStatus.TechnologyState.Completed;
        }
        return number == 0 || gameState.technologies[this.ScienceTreeCurrent][number - 1].state == TechnologyStatus.TechnologyState.Completed;
      }
      if (IsTechAboveInQueue(0, number))
      {
        if (gameState.technologies[this.ScienceTreeCurrent][4].state != TechnologyStatus.TechnologyState.Completed)
          return false;
        return number == 5 || gameState.technologies[this.ScienceTreeCurrent][number - 1].state == TechnologyStatus.TechnologyState.Completed;
      }
      return number == 5 || gameState.technologies[this.ScienceTreeCurrent][number - 1].state == TechnologyStatus.TechnologyState.Completed;
    }
    if (this.TreeType != TechnologyTreeType.TwoLinesMutuallyExclusive)
      throw new NotImplementedException();
    if (number < 5)
    {
      if (gameState.technologies[this.ScienceTreeCurrent][5].state != TechnologyStatus.TechnologyState.NotStarted)
        return false;
      return number == 0 || gameState.technologies[this.ScienceTreeCurrent][number - 1].state == TechnologyStatus.TechnologyState.Completed;
    }
    if (gameState.technologies[this.ScienceTreeCurrent][0].state != TechnologyStatus.TechnologyState.NotStarted)
      return false;
    return number == 5 || gameState.technologies[this.ScienceTreeCurrent][number - 1].state == TechnologyStatus.TechnologyState.Completed;

    bool IsTechAboveInQueue(int number, int currentNumber)
    {
      int index1 = gameState.technologyQueue.FindIndex((Predicate<(ScienceTree, int)>) (x =>
      {
        (ScienceTree tree, int idInTree) tuple = x;
        ScienceTree scienceTreeCurrent = this.ScienceTreeCurrent;
        int num = currentNumber;
        return tuple.tree == scienceTreeCurrent && tuple.idInTree == num;
      }));
      int index2 = gameState.technologyQueue.FindIndex((Predicate<(ScienceTree, int)>) (x =>
      {
        (ScienceTree tree, int idInTree) tuple = x;
        ScienceTree scienceTreeCurrent = this.ScienceTreeCurrent;
        int num = number;
        return tuple.tree == scienceTreeCurrent && tuple.idInTree == num;
      }));
      if (gameState.technologies[this.ScienceTreeCurrent][number].state == TechnologyStatus.TechnologyState.Completed)
        return true;
      if (index1 == -1 && index2 == -1)
        return false;
      if (index1 != -1 && index2 != -1)
        return index2 < index1;
      return index1 == -1;
    }
  }

  public bool StartedOneAndNotFinished(GameState gameState)
  {
    int num = gameState.technologies[this.ScienceTreeCurrent][0].state != 0 ? 1 : 0;
    bool flag1 = gameState.technologies[this.ScienceTreeCurrent][5].state != 0;
    bool flag2 = gameState.technologies[this.ScienceTreeCurrent][4].state == TechnologyStatus.TechnologyState.Completed;
    bool flag3 = gameState.technologies[this.ScienceTreeCurrent][9].state == TechnologyStatus.TechnologyState.Completed;
    if (num != 0 && !flag2 && !flag3)
      return true;
    return flag1 && !flag3 && !flag2;
  }

  public virtual bool CheckIfSecondBranchActive(GameState gameState)
  {
    TechnologyStatus[] technology = GameStateManager.inst.GameState.technologies[this.ScienceTreeCurrent];
    return this.TreeType == TechnologyTreeType.TwoLinesOneByOne ? technology[0].state == TechnologyStatus.TechnologyState.NotStarted && technology[5].state == TechnologyStatus.TechnologyState.NotStarted || technology[4].state == TechnologyStatus.TechnologyState.Completed || technology[9].state == TechnologyStatus.TechnologyState.Completed : this.TreeType != TechnologyTreeType.TwoLinesOneByOne || technology[0].state == TechnologyStatus.TechnologyState.NotStarted && technology[5].state == TechnologyStatus.TechnologyState.NotStarted || technology[4].state == TechnologyStatus.TechnologyState.Completed || technology[9].state == TechnologyStatus.TechnologyState.Completed;
  }
}

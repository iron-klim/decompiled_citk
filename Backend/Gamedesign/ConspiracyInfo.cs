using System;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign;

public class ConspiracyInfo
{
  public ConspiracyType type;
  public bool wasFoundByKGB;
  public bool raisedLastStep = true;
  public Characters? conspiracyPoliticTarget;
  public (DoctrineType, DoctrineState)? conspiracyLawTarget;
  public HashSet<Characters> members = new HashSet<Characters>();
  public Characters? leader;
  public float power;
  public DateTime dateStart = DateTime.MinValue;
  public HashSet<Characters> fobiddenToEnter = new HashSet<Characters>();
  public ConspiracyInfo.ConspiracyStatus status;

  public enum ConspiracyStatus
  {
    NotNeedAnything,
    NeedEvent,
    EventDone,
  }
}

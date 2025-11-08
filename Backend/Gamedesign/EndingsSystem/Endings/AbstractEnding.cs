using Frontend.Ending;
using System;
using System.Collections.Generic;
using System.Reflection;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem.Endings;

public abstract class AbstractEnding
{
  public virtual bool CanContinueGameAfterEnding => false;

  public int EndingNumber
  {
    get
    {
      return ((EndingAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (EndingAttribute))).endingNumber;
    }
  }

  public abstract bool TestConditions(GameState gameState);

  public abstract List<EndingDrawInfo> GetEndingDrawInfos(GameState gameState);
}

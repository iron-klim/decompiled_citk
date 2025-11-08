using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.ConspiracySystem.Conspiracies.GameConspiracies;

[Conspiracy(ConspiracyType.PutschAgainstThePlayer)]
public class Conspiracy5 : AbstractConspiracy
{
  public override bool AvalibleForPlayer => false;

  public override bool AvalibleWhenSpecialReqs => false;

  public override bool GetConditionsToSucced(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    return !this.GetConditionsToStop(gameState, conspiracyInfo) && (double) conspiracyInfo.power >= 100.0;
  }

  public override (bool, string) GetStatusAndDescriptionForPlayer(
    GameState gameState,
    Characters target)
  {
    throw new NotImplementedException();
  }

  public override void EndConspiracy(
    GameState gameState,
    ConspiracyInfo conspiracyInfo,
    bool wasSuccessful)
  {
    if (wasSuccessful)
    {
      if (conspiracyInfo.status == ConspiracyInfo.ConspiracyStatus.NotNeedAnything)
      {
        conspiracyInfo.status = ConspiracyInfo.ConspiracyStatus.NeedEvent;
        EventManager.inst.ProccessEventImmediately(gameState, 15, false, false);
      }
      else
      {
        if (conspiracyInfo.status != ConspiracyInfo.ConspiracyStatus.EventDone)
          return;
        base.EndConspiracy(gameState, conspiracyInfo, wasSuccessful);
      }
    }
    else
      base.EndConspiracy(gameState, conspiracyInfo, wasSuccessful);
  }

  public override bool GetConditionsToStop(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    return base.GetConditionsToStop(gameState, conspiracyInfo) || (double) conspiracyInfo.power < 0.0;
  }

  public override int GetPowerChange(GameState gameState, ConspiracyInfo conspiracyInfo)
  {
    IEnumerable<KeyValuePair<Characters, CharacterInfo>> source = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter)).OrderByDescending<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Value.Power)).Take<KeyValuePair<Characters, CharacterInfo>>(20).Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => !conspiracyInfo.members.Contains(pol.Key)));
    return (double) conspiracyInfo.members.Where<Characters>((Func<Characters, bool>) (mem => mem != gameState.gameCharacter)).Sum<Characters>((Func<Characters, float>) (mem => PoliticUtils.GetPowerByIntrigue(gameState, gameState.characters[mem], 5f))) > (double) source.Sum<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => PoliticUtils.GetPowerByIntrigue(gameState, pol.Value, 5f))) ? 4 * gameState.characters[conspiracyInfo.leader.Value].charLevel[CharacterInfo.PoliticCharacteristic.Intrigue] + 1 : -5;
  }
}

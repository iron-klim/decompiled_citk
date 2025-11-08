using Backend.Gamedesign;

#nullable disable
namespace Frontend.Map;

public interface IMapFeature
{
  void Repaint(GameState gameState);
}

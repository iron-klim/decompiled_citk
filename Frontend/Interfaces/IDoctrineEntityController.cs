using Backend.Gamedesign;

#nullable disable
namespace Frontend.Interfaces;

public interface IDoctrineEntityController
{
  void ShowPopUp(DoctrineType doctrine);

  void HidePopUp(DoctrineType doctrine);

  void Press(DoctrineType doctrine);
}

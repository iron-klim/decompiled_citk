using System.Collections;

#nullable disable
namespace Backend.Interfaces;

public interface IInitializable
{
  IEnumerator Initialize();
}

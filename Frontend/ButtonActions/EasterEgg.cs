using Backend.Managers;
using UnityEngine;

#nullable disable
namespace Frontend.ButtonActions;

public class EasterEgg : MonoBehaviour
{
  private static readonly string text = "<align=\"left\">программа\n\tпроцедура ностальгеймспривет = проц()\n\t\tначало\n\t\t\tпечатьмс(стр8 \"Это - пасхальное яйцо в виде привета от NG!\")\n\t\tконец;\n\n\tностальгеймспривет()\nконец\n";

  public void DoAction()
  {
    MessageManager.inst.AddMessage(new MessageManager.Message()
    {
      headerText = "«Эль-76»",
      messageText = EasterEgg.text,
      firstButtonText = LanguageManager.inst["system", "OK"]
    });
  }
}

using Backend.Managers;
using Backend.OtherUtils;
using System.Collections.Generic;
using System.IO;

#nullable disable
namespace Backend.Mod.ModCreation;

public static class ModValidatorUtils
{
  public static Dictionary<string, string> ValidateNewMod(
    ModInfo modInfo,
    string path,
    bool isUpdating = false,
    string steamId = "")
  {
    Dictionary<string, string> dictionary = new Dictionary<string, string>();
    if (isUpdating && string.IsNullOrWhiteSpace(steamId))
      dictionary.Add(nameof (steamId), LanguageManager.inst["mod_creation", "mod_steam_id_empty"]);
    if (string.IsNullOrWhiteSpace(modInfo.displayedName))
      dictionary.Add("name", LanguageManager.inst["mod_creation", "mod_name_empty"]);
    if (string.IsNullOrWhiteSpace(modInfo.id))
      dictionary.Add("id", LanguageManager.inst["mod_creation", "mod_id_empty"]);
    if (!Directory.Exists(path))
    {
      dictionary.Add(nameof (path), LanguageManager.inst["mod_creation", "directory_not_found"]);
      return dictionary;
    }
    if (!File.Exists(Path.Combine(path, "icon.png")))
      dictionary.Add("icon", LanguageManager.inst["mod_creation", "icon_png_not_found"]);
    else if (new FileInfo(Path.Combine(path, "icon.png")).Length >= 1048575L /*0x0FFFFF*/)
      dictionary.Add("icon", LanguageManager.inst["mod_creation", "icon_png_too_long"]);
    if (modInfo.modType == ModInfo.ModType.CSharp && !File.Exists(Path.Combine(path, "code.dll")))
      dictionary.Add("codedll", LanguageManager.inst["mod_creation", "code_dll_not_found"]);
    if (modInfo.modType == ModInfo.ModType.Translation && !File.Exists(Path.Combine(path, "text.xml")))
      dictionary.Add("textxml", LanguageManager.inst["mod_creation", "text_xml_not_found"]);
    int[] result;
    if (!string.IsNullOrWhiteSpace(modInfo.version) && !VersionUtils.TryParseVersion(out result, modInfo.version))
      dictionary.Add("ver", LanguageManager.inst["mod_creation", "version_incorrect"]);
    if (!string.IsNullOrWhiteSpace(modInfo.minVersion) && !VersionUtils.TryParseVersion(out result, modInfo.minVersion))
      dictionary.Add("ver", LanguageManager.inst["mod_creation", "version_incorrect"]);
    if (!string.IsNullOrWhiteSpace(modInfo.maxVersion) && !VersionUtils.TryParseVersion(out result, modInfo.maxVersion))
      dictionary.Add("ver", LanguageManager.inst["mod_creation", "version_incorrect"]);
    return dictionary;
  }
}

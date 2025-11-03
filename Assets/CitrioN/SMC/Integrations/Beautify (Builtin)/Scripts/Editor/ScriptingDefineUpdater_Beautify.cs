using CitrioN.Common.Editor;
using System.Linq;
using UnityEditor;

namespace CitrioN.SettingsMenuCreator.Integrations.Editor
{
  [InitializeOnLoad]
  public static class BeautifyScriptingDefineUpdater
  {
    public const string relativeFilePathWithTypeExtension = "Beautify/Scripts/Beautify.cs";

    public const string define = "SMC_BEAUTIFY_BI_INTEGRATION";

    static BeautifyScriptingDefineUpdater()
    {
      if (EditorApplication.isPlayingOrWillChangePlaymode) { return; }

      CheckForScriptingDefine();
    }

    private static void CheckForScriptingDefine()
    {
      AssetScriptingDefineUtility.UpdateScriptingDefineForAnyAsset(relativeFilePathWithTypeExtension, define);
    }
  }

  public class BeautifyScriptingDefineRemover : AssetPostprocessor
  {
    static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets,
                                       string[] movedAssets, string[] movedFromAssetPaths)
    {
      if (deletedAssets != null && deletedAssets.Contains($"Assets/{BeautifyScriptingDefineUpdater.relativeFilePathWithTypeExtension}"))
      {
        AssetScriptingDefineUtility.UpdateScriptingDefineSymbols(BeautifyScriptingDefineUpdater.define, false);
      }
    }
  }
}
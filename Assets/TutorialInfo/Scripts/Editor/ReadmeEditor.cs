// [BEST PRACTICE] Grouped using statements.
using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Custom editor for the Readme ScriptableObject.
/// It provides a nicely formatted inspector view for readme files and includes
/// functionality to automatically select the readme on project load and clean up tutorial assets.
/// </summary>
[CustomEditor(typeof(Readme))]
[InitializeOnLoad]
public class ReadmeEditor : Editor 
{
    // [BEST PRACTICE] Use constants for magic strings to improve maintainability.
    private const string SessionStateKey_ShowedReadme = "ReadmeEditor.showedReadme";
    private const string ReadmeSearchQuery = $"t:{nameof(Readme)}";
    private const string DefaultReadmePath = "Assets/TutorialInfo";
    private const string LayoutPath = "TutorialInfo/Layout.wlt";
    private const float Space = 16f;

    /// <summary>
    /// A static constructor is called by [InitializeOnLoad] when the editor loads.
    /// </summary>
    static ReadmeEditor()
    {
        // Use a delayCall to ensure the editor is fully initialized before we try to select an asset.
        EditorApplication.delayCall += SelectReadmeAutomatically;
    }

    /// <summary>
    /// Static class to hold GUIStyles. This prevents re-initialization and reduces GC allocation.
    /// </summary>
    private static class Styles
    {
        public static readonly GUIStyle TitleStyle;
        public static readonly GUIStyle HeadingStyle;
        public static readonly GUIStyle BodyStyle;
        public static readonly GUIStyle LinkStyle;
        public static readonly GUIStyle ButtonStyle;

        static Styles()
        {
            BodyStyle = new GUIStyle(EditorStyles.label)
            {
                wordWrap = true,
                fontSize = 14,
                richText = true
            };
            
            TitleStyle = new GUIStyle(BodyStyle)
            {
                fontSize = 26,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };
            
            HeadingStyle = new GUIStyle(BodyStyle)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold
            };
            
            LinkStyle = new GUIStyle(BodyStyle)
            {
                wordWrap = false,
                stretchWidth = false,
                normal = { textColor = new Color(0x00 / 255f, 0x78 / 255f, 0xDA / 255f, 1f) }
            };
            
            ButtonStyle = new GUIStyle(EditorStyles.miniButton)
            {
                fontStyle = FontStyle.Bold,
            };
        }
    }

    private static void SelectReadmeAutomatically()
    {
        if (SessionState.GetBool(SessionStateKey_ShowedReadme, false))
        {
            return;
        }
        
        Readme readme = SelectReadme();
        SessionState.SetBool(SessionStateKey_ShowedReadme, true);

        if (readme != null && !readme.loadedLayout)
        {
            LoadLayout();
            readme.loadedLayout = true;
        }
    }

    private static void LoadLayout()
    {
        // [ERROR CHECKING & BEST PRACTICE] This reflection is fragile and can break in future Unity versions.
        // It's wrapped in a try-catch block to prevent editor errors.
        try
        {
            Assembly editorAssembly = typeof(EditorApplication).Assembly;
            Type windowLayoutType = editorAssembly.GetType("UnityEditor.WindowLayout", true);
            MethodInfo loadLayoutMethod = windowLayoutType.GetMethod("LoadWindowLayout", BindingFlags.Public | BindingFlags.Static);
            
            if (loadLayoutMethod == null)
            {
                Debug.LogWarning("Could not find internal method 'WindowLayout.LoadWindowLayout'. The tutorial layout could not be loaded.");
                return;
            }
            
            string layoutAssetPath = Path.Combine(Application.dataPath, LayoutPath);
            loadLayoutMethod.Invoke(null, new object[] { layoutAssetPath, false });
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to load window layout due to reflection error: {ex.Message}");
        }
    }

    private static Readme SelectReadme()
    {
        string[] guids = AssetDatabase.FindAssets(ReadmeSearchQuery);
        
        // [ERROR CHECKING] Handle cases with 0 or >1 Readme assets gracefully.
        if (guids.Length == 0)
        {
            Debug.Log("Couldn't find a Readme asset in the project.");
            return null;
        }
        
        if (guids.Length > 1)
        {
            Debug.LogWarning("Found multiple Readme assets. Please ensure only one exists for auto-selection to work correctly.");
            return null;
        }
        
        string assetPath = AssetDatabase.GUIDToAssetPath(guids[0]);
        var readmeObject = AssetDatabase.LoadAssetAtPath<Readme>(assetPath);
        
        if (readmeObject != null)
        {
            Selection.activeObject = readmeObject;
        }
        
        return readmeObject;
    }

    private static void RemoveTutorial()
    {
        string dialogMessage = $"All contents under the '{DefaultReadmePath}' directory will be moved to the trash. Are you sure you want to proceed?";
        
        if (!EditorUtility.DisplayDialog("Remove Readme Assets", dialogMessage, "Proceed", "Cancel"))
        {
            return;
        }
        
        // [BEST PRACTICE & ERROR CHECKING] Use AssetDatabase API for safe asset deletion.
        // This correctly handles meta files and updates the asset database.
        if (AssetDatabase.IsValidFolder(DefaultReadmePath))
        {
            if (AssetDatabase.MoveAssetToTrash(DefaultReadmePath))
            {
                Debug.Log($"Successfully removed the '{DefaultReadmePath}' directory.");
            }
            else
            {
                Debug.LogError($"Failed to remove the '{DefaultReadmePath}' directory.");
            }
        }
        else
        {
            Debug.Log($"Could not find the Readme folder at '{DefaultReadmePath}'. It may have already been removed.");
        }
    }

    protected override void OnHeaderGUI()
    {
        var readme = target as Readme;
        if (readme == null) return;
        
        // [PERFORMANCE & READABILITY] Using the static Styles class.
        float iconWidth = Mathf.Min(EditorGUIUtility.currentViewWidth / 3f - 20f, 128f);

        GUILayout.BeginHorizontal("In BigTitle");
        {
            if (readme.icon != null)
            {
                GUILayout.Label(readme.icon, GUILayout.Width(iconWidth), GUILayout.Height(iconWidth));
            }
            
            GUILayout.Space(Space);
            GUILayout.BeginVertical();
            {
                GUILayout.FlexibleSpace();
                GUILayout.Label(readme.title, Styles.TitleStyle);
                GUILayout.FlexibleSpace();
            }
            GUILayout.EndVertical();
            GUILayout.FlexibleSpace();
        }
        GUILayout.EndHorizontal();
    }

    public override void OnInspectorGUI()
    {
        var readme = target as Readme;
        if (readme == null) return;
        
        // [PERFORMANCE & READABILITY] Using the static Styles class, no need for Init().
        foreach (var section in readme.sections)
        {
            // [READABILITY] Use IsNullOrWhiteSpace for more robust string checking.
            if (!string.IsNullOrWhiteSpace(section.heading))
            {
                GUILayout.Label(section.heading, Styles.HeadingStyle);
            }
            
            if (!string.IsNullOrWhiteSpace(section.text))
            {
                GUILayout.Label(section.text, Styles.BodyStyle);
            }
            
            if (!string.IsNullOrWhiteSpace(section.linkText))
            {
                if (LinkLabel(new GUIContent(section.linkText)))
                {
                    Application.OpenURL(section.url);
                }
            }
            
            GUILayout.Space(Space);
        }

        if (GUILayout.Button("Remove Readme Assets", Styles.ButtonStyle))
        {
            RemoveTutorial();
        }
    }

    private bool LinkLabel(GUIContent label, params GUILayoutOption[] options)
    {
        Rect position = GUILayoutUtility.GetRect(label, Styles.LinkStyle, options);

        Handles.BeginGUI();
        Handles.color = Styles.LinkStyle.normal.textColor;
        Handles.DrawLine(new Vector3(position.xMin, position.yMax), new Vector3(position.xMax, position.yMax));
        Handles.EndGUI();

        EditorGUIUtility.AddCursorRect(position, MouseCursor.Link);

        return GUI.Button(position, label, Styles.LinkStyle);
    }
}
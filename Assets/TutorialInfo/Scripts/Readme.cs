using System;
using UnityEngine;

// Best Practice: Use a namespace to prevent naming conflicts.
namespace YourProject.EditorTools
{
    /// <summary>
    /// A ScriptableObject that holds data for a custom "Readme" asset,
    /// typically used for package or project documentation within the Unity Editor.
    /// </summary>
    [CreateAssetMenu(fileName = "New Readme", menuName = "Utilities/Readme")]
    public class Readme : ScriptableObject
    {
        // --- Fields ---
        [Header("General")]
        [SerializeField]
        [Tooltip("The icon to display at the top of the readme.")]
        private Texture2D icon = null;
        
        [SerializeField]
        [Tooltip("The main title of the readme.")]
        private string title = "New Readme";
        
        [Header("Content")]
        [SerializeField]
        private Section[] sections = Array.Empty<Section>();
        
        /// <summary>
        /// A transient flag used by a custom editor to track layout state.
        /// It is not serialized with the asset.
        /// </summary>
        [NonSerialized]
        public bool loadedLayout;
        
        // --- Properties for Public Access ---
        public Texture2D Icon => icon;
        public string Title => title;
        public Section[] Sections => sections;
        
        /// <summary>
        /// Represents a single section of content within the Readme,
        /// containing a heading, body text, and an optional link.
        /// </summary>
        [Serializable]
        public class Section
        {
            [SerializeField]
            [Tooltip("The heading for this section.")]
            private string heading = "New Section";
            
            [SerializeField]
            [Tooltip("The main body of text for this section. Supports rich text.")]
            [TextArea(3, 10)] // Readability: Makes the text field a multi-line text area.
            private string text = string.Empty;
            
            [SerializeField]
            [Tooltip("The display text for the hyperlink (e.g., 'View Documentation').")]
            private string linkText = string.Empty;
            
            [SerializeField]
            [Tooltip("The URL that the link should point to (e.g., 'https://docs.unity3d.com').")]
            private string url = string.Empty;
            
            // Public read-only properties for safe external access.
            public string Heading => heading;
            public string Text => text;
            public string LinkText => linkText;
            public string URL => url;
        }
    }
}
// ItemDatabaseEditor.cs (Must be in an "Editor" folder)
using UnityEngine;
using UnityEditor;
using System.Linq;

[CustomEditor(typeof(ItemDatabase))]
public class ItemDatabaseEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Draw the default inspector elements
        DrawDefaultInspector();
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Database Management", EditorStyles.boldLabel);
        
        ItemDatabase database = (ItemDatabase)target;
        
        if (GUILayout.Button("Find and Add All Items"))
        {
            FindAndAddAllItems(database);
        }
        
        if (GUILayout.Button("Assign Unique IDs to All Items"))
        {
            AssignUniqueIDs(database);
        }
    }
    
    private void FindAndAddAllItems(ItemDatabase database)
    {
        // Find all assets of type ItemData in the project
        string[] guids = AssetDatabase.FindAssets("t:ItemData");
        var itemsProperty = serializedObject.FindProperty("items");
        itemsProperty.ClearArray(); // Clear the existing list
        
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            ItemData item = AssetDatabase.LoadAssetAtPath<ItemData>(path);
            if (item != null)
            {
                itemsProperty.InsertArrayElementAtIndex(i);
                itemsProperty.GetArrayElementAtIndex(i).objectReferenceValue = item;
            }
        }
        
        serializedObject.ApplyModifiedProperties(); // Apply changes to the serialized object
        Debug.Log($"[ItemDatabaseEditor] Found and added {guids.Length} items to the database.");
    }
    
    private void AssignUniqueIDs(ItemDatabase database)
    {
        var itemsProperty = serializedObject.FindProperty("items");
        var existingIDs = new System.Collections.Generic.HashSet<int>();
        int nextID = 0;
        
        for (int i = 0; i < itemsProperty.arraySize; i++)
        {
            var itemProp = itemsProperty.GetArrayElementAtIndex(i);
            ItemData item = itemProp.objectReferenceValue as ItemData;
            if (item == null) continue;
            
            // Find the next available ID
            while (existingIDs.Contains(nextID))
            {
                nextID++;
            }
            
            // Use reflection to set the internal 'ID' property
            var idProp = new SerializedObject(item).FindProperty("<ID>k__BackingField");
            idProp.intValue = nextID;
            idProp.serializedObject.ApplyModifiedProperties();
            
            existingIDs.Add(nextID);
            EditorUtility.SetDirty(item); // Mark the ItemData asset as changed
        }
        
        serializedObject.ApplyModifiedProperties();
        Debug.Log($"[ItemDatabaseEditor] Assigned unique IDs to {itemsProperty.arraySize} items.");
    }
}
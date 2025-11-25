using Library;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(SGuid))]
public class SGuidPropertyDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        SerializedProperty idProp = property.FindPropertyRelative("GuidString");

        // Find the object based on ID (editor only)
        GuidObjectSO currentObj = FindObjectById(idProp.stringValue);

        EditorGUI.BeginProperty(position, label, property);
        EditorGUI.BeginChangeCheck();

        // Draw the object reference field
        GuidObjectSO selected = (GuidObjectSO)EditorGUI.ObjectField(position, label, currentObj, typeof(GuidObjectSO), false);

        if (EditorGUI.EndChangeCheck())
        {
            if (selected != null)
                idProp.stringValue = selected.Guid.GuidString; // store only ID
            else
                idProp.stringValue = "";          // no reference
        }

        EditorGUI.EndProperty();
    }

    private GuidObjectSO FindObjectById(string guidString)
    {
        if (string.IsNullOrEmpty(guidString)) 
            return null;

        string[] guids = AssetDatabase.FindAssets("t:GuidObjectSO");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GuidObjectSO obj = AssetDatabase.LoadAssetAtPath<GuidObjectSO>(path);

            if (obj != null && obj.Guid.GuidString == guidString)
                return obj;
        }

        return null;
    }
}

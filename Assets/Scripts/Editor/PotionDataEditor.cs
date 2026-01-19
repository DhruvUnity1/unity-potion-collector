using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(PotionData))]
public class PotionDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        PotionData data = (PotionData)target;

        EditorGUILayout.LabelField("Potion Configuration", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        data.potionName = EditorGUILayout.TextField("Potion Name", data.potionName);
        data.potency = EditorGUILayout.IntSlider("Potency", data.potency, 1, 100);
        data.scoreValue = EditorGUILayout.IntField("Score Value", data.scoreValue);
        
        EditorGUILayout.Space();
        data.icon = (Sprite)EditorGUILayout.ObjectField("Icon", data.icon, typeof(Sprite), false);
        data.prefab = (GameObject)EditorGUILayout.ObjectField("Prefab", data.prefab, typeof(GameObject), false);
        data.potionColor = EditorGUILayout.ColorField("Potion Color", data.potionColor);
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Description", EditorStyles.boldLabel);
        data.description = EditorGUILayout.TextArea(data.description, GUILayout.Height(60));

        if (GUI.changed)
        {
            EditorUtility.SetDirty(data);
        }
    }
}
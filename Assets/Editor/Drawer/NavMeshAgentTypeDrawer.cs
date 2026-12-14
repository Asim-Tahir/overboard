using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

using Overboard.Attributes;

namespace Overboard.Editor.Drawer
{
  [CustomPropertyDrawer(typeof(NavMeshAgentTypeAttribute))]
  public sealed class NavMeshAgentTypeDrawer : PropertyDrawer
  {
    public override void OnGUI(
      Rect position,
      SerializedProperty property,
      GUIContent label
    )
    {
      if (property.propertyType != SerializedPropertyType.Integer)
      {
        EditorGUI.HelpBox(
          position,
          "NavMeshAgentTypeAttribute supports int fields only.",
          MessageType.Error
        );
        return;
      }

      EditorGUI.BeginProperty(position, label, property);

      var agentTypes = GetAgentTypes(property.intValue, out int selectedIndex);
      var options = new GUIContent[agentTypes.Length];
      for (int i = 0; i < agentTypes.Length; i++)
        options[i] = new GUIContent(agentTypes[i].Name);

      EditorGUI.BeginChangeCheck();
      int newIndex = EditorGUI.Popup(position, label, selectedIndex, options);
      if (EditorGUI.EndChangeCheck())
        property.intValue = agentTypes[newIndex].Id;

      EditorGUI.EndProperty();
    }

    private static (string Name, int Id)[] GetAgentTypes(
      int currentId,
      out int selectedIndex
    )
    {
      var agentTypes = new List<(string Name, int Id)>();

      int count = NavMesh.GetSettingsCount();
      for (int i = 0; i < count; i++)
      {
        int id = NavMesh.GetSettingsByIndex(i).agentTypeID;
        string name = NavMesh.GetSettingsNameFromID(id);
        if (string.IsNullOrWhiteSpace(name))
          name = $"Agent Type {id}";

        agentTypes.Add((name, id));
      }

      selectedIndex = agentTypes.FindIndex(agentType => agentType.Id == currentId);

      if (selectedIndex < 0)
      {
        // Stale or deleted agent type: surface it instead of silently snapping
        // to the first entry. The stored ID is kept until a real type is picked.
        agentTypes.Insert(0, ($"Missing ({currentId})", currentId));
        selectedIndex = 0;
      }

      return agentTypes.ToArray();
    }
  }
}

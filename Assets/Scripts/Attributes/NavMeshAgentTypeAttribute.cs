using System;
using UnityEngine;

namespace Overboard.Attributes
{
  /// <summary>
  /// Draws an int agentTypeID field as a popup of NavMesh agent type names
  /// (Project Settings &gt; AI &gt; Agent Types), storing the selected type's ID.
  /// Like NaughtyAttributes' Layer attribute, but for agent types.
  /// Usage: [SerializeField, NavMeshAgentType] private int _agentTypeID;
  /// </summary>
  [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
  public sealed class NavMeshAgentTypeAttribute : PropertyAttribute
  {
  }
}

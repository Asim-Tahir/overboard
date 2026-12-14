using UnityEngine;

using Overboard.Skateboard;

namespace Overboard.Rival
{
  [CreateAssetMenu(fileName = "Rival", menuName = "Rival/Base")]
  public class RivalSO : ScriptableObject
  {
    [Header("Basic Info")]
    public string Name;

    [Header("Pairs")]
    public CharacterSO Character;
    public SkateboardSO Skateboard;

    [Header("Stats")]
    public float Pace = 9f;
  }
}

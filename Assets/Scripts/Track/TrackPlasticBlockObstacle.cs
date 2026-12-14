using UnityEngine;
using UnityEditor;
using UnityEngine.AI;
using NaughtyAttributes;

namespace Overboard.Track
{
  /// <summary>
  /// Builds a row of plastic blocks along local X and fits a BoxCollider +
  /// NavMeshObstacle (static carving) to the row on this parent object.
  /// </summary>
  [RequireComponent(typeof(NavMeshObstacle))]
  [RequireComponent(typeof(BoxCollider))]
  public class TrackPlasticBlockObstacle : MonoBehaviour
  {
    [SerializeField] private GameObject _plasticBlockPrefab;

    [SerializeField, MinValue(1)]
    [Tooltip("Number of plastic blocks in the row.")]
    private int _blockCount = 1;

    [SerializeField, MinValue(0.0001f)]
    [Tooltip("Extra gap between neighbouring blocks (edge to edge).")]
    private float _blockPadding;

    private BoxCollider _collider;
    private NavMeshObstacle _navMeshObstacle;

    private void Awake()
    {
      _collider = GetComponent<BoxCollider>();
      _navMeshObstacle = GetComponent<NavMeshObstacle>();
    }

    private void OnValidate()
    {
      _blockCount = Mathf.Max(1, _blockCount);
      _blockPadding = Mathf.Max(0.0001f, _blockPadding);

      if (_plasticBlockPrefab == null)
        Debug.LogWarning($"[{nameof(TrackPlasticBlockObstacle)}] no plastic block prefab assigned on {name}.", this);
    }

    [Button("Generate Plastic Blocks")]
    private void GeneratePlasticBlocks()
    {
      if (_plasticBlockPrefab == null)
        return;

      var bounds = GetPrefabBounds(_plasticBlockPrefab);
      float step = bounds.size.x + _blockPadding;
      float totalSpan = step * _blockCount - _blockPadding;

      ClearBlocks();

      for (int i = 0; i < _blockCount; i++)
      {
        var block = CreateBlock();
        block.name = $"PlasticBlock_{i:00}";
        block.transform.SetParent(transform, false);
        block.transform.SetLocalPositionAndRotation(
          new Vector3(-totalSpan * 0.5f + bounds.size.x * 0.5f + i * step, -bounds.min.y, 0f),
          Quaternion.identity
        );
        block.transform.localScale = Vector3.one;
      }

      var center = new Vector3(0f, bounds.center.y - bounds.min.y, bounds.center.z);
      var size = new Vector3(totalSpan, bounds.size.y, bounds.size.z);

      _collider.center = center;
      _collider.size = size;

      _navMeshObstacle.shape = NavMeshObstacleShape.Box;
      _navMeshObstacle.center = center;
      _navMeshObstacle.size = size;
      _navMeshObstacle.carveOnlyStationary = true;
      _navMeshObstacle.carving = true;
    }

    private void ClearBlocks()
    {
      for (int i = transform.childCount - 1; i >= 0; i--)
      {
        var child = transform.GetChild(i);
        if (!child.name.StartsWith("PlasticBlock_"))
          continue;

#if UNITY_EDITOR
        if (!Application.isPlaying)
          DestroyImmediate(child.gameObject);
        else
          Destroy(child.gameObject);
#else
      Destroy(child.gameObject);
#endif
      }
    }

    private GameObject CreateBlock()
    {
#if UNITY_EDITOR
      if (!Application.isPlaying)
        return (GameObject)PrefabUtility.InstantiatePrefab(_plasticBlockPrefab, transform);
#endif
      var block = Instantiate(_plasticBlockPrefab);
      block.transform.SetParent(transform, false);
      return block;
    }

    private static Bounds GetPrefabBounds(GameObject prefab)
    {
      var bounds = new Bounds();
      bool first = true;

      foreach (var renderer in prefab.GetComponentsInChildren<Renderer>(true))
      {
        if (first)
        {
          bounds = renderer.bounds;
          first = false;
        }
        else
        {
          bounds.Encapsulate(renderer.bounds);
        }
      }

      return bounds;
    }
  }
}

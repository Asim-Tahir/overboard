using System.Collections.Generic;
using UnityEngine;

namespace Overboard.Skateboard
{
  public class SkateboardMaterialController : MonoBehaviour
  {
    [SerializeField]
    private Renderer _frontLeftWheelRenderer,
                    _frontRightWheelRenderer,
                    _backLeftWheelRenderer,
                    _backRightWheelRenderer,
                    _deckRenderer;

    public void AssignMaterials(SkateboardSO skateboard)
    {
      if (skateboard != null)
      {
        if (skateboard.WheelMaterial != null)
        {
          if (_frontLeftWheelRenderer != null)
          {
            _frontLeftWheelRenderer.sharedMaterial = skateboard.WheelMaterial;
          }

          if (_frontRightWheelRenderer != null)
          {
            _frontRightWheelRenderer.sharedMaterial = skateboard.WheelMaterial;
          }

          if (_backLeftWheelRenderer != null)
          {
            _backLeftWheelRenderer.sharedMaterial = skateboard.WheelMaterial;
          }

          if (_backRightWheelRenderer != null)
          {
            _backRightWheelRenderer.sharedMaterial = skateboard.WheelMaterial;
          }
        }

        if (_deckRenderer != null)
        {
          var deckSharedMaterials = new List<Material>(_deckRenderer.sharedMaterials);

          while (deckSharedMaterials.Count < 3)
            deckSharedMaterials.Add(null);

          if (skateboard.DeckGripMaterial != null)
          {
            deckSharedMaterials[0] = skateboard.DeckGripMaterial;
          }

          if (skateboard.DeckBottomMaterial != null)
          {
            deckSharedMaterials[1] = skateboard.DeckBottomMaterial;
          }

          if (skateboard.DeckSideMaterial != null)
          {
            deckSharedMaterials[2] = skateboard.DeckSideMaterial;
          }

          _deckRenderer.SetSharedMaterials(deckSharedMaterials);
        }
      }
    }
  }
}
using UnityEngine;

public class SkateboardMaterialController : MonoBehaviour
{
  [SerializeField]
  private Renderer _frontLeftWheelRenderer,
                  _frontRightWheelRenderer,
                  _backLeftWheelRenderer,
                  _backRightWheelRenderer,
                  _boardRenderer;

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

      if (skateboard.BoardMaterial != null)
      {
        if (_boardRenderer != null)
        {
          _boardRenderer.sharedMaterial = skateboard.BoardMaterial;
        }
      }
    }
  }
}

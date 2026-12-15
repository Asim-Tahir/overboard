using UnityEngine;

namespace Overboard.Rival
{
  [RequireComponent(typeof(Animator))]
  public class RivalCharacterController : BaseCharacterController
  {
    public void SetPushing(bool value)
    {
      _animator.SetBool(_animatorIsPushParamHash, value);
    }

    public void SetJumping(bool value)
    {
      _isJumping = value;
      _animator.SetBool(_animatorIsJumpParamHash, value);
    }

    protected override void OnDisable()
    {
      base.OnDisable();

      SetPushing(false);
      SetJumping(false);
    }
  }
}

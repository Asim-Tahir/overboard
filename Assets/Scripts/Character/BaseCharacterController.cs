using UnityEngine;

using Overboard.Skateboard;

[RequireComponent(typeof(Animator))]
public abstract class BaseCharacterController : MonoBehaviour
{
  public ISkateboardController SkateboardControl;

  #region Animations
  protected Animator _animator;
  protected const string ANIMATOR_IS_PUSH_PARAM_KEY = "IsPush";
  protected const string ANIMATOR_IS_JUMP_PARAM_KEY = "IsJump";

  protected readonly int _animatorIsPushParamHash = Animator.StringToHash(ANIMATOR_IS_PUSH_PARAM_KEY);
  protected readonly int _animatorIsJumpParamHash = Animator.StringToHash(ANIMATOR_IS_JUMP_PARAM_KEY);
  #endregion

  [Header("Inputs")]
  protected float _pumpInput = 0f;
  protected float _leanInput = 0f;
  protected bool _isJumping = false;

  protected virtual void Awake()
  {
    _animator = GetComponent<Animator>();
  }

  protected virtual void OnDisable()
  {
    _pumpInput = 0f;
    _leanInput = 0f;
    _isJumping = false;
  }

  public void OnPushAnimationFinished()
  {
    SkateboardControl?.OnPushAnimationFinished();
  }
}
using UnityEngine;

public class CharacterPushAnimationExitBehaviour : StateMachineBehaviour
{
  public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
  {
    var characterControl = animator.GetComponent<BaseCharacterController>();

    if (characterControl != null)
      characterControl.OnPushAnimationFinished();
  }
}

using UnityEngine;

public class IdleBehavior : StateMachineBehaviour
{
    [SerializeField]
    private float _timeUntilNextIdle;

    [SerializeField]
    private int _numberOfAnimations = 3;

    private bool _isIdle;
    private float _timer;
    private int _idle;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        ResetIdle();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (_isIdle == false)
        {
            _timer += Time.deltaTime;

            if (_timer > _timeUntilNextIdle && stateInfo.normalizedTime % 1 < 0.02f)
            {
                _isIdle = true;
                _idle = Random.Range(1, _numberOfAnimations + 1);
                _idle = _idle * 2 - 1;

                animator.SetFloat("Idle", _idle - 1);

            }
        }
        else if (stateInfo.normalizedTime % 1 > 0.98)
        {
            ResetIdle();
        }
                animator.SetFloat("Idle" , _idle, 0.2f, Time.deltaTime);
    }
    private void ResetIdle()
    {
        if (_isIdle)
        {
            _idle--;
        }
        _isIdle = false;
        _timer = 0;
        
    }


}

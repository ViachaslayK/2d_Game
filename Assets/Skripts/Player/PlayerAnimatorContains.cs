using UnityEngine;

public class PlayerAnimatorContains : IAnimatorContains
{
    private readonly Animator _animator;
    private static readonly int SpeedHash = Animator.StringToHash("Run");
    private static readonly int PunchHash = Animator.StringToHash("punch");

    public PlayerAnimatorContains(Animator animator)
    {
        _animator = animator;
    }

    public void SetRunSpeed(float speed)
    {
        _animator.SetFloat(SpeedHash, speed);
    }

    public void PlayPunch()
    {
        _animator.SetFloat(PunchHash, 1f);
    }

    public void StopPunch()
    {
        _animator.SetFloat(PunchHash, 0f);
    }
}

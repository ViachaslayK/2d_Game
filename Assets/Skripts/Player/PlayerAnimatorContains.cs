using UnityEngine;

public class PlayerAnimatorContains : IAnimatorContains
{
    private Animator _animator;
    public PlayerAnimatorContains(Animator anim)
    {
        _animator = anim;
    }

    public void SetRunSpeed(float speed)
    {
        _animator.SetFloat("Run", speed);
    }

    public void SetPunch(float value)
    {
        _animator.SetFloat("punch", value);
    }
}

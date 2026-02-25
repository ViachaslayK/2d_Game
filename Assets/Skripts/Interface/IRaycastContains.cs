using UnityEngine;
public interface IRaycastContains
{
    bool IsGrounded();
    bool IsEnemyHit(out RaycastHit2D hit);
}

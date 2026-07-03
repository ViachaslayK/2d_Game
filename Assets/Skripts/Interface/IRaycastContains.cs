using UnityEngine;
public interface IRaycastContains
{
    bool IsGrounded();
    bool IsEnemyHit(Vector2 direction,out RaycastHit2D hit);
}

using UnityEngine;

public class PlayerRigidbodyContains : IPhysicsConteins
{
    public Rigidbody2D Rigidbody { get; }

    public PlayerRigidbodyContains(Rigidbody2D rb)
    {
        Rigidbody = rb;
    }
}

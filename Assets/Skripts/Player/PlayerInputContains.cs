using UnityEngine;

public class PlayerInputContains : IInputContains
{
    public Vector2 GetMovementInput()
    {
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    }

    public bool GetPunchInput()
    {
        return Input.GetMouseButtonDown(1);
    }
}

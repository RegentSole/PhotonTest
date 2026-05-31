using Fusion;
using UnityEngine;

public class PlayerMovementSimple : NetworkBehaviour
{
    [Header("Движение")]
    public float Speed = 5.0f;

    private CharacterController _controller;
    private Vector3 _moveDirection;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    // FixedUpdateNetwork — безопасное для сети место, аналог обычного FixedUpdate
    public override void FixedUpdateNetwork()
    {
        // Move is only allowed for the client who has input authority (the local player)
        if (Object.HasInputAuthority == false)
            return;

        // Collect Input
        Vector2 inputDirection = GetInputDirection();

        // Build Movement
        Vector3 velocity = new Vector3(inputDirection.x, 0, inputDirection.y);
        velocity = velocity * Speed;

        // Move using CharacterController
        if (_controller != null)
        {
            // SimpleMove automatically applies gravity
            _controller.SimpleMove(velocity);
        }
        else
        {
            // Fallback: move the transform manually
            transform.position += velocity * Runner.DeltaTime;
        }
    }

    private Vector2 GetInputDirection()
    {
        // Используем классическую систему ввода Input, так как она простая и работает везде
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        return new Vector2(horizontal, vertical);
    }
}
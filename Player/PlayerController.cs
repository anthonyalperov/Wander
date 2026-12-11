using System.Numerics;
using Raylib_cs;

namespace Wander.Player;

public class PlayerController
{
    private const float WalkSpeed = 5.0f;
    private const float SprintSpeed = 9.0f;
    private const float MouseSensitivity = 0.0025f;
    private const float EyeHeight = 1.8f;
    private const float Gravity = 20.0f;
    private const float JumpForce = 7.0f;

    private Vector3 position = new Vector3(0, 0, 5);

    private float yaw = 0.0f;
    private float pitch = 0.0f;
    private float verticalVelocity = 0.0f;

    private bool isGrounded = true;

    public Camera3D Camera { get; private set; }

    public PlayerController()
    {
        UpdateCamera();
    }

    public void Update(float deltaTime)
    {
        HandleMouseLook();
        HandleMovement(deltaTime);
        HandleGravity(deltaTime);
        UpdateCamera();
    }

    private void HandleMouseLook()
    {
        Vector2 mouseDelta = Raylib.GetMouseDelta();

        yaw += mouseDelta.X * MouseSensitivity;
        pitch -= mouseDelta.Y * MouseSensitivity;

        float pitchLimit = 89.0f * MathF.PI / 180.0f;

        pitch = Math.Clamp(pitch, -pitchLimit, pitchLimit);
    }

    private void HandleMovement(float deltaTime)
    {
        Vector3 forward = new Vector3(
            MathF.Sin(yaw),
            0,
            -MathF.Cos(yaw)
        );

        Vector3 right = new Vector3(
            MathF.Cos(yaw),
            0,
            MathF.Sin(yaw)
        );

        Vector3 movement = Vector3.Zero;

        if (Raylib.IsKeyDown(KeyboardKey.W))
            movement += forward;

        if (Raylib.IsKeyDown(KeyboardKey.S))
            movement -= forward;

        if (Raylib.IsKeyDown(KeyboardKey.D))
            movement += right;

        if (Raylib.IsKeyDown(KeyboardKey.A))
            movement -= right;

        if (movement.LengthSquared() > 0)
        {
            movement = Vector3.Normalize(movement);
        }

        float speed = Raylib.IsKeyDown(KeyboardKey.LeftShift)
            ? SprintSpeed
            : WalkSpeed;

        position += movement * speed * deltaTime;
    }

    private void HandleGravity(float deltaTime)
    {
        if (isGrounded &&
            Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            verticalVelocity = JumpForce;
            isGrounded = false;
        }

        verticalVelocity -= Gravity * deltaTime;
        position.Y += verticalVelocity * deltaTime;

        if (position.Y <= 0.0f)
        {
            position.Y = 0.0f;
            verticalVelocity = 0.0f;
            isGrounded = true;
        }
    }

    private void UpdateCamera()
    {
        Vector3 eyePosition =
            position + Vector3.UnitY * EyeHeight;

        Vector3 direction = new Vector3(
            MathF.Sin(yaw) * MathF.Cos(pitch),
            MathF.Sin(pitch),
            -MathF.Cos(yaw) * MathF.Cos(pitch)
        );

        Camera = new Camera3D
        {
            Position = eyePosition,
            Target = eyePosition + direction,
            Up = Vector3.UnitY,
            FovY = 75.0f,
            Projection = CameraProjection.Perspective
        };
    }
}
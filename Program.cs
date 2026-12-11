using System.Numerics;
using Raylib_cs;
using Wander.Player;

Raylib.InitWindow(1280, 720, "Wander");

Raylib.SetTargetFPS(144);
Raylib.DisableCursor();

PlayerController player = new PlayerController();

while (!Raylib.WindowShouldClose())
{
    float deltaTime = MathF.Min(
        Raylib.GetFrameTime(), 0.1f
    );

    player.Update(deltaTime);

    Raylib.BeginDrawing();

    Raylib.ClearBackground(Color.SkyBlue);

    Raylib.BeginMode3D(player.Camera);

    // Temporary grass field
    Raylib.DrawPlane(
        Vector3.Zero,
        new Vector2(500, 500),
        new Color(103, 157, 78, 255)
    );

    // Temporary trees
    for (int x = -4; x <= 4; x++)
    {
        for (int z = -4; z <= 4; z++)
        {
            if (x == 0 && z == 0)
                continue;

            Vector3 treePosition =
                new Vector3(x * 10, 0, z * 10);

            // Tree trunk
            Raylib.DrawCylinder(
                treePosition,
                0.3f,
                0.45f,
                3.0f,
                12,
                Color.Brown
            );

            // Tree leaves
            Raylib.DrawSphere(
                treePosition + new Vector3(0, 4, 0),
                2.0f,
                Color.DarkGreen
            );
        }
    }

    // Reference object
    Raylib.DrawCube
    (
        new Vector3(0, 1, -5),
        2,
        2,
        2,
        Color.Red
    );

    Raylib.EndMode3D();

    // Debug information
    Raylib.DrawFPS(15, 15);

    Raylib.DrawText
    (
        "WANDER - Development Build",
        15, 45, 20, Color.White
    );

    Raylib.DrawText
    (
        "WASD: Move | SHIFT: Sprint | SPACE: Jump",
        15, 70, 16, Color.White
    );

    // Crosshair
    Raylib.DrawCircle
    (
        Raylib.GetScreenWidth() / 2,
        Raylib.GetScreenHeight() / 2,
        3,
        Color.White
    );

    Raylib.EndDrawing();
}

Raylib.CloseWindow();
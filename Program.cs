using Raylib_cs;

Raylib.InitWindow(1280, 720, "Wander - 3D Simulator");

Raylib.SetTargetFPS(60);

while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();

    Raylib.ClearBackground(Color.SkyBlue);

    Raylib.DrawText(
        "Welcome to Wander!",
        450, 320, 40,
        Color.Black
    );

    Raylib.DrawFPS(10, 10);

    Raylib.EndDrawing();
}

Raylib.CloseWindow();
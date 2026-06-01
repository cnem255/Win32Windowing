using Win

class Program
{
    static void Main()
    {
        var win = new EasyWindow();

        // Subscribe to simple events
        win.OnKeyDown += key => Console.WriteLine($"Key pressed: {key}");
        win.OnMouseMove += (x, y) => Console.WriteLine($"Mouse at {x},{y}");
        win.OnClose += () => Console.WriteLine("Window closed!");

        // Renderer setup (OpenGL/DirectX/Vulkan/etc.)
        win.SetupRenderer = hwnd =>
        {
            Console.WriteLine("Renderer initialized with window handle: " + hwnd);
            // Here you would create your graphics context
        };

        // Simulation + rendering loop
        win.RenderFrame = () =>
        {
            // Update physics, draw frame
            Console.WriteLine("Frame rendered");
        };

        win.Create("Easy Simulation Window", 1024, 768);
        win.RunLoop();
    }
}

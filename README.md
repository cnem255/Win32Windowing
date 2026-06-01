# Win32Windowing

A lightweight C# wrapper around the native Windows Win32 API that simplifies creating windows and handling user input events.

## Overview

This library abstracts away the complexity of Win32 window creation and message handling, providing a clean, event-based API. Instead of dealing with window classes, message pumps, and P/Invoke calls directly, you can create a window and subscribe to input events in just a few lines of code.

## Features

- **Simple Window Creation**: Create native Windows windows with minimal boilerplate
- **Event-Based Input Handling**: Subscribe to keyboard, mouse, and window events
- **Renderer Integration**: Built-in hooks for graphics frameworks (OpenGL, DirectX, Vulkan, etc.)
- **Render Loop**: Dedicated callback for continuous animation and simulation loops
- **Native Performance**: Direct Win32 API calls with no managed overhead

## Quick Start

```csharp
using Win32Windowing;

class Program
{
    static void Main()
    {
        var win = new EasyWindow();

        // Subscribe to input events
        win.OnKeyDown += key => Console.WriteLine($"Key pressed: {key}");
        win.OnMouseMove += (x, y) => Console.WriteLine($"Mouse at {x},{y}");
        win.OnClose += () => Console.WriteLine("Window closed!");

        // Set up your graphics API (OpenGL, DirectX, etc.)
        win.SetupRenderer = hwnd =>
        {
            Console.WriteLine("Renderer initialized with window handle: " + hwnd);
            // Initialize your graphics context here
        };

        // Game/simulation loop
        win.RenderFrame = () =>
        {
            // Update physics, render frame, etc.
            Console.WriteLine("Frame rendered");
        };

        // Create and run
        win.Create("My Application", 1024, 768);
        win.RunLoop();
    }
}
```

## Requirements

- .NET 8.0 or later
- Windows OS (uses Win32 API)

## API Reference

### EasyWindow Class

#### Events
- `OnClose` - Fired when the window is closing
- `OnKeyDown(int vKey)` - Fired when a key is pressed
- `OnKeyUp(int vKey)` - Fired when a key is released
- `OnMouseMove(int x, int y)` - Fired when the mouse moves
- `OnMouseClick(int x, int y)` - Fired when the left mouse button is clicked

#### Renderer Hooks
- `SetupRenderer` - Called once after window creation with the window handle (`IntPtr`)
- `RenderFrame` - Called every frame in the message loop

#### Methods
- `Create(string title, int width, int height)` - Creates the window
- `RunLoop()` - Starts the message loop and render loop

## Use Cases

- Graphics applications and games
- Physics simulations
- Real-time rendering applications
- Desktop tools requiring direct window control

## License

[Add your license here]

using System.Diagnostics;
using System.Reflection;
using Silk.NET.SDL;
using TheAdventure.Game;

namespace TheAdventure;

public static unsafe class Program
{
    public static int Main()
    {
        var sdl = new Sdl(new SdlContext());

        //Ai-generated
        // Init the systems we need: video for the window, events for input,
        // and timer for frame timing. SDL returns a negative value on failure.
        if (sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer) < 0)
        {
            // SDL stores the last error internally. GetErrorAsException() converts it to an exception.
            Console.Error.WriteLine("Failed to initialize SDL: " + (sdl.GetErrorAsException()?.Message ?? "unknown"));
            return 1;
        }
        //end AI-generated

        IntPtr window;
        IntPtr renderer;
        
        window = (IntPtr)sdl.CreateWindow(
            "Flappy!",
            Sdl.WindowposCentered, Sdl.WindowposCentered,
            FlappyGame.ScreenWidth, FlappyGame.ScreenHeight,
            (uint)WindowFlags.AllowHighdpi);

        if (window == IntPtr.Zero)
        {
            Console.Error.WriteLine("Failed to create window: "+(sdl.GetErrorAsException()?.Message ?? "unknown"));
            sdl.Quit();
            return 1;
        }

        // gpu acceleration vsynk rendered linked to window.
        renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1,
            (uint)(RendererFlags.Accelerated | RendererFlags.Presentvsync));

        if (renderer == IntPtr.Zero)
        {
            Console.Error.WriteLine("Failed to create renderer: " + (sdl.GetErrorAsException()?.Message ?? "unknown"));
            sdl.DestroyWindow((Window*)window);
            sdl.Quit();
            return 1;
        }

        var exeDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
        var savePath = Path.Combine(exeDir, "save.json");
        var save = SaveData.Load(savePath);

        int exitCode = 0;
        try
        {
            using var assets = new AssetManager(sdl, (Renderer*)renderer, exeDir);
            using var game = new FlappyGame(sdl, (Renderer*)renderer, assets, save);
            RunLoop(sdl, game);
        }
        catch (AssetLoadException ex)
        {
            Console.Error.WriteLine("ASSET ERROR: "+ex.Message);
            exitCode=2;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("FATAL: "+ex);
            exitCode=1;
        }
        finally
        {
            if (renderer != IntPtr.Zero) sdl.DestroyRenderer((Renderer*)renderer);
            if (window != IntPtr.Zero) sdl.DestroyWindow((Window*)window);
            sdl.Quit();
        }

        return exitCode;
    }

    private static void RunLoop(Sdl sdl, FlappyGame game)
    {
        var ev = new Event();
        var timer = Stopwatch.StartNew();
        bool quit = false;

        // process input,update state,render
        while (!quit && !game.ShouldQuit)
        {
            while (sdl.PollEvent(ref ev) != 0)
            {
                switch ((EventType)ev.Type)
                {
                    case EventType.Quit:
                        quit = true;
                        break;

                    case EventType.Keydown:
                        // Send keyboard input into game logic.
                        game.HandleKeyDown((KeyCode)ev.Key.Keysym.Scancode);
                        break;

                    case EventType.Mousebuttondown:
                        if (ev.Button.Button == (byte)MouseButton.Primary)
                        {
                            game.HandleMouseClick(ev.Button.X, ev.Button.Y);
                        }
                        break;
                }
            }

            var dt = (float)timer.Elapsed.TotalSeconds;
            timer.Restart();
            //AI generated
            if (dt > 0.05f) dt = 0.05f; // clamp big spikes caused by pauses or dragging.
            //end AI-generated

            game.Update(dt);   
            game.Render();   
        }
    }
}
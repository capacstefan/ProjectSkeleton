using Silk.NET.SDL;
using SdlTexture = Silk.NET.SDL.Texture;

namespace TheAdventure.Game;

// AI-generated
public sealed unsafe class GameTexture : IDisposable
{
    private readonly Sdl _sdl;
    private SdlTexture* _handle;

    public int Width { get; }
    public int Height { get; }

    public GameTexture(Sdl sdl, SdlTexture* handle, int width, int height)
    {
        _sdl = sdl;
        _handle = handle;
        Width = width;
        Height = height;
    }

    public SdlTexture* Handle => _handle;

    public void Dispose()
    {
        if (_handle != null)
        {
            // Destroy the SDL texture when this wrapper is disposed.
            _sdl.DestroyTexture(_handle);
            _handle = null;
        }
        GC.SuppressFinalize(this);
    }

    ~GameTexture()
    {
        if (_handle != null)
        {
            // Finalizer fallback if Dispose was not called.
            _sdl.DestroyTexture(_handle);
        }
    }
}
//end  AI-generated
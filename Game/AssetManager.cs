using Silk.NET.SDL;
using Silk.NET.Maths;
using StbImageSharp;
using SdlTexture = Silk.NET.SDL.Texture;

namespace TheAdventure.Game;

public unsafe class AssetManager : IDisposable
{
    private readonly Sdl _sdl;
    private readonly Renderer* _renderer;
    private readonly Dictionary<string, GameTexture> _cache = new();
    private readonly string _baseDir;

    public AssetManager(Sdl sdl, Renderer* renderer, string baseDir)
    {
        _sdl = sdl;
        _renderer = renderer;
        _baseDir = baseDir;
    }

    public GameTexture Load(string relativePath)
    {
        if (_cache.TryGetValue(relativePath, out var existing))
        {
            return existing;
        }

        var fullPath = Path.Combine(_baseDir, relativePath);
        if (!File.Exists(fullPath))
        {
            throw new AssetLoadException(fullPath, "file does not exist.");
        }

        ImageResult image;
        try
        {
            using var stream = File.OpenRead(fullPath);
            image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);
        }
        catch (Exception ex)
        {
            throw new AssetLoadException(fullPath, "failed to decode PNG.", ex);
        }
        // AI-generated

            // Create an SDL texture with the same dimensions as the loaded PNG.
            // The texture is stored on the GPU or in a GPU-friendly format.
        SdlTexture* sdlTexture = _sdl.CreateTexture(
            _renderer,
            (uint)PixelFormatEnum.Abgr8888,
            (int)TextureAccess.Static,
            image.Width,
            image.Height);

        
        if (sdlTexture == null)
        {
            throw new AssetLoadException(fullPath, "SDL_CreateTexture failed: " + (_sdl.GetErrorAsException()?.Message ?? "unknown"));
        }

            // alpha blending on this texture so transparent and semi-transparent pixels work.
        _sdl.SetTextureBlendMode(sdlTexture, BlendMode.Blend);
        // end AI-generated

        fixed (byte* pixels = image.Data)
        {
            var rect = new Rectangle<int>(0, 0, image.Width, image.Height);
            // Upload the decoded PNG pixel bytes into the SDL texture.
            if (_sdl.UpdateTexture(sdlTexture, &rect, pixels, image.Width * 4) != 0)
            {
                _sdl.DestroyTexture(sdlTexture);
                throw new AssetLoadException(fullPath, "SDL_UpdateTexture failed: " + (_sdl.GetErrorAsException()?.Message ?? "unknown"));
            }
        }

        var wrapper = new GameTexture(_sdl, sdlTexture, image.Width, image.Height);
        _cache[relativePath] = wrapper;
        return wrapper;
    }

    public void Dispose()
    {
        foreach (var i in _cache.Values)
        {
            i.Dispose();
        }
        _cache.Clear();
    }
}

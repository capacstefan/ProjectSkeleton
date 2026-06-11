using Silk.NET.SDL;
using Silk.NET.Maths;

namespace TheAdventure.Game;

public unsafe class FlappyGame : IDisposable
{
    public const int ScreenWidth = 800;
    public const int ScreenHeight = 480;
    private const float GroundY = ScreenHeight;
    private const int SkinCount = 3;
    private const int ThemeCount = 3;

    private const float PipeSpawnInterval = 1.6f;
    private const float PipeGap = 150f;
    private const float PipeMinTop = 60f;
    private const float PipeMaxTop = ScreenHeight - PipeGap - 60f;

    private const float BirdStartX = 150f;
    private const float BirdStartY = ScreenHeight / 2f - Bird.BirdHeight / 2f;

    private static readonly Dictionary<string, Rect> Buttons = new()
    {
        ["Start"] = new Rect(280, 260, 240, 50),
        ["Quit"] = new Rect(280, 330, 240, 50),
        ["Theme"] = new Rect(280, 400, 240, 40),
        ["SkinLeft"] = new Rect(280, 160, 50, 60),
        ["SkinRight"] = new Rect(470, 160, 50, 60),
        ["Retry"] = new Rect(280, 320, 240, 50),
        ["Menu"] = new Rect(280, 390, 240, 50),
    };

    private readonly Sdl _sdl;
    private readonly Renderer* _renderer;
    private readonly AssetManager _assets;
    private readonly SaveData _save;
    private readonly Random _rng = new Random();

    private enum GameState { Menu, Playing, GameOver }
    private GameState _state = GameState.Menu;
    private Bird _bird = new Bird(BirdStartX, BirdStartY);
    private readonly List<Pipe> _pipes = new List<Pipe>();
    private float _spawnTimer, _menuBirdBob;
    private int _score;

    public bool ShouldQuit { get; set; }

    public FlappyGame(Sdl sdl, Renderer* renderer, AssetManager assets, SaveData save)
    {
        _sdl = sdl;
        _renderer = renderer;
        _assets = assets;
        _save = save;
    }

    public void HandleKeyDown(KeyCode key)
    {
        if (key == KeyCode.Escape)
        {
            if (_state == GameState.Menu) ShouldQuit = true;
            else _state = GameState.Menu;
        }
        else if (key == KeyCode.Space)
            OnPrimaryAction();
    }

    public void HandleMouseClick(int x, int y)
    {
        var p = new Rect(x, y, 1, 1);

        if (_state == GameState.Menu)
        {
            if (Buttons["Start"].Intersects(p)) StartPlaying();
            else if(Buttons["Quit"].Intersects(p)) ShouldQuit = true;
            else if(Buttons["Theme"].Intersects(p)) { _save.ThemeIndex = (_save.ThemeIndex + 1) % ThemeCount; _save.Save(); }
            else if(Buttons["SkinLeft"].Intersects(p)) { _save.SkinIndex = (_save.SkinIndex + SkinCount - 1) % SkinCount; _save.Save(); }
            else if(Buttons["SkinRight"].Intersects(p)) { _save.SkinIndex = (_save.SkinIndex + 1) % SkinCount; _save.Save(); }
        }
        else if(_state == GameState.GameOver)
        {
            if (Buttons["Retry"].Intersects(p)) StartPlaying();
            else if(Buttons["Menu"].Intersects(p)) _state = GameState.Menu;
        }
    }

    private void OnPrimaryAction()
    {
        if(_state == GameState.Menu || _state == GameState.GameOver)
            StartPlaying();
        else if(_state == GameState.Playing)
            _bird.Flap();
    }

    private void StartPlaying()
    {
        _assets.Load(GameBackgroundPath(_save.ThemeIndex));
        _assets.Load(BirdSkinPath(_save.SkinIndex));

        _bird = new Bird(BirdStartX, BirdStartY);
        _pipes.Clear();
        _spawnTimer = 0;
        _score = 0;
        _state = GameState.Playing;
    }

    public void Update(float dt)
    {
        if(_state == GameState.Menu)
            _menuBirdBob += dt;
        else if(_state == GameState.Playing)
            UpdatePlaying(dt);
    }

    private void UpdatePlaying(float dt)
    {
        _bird.Update(dt);

        _spawnTimer += dt;
        if(_spawnTimer >= PipeSpawnInterval)
        {
            _spawnTimer = 0;
            var gapTop = PipeMinTop + (float)_rng.NextDouble() * (PipeMaxTop - PipeMinTop);
            _pipes.Add(new Pipe(ScreenWidth + 20, gapTop, PipeGap, GroundY));
        }

        foreach(var pipe in _pipes)
            pipe.Update(dt);

        var newlyScored = _pipes.Where(p => !p.Scored && p.X + Pipe.PipeWidth < _bird.X).ToList();
        foreach(var p in newlyScored)
        {
            p.Scored = true;
            _score++;
        }
        
        _pipes.RemoveAll(p => p.IsOffscreen);

        // coliziuni
        var bounds = _bird.Bounds;
        if(_bird.Y + _bird.Height >= GroundY || _bird.Y <= 0 ||
           _pipes.Any(p => bounds.Intersects(p.TopBounds) || bounds.Intersects(p.BottomBounds)))
        {
            _bird.Kill();
            if(_score > _save.HighScore)
                _save.HighScore = _score;
            _save.Save();
            _state = GameState.GameOver;
        }
    }

    public void Render()
    {
        _sdl.SetRenderDrawColor(_renderer, 0, 0, 0, 255);
        _sdl.RenderClear(_renderer);

        if(_state == GameState.Menu)
            RenderMenu();
        else if(_state == GameState.Playing)
            RenderPlaying();
        else if(_state == GameState.GameOver)
        {
            RenderPlaying();
            RenderGameOverOverlay();
        }

        _sdl.RenderPresent(_renderer);
    }

    private void RenderMenu()
    {
        DrawBackground(MenuBackgroundPath(_save.ThemeIndex));
        PixelFont.DrawCentered(_sdl, _renderer, "FAP-FAP", ScreenWidth/2, 30, 6, 255, 220, 80);
        PixelFont.DrawCentered(_sdl, _renderer, $"HIGHSCORE: {_save.HighScore}", ScreenWidth/2, 90, 2, 255, 255, 255);

        var bobY = (float)Math.Sin(_menuBirdBob * 3.0) * 6f;
        DrawTexture(BirdSkinPath(_save.SkinIndex),
            (int)(ScreenWidth/2f - Bird.BirdWidth/2f),
            (int)(190f + bobY),
            (int)Bird.BirdWidth, (int)Bird.BirdHeight);

        DrawButton(Buttons["SkinLeft"], "<");
        DrawButton(Buttons["SkinRight"], ">");
        DrawButton(Buttons["Start"], "START");
        DrawButton(Buttons["Quit"], "QUIT");
        DrawButton(Buttons["Theme"], $"THEME: {_save.ThemeIndex}");
    }

    private void RenderPlaying()
    {
        DrawBackground(GameBackgroundPath(_save.ThemeIndex));
        
        foreach(var pipe in _pipes)
        {
            DrawPipeRect(pipe.TopBounds);
            DrawPipeRect(pipe.BottomBounds);
        }
        
        DrawTextureRotated(BirdSkinPath(_save.SkinIndex),
            (int)_bird.X, (int)_bird.Y,
            (int)_bird.Width, (int)_bird.Height, _bird.RotationDegrees);
            
        PixelFont.DrawCentered(_sdl, _renderer, _score.ToString(), ScreenWidth/2, 20, 5, 255, 255, 255);
    }

    private void RenderGameOverOverlay()
    {
        _sdl.SetRenderDrawBlendMode(_renderer, BlendMode.Blend);
        _sdl.SetRenderDrawColor(_renderer, 0, 0, 0, 160);
        var full = new Rectangle<int>(0, 0, ScreenWidth, ScreenHeight);
        _sdl.RenderFillRect(_renderer, &full);

        PixelFont.DrawCentered(_sdl, _renderer, "GAME OVER", ScreenWidth/2, 140, 6, 255, 80, 80);
        PixelFont.DrawCentered(_sdl, _renderer, $"SCORE: {_score}", ScreenWidth/2, 230, 3, 255, 255, 255);
        PixelFont.DrawCentered(_sdl, _renderer, $"HIGHSCORE: {_save.HighScore}", ScreenWidth/2, 280, 3, 255, 220, 80);
        
        DrawButton(Buttons["Retry"], "RETRY");
        DrawButton(Buttons["Menu"], "MENU");
    }

    private void DrawBackground(string path)
    {
        DrawTexture(path, 0, 0, ScreenWidth, ScreenHeight);
    }
    
    private void DrawTexture(string path, int x, int y, int w, int h)
    {
        var tex = _assets.Load(path);
        var dst = new Rectangle<int>(x, y, w, h);
        _sdl.RenderCopy(_renderer, tex.Handle, (Rectangle<int>*)null, &dst);
    }

    private void DrawTextureRotated(string path, int x, int y, int w, int h, double angle)
    {
        var tex = _assets.Load(path);
        var dst = new Rectangle<int>(x, y, w, h);
        var center = new Point(w/2, h/2);
        _sdl.RenderCopyEx(_renderer, tex.Handle, (Rectangle<int>*)null, &dst, angle, &center, RendererFlip.None);
    }

    private void DrawPipeRect(Rect r)
    {
        var rect = new Rectangle<int>((int)r.X, (int)r.Y, (int)r.W, (int)r.H);
        _sdl.SetRenderDrawColor(_renderer, 80, 200, 80, 255);
        _sdl.RenderFillRect(_renderer, &rect);
        _sdl.SetRenderDrawColor(_renderer, 30, 110, 30, 255);
        _sdl.RenderDrawRect(_renderer, &rect);
    }

    private void DrawButton(Rect r, string label)
    {
        var rect = new Rectangle<int>((int)r.X, (int)r.Y, (int)r.W, (int)r.H);
        _sdl.SetRenderDrawBlendMode(_renderer, BlendMode.Blend);
        _sdl.SetRenderDrawColor(_renderer, 240, 162, 14, 255);
        _sdl.RenderFillRect(_renderer, &rect);
        _sdl.SetRenderDrawColor(_renderer, 255, 221, 140, 255);
        _sdl.RenderDrawRect(_renderer, &rect);

        const int scale = 3;
        var textX = (int)(r.X + (r.W - PixelFont.MeasureWidth(label, scale)) / 2);
        var textY = (int)(r.Y + (r.H - PixelFont.GlyphHeight * scale) / 2);
        PixelFont.Draw(_sdl, _renderer, label, textX, textY, scale, 255, 255, 255);
    }

    private static string BirdSkinPath(int i) => Path.Combine("Assets", $"bird_{i}.png");
    private static string MenuBackgroundPath(int i) => Path.Combine("Assets", $"menu_bg_{i}.png");
    private static string GameBackgroundPath(int i) => Path.Combine("Assets", $"game_bg_{i}.png");

    public void Dispose() => _save.Save();
}
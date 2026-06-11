namespace TheAdventure.Game;

public class AssetLoadException : Exception
{
    public string AssetPath { get; }

    public AssetLoadException(string assetPath, string msg)
        : base($"Failed loading asset {assetPath}: {msg}")
    {
        AssetPath = assetPath;
    }

    public AssetLoadException(string assetPath, string msg, Exception e)
        : base($"Failed loading asset {assetPath}: {msg}", e)
    {
        AssetPath = assetPath;
    }
}

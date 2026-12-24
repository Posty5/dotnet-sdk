namespace Posty5.ShortLink.Models;

/// <summary>Which page visitors see while a link's landing page is on.</summary>
public static class LandingPageModes
{
    /// <summary>The destination, the owner's title and description, and a Continue button</summary>
    public const string Confirm = "confirm";
    /// <summary>A short page that loads the owner's Google Analytics and pixels, then forwards by itself</summary>
    public const string Auto = "auto";
}

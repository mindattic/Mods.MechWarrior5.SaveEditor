using System.Runtime.CompilerServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using MechWarrior5.Shared.Assets;

namespace MechWarrior5.Shared.Wpf.Services;

/// <summary>Turns the pixels an <see cref="Ui.Services.IMechArtSource"/> supplies into WPF bitmaps.</summary>
public static class MechPicture
{
    // One bitmap per picture, however many rows show it; it goes when the source drops the pixels.
    private static readonly ConditionalWeakTable<DecodedTexture, BitmapSource> Bitmaps = [];

    /// <summary>The picture as a frozen bitmap, or null when there is none.</summary>
    public static BitmapSource? ToBitmap(DecodedTexture? picture) =>
        picture is null ? null : Bitmaps.GetValue(picture, Create);

    private static BitmapSource Create(DecodedTexture picture)
    {
        var bitmap = BitmapSource.Create(picture.Width, picture.Height, 96, 96, PixelFormats.Bgra32, null, picture.Bgra, picture.Width * 4);
        bitmap.Freeze();
        return bitmap;
    }
}

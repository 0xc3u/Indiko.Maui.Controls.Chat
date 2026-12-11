using CoreGraphics;
using Foundation;
using UIKit;

namespace Indiko.Maui.Controls.Chat.Platforms.iOS;
public static class UIImageExtensions
{
    public static UIImage CreateCircularImage(UIImage image)
    {
        var size = Math.Min(image.Size.Width, image.Size.Height);
        UIGraphics.BeginImageContextWithOptions(new CGSize(size, size), false, 0);
        var context = UIGraphics.GetCurrentContext();
        var path = new CGPath();
        path.AddArc((float)size / 2, (float)size / 2, (float)size / 2, 0, (float)(2 * Math.PI), true);
        context.AddPath(path);
        context.Clip();
        image.Draw(new CGRect(0, 0, size, size));
        var circularImage = UIGraphics.GetImageFromCurrentImageContext();
        UIGraphics.EndImageContext();
        return circularImage;
    }

    public static UIImage CreateInitialsImage(string initials, nfloat width, nfloat height, UIColor textColor, CGColor backgroundColor)
    {
        // Scale 0 = screen scale, so the letters stay sharp
        UIGraphics.BeginImageContextWithOptions(new CGSize(width, height), false, 0);
        var context = UIGraphics.GetCurrentContext();

        context.SetFillColor(backgroundColor);
        context.FillEllipseInRect(new CGRect(0, 0, width, height));

        var text = new NSString(initials);
        var attributes = new UIStringAttributes
        {
            Font = UIFont.BoldSystemFontOfSize(width / 3),
            ForegroundColor = textColor
        };
        var textSize = text.GetSizeUsingAttributes(attributes);
        var textPoint = new CGPoint((width - textSize.Width) / 2, (height - textSize.Height) / 2);

        text.DrawString(textPoint, attributes);

        var image = UIGraphics.GetImageFromCurrentImageContext();
        UIGraphics.EndImageContext();
        return image;
    }

    public static UIImage GetImageFromImageSource(IMauiContext mauiContext, ImageSource imageSource)
    {
        UIImage uIImage = null;

        if (imageSource == null && mauiContext == null)
            return null;

        try
        {
            ImageSourceExtensions.LoadImage(imageSource, mauiContext, (img) =>
            {
                if (img.Value != null)
                {
                    uIImage = img.Value;
                }
            });
        }
        catch (Exception ex)
        {
            // Handle exceptions, e.g., invalid image sources
            Console.WriteLine($"Error resolving ImageSource: {ex.Message}");
        }
        return uIImage;
    }


    public static UIImage GetOrSetCachedImage(string cacheId, byte[] content)
    {
        var tempFile = Path.Combine(FileSystem.Current.CacheDirectory, $"{cacheId}.png");

        if (!File.Exists(tempFile))
        {
            File.WriteAllBytes(tempFile, content);
        }
        return UIImage.FromFile(tempFile);
    }

}

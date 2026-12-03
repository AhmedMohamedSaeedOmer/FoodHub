using System.Text.RegularExpressions;

namespace FoodHub.Helpers;

public static partial class SlugHelper
{
    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphanumeric();

    public static string Slugify(string text)
    {
        var slug = NonAlphanumeric().Replace(text.Trim().ToLowerInvariant(), "-").Trim('-');

        return string.IsNullOrEmpty(slug) ? Guid.NewGuid().ToString("n")[..8] : slug;
    }
}

using System.Text;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Services;

public sealed class ThemeCssService(IDbContextFactory<PortfolioDbContext> contextFactory)
{
    private static readonly Regex SafeFontFamily = new("^[a-zA-Z0-9 _-]{1,80}$", RegexOptions.CultureInvariant);
    private const string DefaultColor1 = "#44210D";
    private const string DefaultColor2 = "#FFDCB5";
    private const string DefaultColor3 = "#C28239";

    public async Task<string> GetCssAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var theme = await db.ThemeSettings.AsNoTracking().SingleOrDefaultAsync(cancellationToken)
            ?? new ThemeSettings();
        var fonts = await db.FontSettings
            .AsNoTracking()
            .Include(x => x.HeadingFontAsset)
            .Include(x => x.DescriptionFontAsset)
            .SingleOrDefaultAsync(cancellationToken);

        var css = new StringBuilder(":root{");
        css.Append(GetInlineThemeVariables(theme));

        var headingFamily = GetFontFamily(fonts?.HeadingFontFamily, "PortfolioHeading");
        var descriptionFamily = GetFontFamily(fonts?.DescriptionFontFamily, "PortfolioDescription");
        AppendFont(css, "--font-family-heading", headingFamily, fonts?.HeadingFontAsset);
        AppendFont(css, "--font-family-base", descriptionFamily, fonts?.DescriptionFontAsset);
        css.Append('}');
        if (fonts?.HeadingFontAsset is { Kind: AssetKind.Font, DeletionStatus: AssetDeletionStatus.Active } heading
            && heading.OriginalFileName.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase))
            AppendFontFace(css, headingFamily, heading.Id);
        if (fonts?.DescriptionFontAsset is { Kind: AssetKind.Font, DeletionStatus: AssetDeletionStatus.Active } description
            && description.OriginalFileName.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase))
            AppendFontFace(css, descriptionFamily, description.Id);
        css.Append("h1,h2,h3,h4,h5,h6{font-family:var(--font-family-heading,var(--font-family-base));}");
        return css.ToString();
    }

    public static string GetInlineThemeVariables(ThemeSettings? theme)
    {
        var color1 = NormalizeColor(theme?.PrimaryColor1, DefaultColor1);
        var color2 = NormalizeColor(theme?.PrimaryColor2, DefaultColor2);
        var color3 = NormalizeColor(theme?.PrimaryColor3, DefaultColor3);
        var textColor = GetAccessibleTextColor(color2, color1, color3);
        var adminTextColor = textColor;
        var primaryTextColor = GetAccessibleTextColor(color1, color2, color3);
        var accentTextColor = GetAccessibleTextColor(color3, color1, color2);
        var highlightTextColor = GetAccessibleTextVariant(color3, color2);
        var secondaryTextColor = GetTextVariant(color2, textColor, 0.92);
        var mutedTextColor = GetTextVariant(color2, textColor, 0.84);
        var subtleTextColor = GetTextVariant(color2, textColor, 0.76);
        var adminSecondaryTextColor = GetTextVariant(color3, adminTextColor, 0.92);
        var adminMutedTextColor = GetTextVariant(color3, adminTextColor, 0.84);
        var secondaryBackground = GetAccessibleSurface(color2, color1, textColor, 0.12);
        var hoverSurface = GetAccessibleSurface(color2, color1, textColor, 0.16);
        var adminPanel = GetAccessibleSurface(color2, color3, adminTextColor, 0.08);
        var adminRaisedPanel = GetAccessibleSurface(color2, color3, adminTextColor, 0.14);
        var adminSurface = GetAccessibleSurface(color2, color3, adminTextColor, 0.20);
        var css = new StringBuilder();
        AddColor(css, "--theme-primary-1", color1);
        AddColor(css, "--theme-primary-2", color2);
        AddColor(css, "--theme-primary-3", color3);
        AddColor(css, "--color-primary", color1);
        AddColor(css, "--color-primary-light", color2);
        AddColor(css, "--color-accent", color3);
        AddColor(css, "--color-background", color2);
        AddColor(css, "--color-background-dark", secondaryBackground);
        AddColor(css, "--color-background-secondary", secondaryBackground);
        AddColor(css, "--color-surface-hover", hoverSurface);
        AddColor(css, "--color-text", textColor);
        AddColor(css, "--color-text-secondary", secondaryTextColor);
        AddColor(css, "--color-text-muted", mutedTextColor);
        AddColor(css, "--color-text-subtle", subtleTextColor);
        AddColor(css, "--color-on-primary", primaryTextColor);
        AddColor(css, "--color-on-accent", accentTextColor);
        AddColor(css, "--color-accent-text", highlightTextColor);
        AddColor(css, "--color-admin-text", adminTextColor);
        AddColor(css, "--color-admin-text-secondary", adminSecondaryTextColor);
        AddColor(css, "--color-admin-text-muted", adminMutedTextColor);
        AddColor(css, "--color-admin-accent-text", adminTextColor);
        AddColor(css, "--color-admin-panel", adminPanel);
        AddColor(css, "--color-admin-panel-raised", adminRaisedPanel);
        AddColor(css, "--color-admin-surface", adminSurface);
        css.Append("--color-surface:var(--color-background);")
            .Append("--color-image-placeholder:color-mix(in srgb,var(--theme-primary-2) 88%,var(--theme-primary-1));")
            .Append("--color-image-placeholder-mark:var(--theme-primary-1);")
            .Append("--color-backdrop:color-mix(in srgb,var(--color-text) 76%,transparent);")
            .Append("--border-subtle:color-mix(in srgb,var(--color-text) 12%,transparent);")
            .Append("--border-default:color-mix(in srgb,var(--color-text) 22%,transparent);")
            .Append("--border-strong:color-mix(in srgb,var(--color-text) 42%,transparent);")
            .Append("--color-border:var(--border-default);")
            .Append("--surface-overlay:color-mix(in srgb,var(--color-background) 94%,transparent);")
            .Append("--portfolio-page-background:var(--color-background);")
            .Append("--portfolio-ink:var(--color-text);")
            .Append("--portfolio-accent:var(--color-primary);")
            .Append("--portfolio-control-radius:0.2rem;")
            .Append("--portfolio-control-shadow:0 0.25rem 0 var(--color-accent);")
            .Append("--portfolio-transition:var(--transition-normal,250ms ease);")
            .Append("--shadow-card:0 0.3rem 1rem color-mix(in srgb,var(--color-primary) 8%,transparent);")
            .Append("--shadow-card-raised:0 0.65rem 1.75rem color-mix(in srgb,var(--color-primary) 15%,transparent);")
            .Append("--shadow-modal:0 1.5rem 4rem color-mix(in srgb,var(--color-primary) 38%,transparent);")
            .Append("--fixed-black:var(--theme-primary-1);--fixed-white:var(--theme-primary-2);");
        AddOpacity(css, "--theme-primary-1", color1);
        AddOpacity(css, "--theme-primary-2", color2);
        AddOpacity(css, "--theme-primary-3", color3);
        css.Append("--glow-primary-subtle:").Append(Rgba(color1, 0.14)).Append(';');
        css.Append("--glow-primary-medium:").Append(Rgba(color2, 0.18)).Append(';');
        css.Append("--glow-primary-strong:").Append(Rgba(color3, 0.28)).Append(';');
        return css.ToString();
    }

    private static void AppendFont(
        StringBuilder css,
        string variable,
        string family,
        Asset? asset)
    {
        if (asset is { Kind: AssetKind.Font, DeletionStatus: AssetDeletionStatus.Active }
            && asset.OriginalFileName.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase))
            css.Append(variable).Append(':').Append('"').Append(family).Append("\",sans-serif;");
    }

    private static string GetFontFamily(string? configuredFamily, string fallback)
        => !string.IsNullOrWhiteSpace(configuredFamily) && SafeFontFamily.IsMatch(configuredFamily)
            ? configuredFamily
            : fallback;

    private static void AppendFontFace(StringBuilder css, string family, int assetId)
    {
        css.Append("@font-face{font-family:\"")
            .Append(family)
            .Append("\";src:url(\"")
            .Append("/assets/fonts/")
            .Append(assetId)
            .Append("\") format(\"truetype\");font-display:swap;font-style:normal;font-weight:400;}");
    }

    private static void AddColor(StringBuilder css, string variable, string color)
        => css.Append(variable).Append(':').Append(color).Append(';');

    private static void AddOpacity(StringBuilder css, string variable, string color)
    {
        var rgb = HexToRgb(color);
        foreach (var opacity in new[] { 10, 20, 40, 60, 80 })
            css.Append(variable).Append('-').Append(opacity)
                .Append(":rgba(").Append(rgb).Append(',')
                .Append((opacity / 100d).ToString("0.##", CultureInfo.InvariantCulture))
                .Append(");");
    }

    private static string Rgba(string color, double opacity)
        => $"rgba({HexToRgb(color)},{opacity.ToString("0.##", CultureInfo.InvariantCulture)})";

    private static string HexToRgb(string color)
        => $"{Convert.ToInt32(color[1..3], 16)},{Convert.ToInt32(color[3..5], 16)},{Convert.ToInt32(color[5..7], 16)}";

    private static string NormalizeColor(string? color, string fallback)
        => IsHexColor(color) ? color!.ToUpperInvariant() : fallback;

    private static string GetTextVariant(string background, string foreground, double foregroundWeight)
    {
        while (foregroundWeight < 1)
        {
            var candidate = MixColors(foreground, background, foregroundWeight);
            if (HasContrast(candidate, background))
                return candidate;

            foregroundWeight += 0.01;
        }

        return foreground;
    }

    private static string GetAccessibleSurface(
        string background,
        string accent,
        string foreground,
        double accentWeight)
    {
        while (accentWeight > 0)
        {
            var candidate = MixColors(accent, background, accentWeight);
            if (HasContrast(foreground, candidate))
                return candidate;

            accentWeight -= 0.01;
        }

        return background;
    }

    private static string MixColors(string foreground, string background, double foregroundWeight)
    {
        var red = MixChannel(foreground, background, 1, foregroundWeight);
        var green = MixChannel(foreground, background, 3, foregroundWeight);
        var blue = MixChannel(foreground, background, 5, foregroundWeight);
        return $"#{red:X2}{green:X2}{blue:X2}";
    }

    private static int MixChannel(string foreground, string background, int start, double foregroundWeight)
    {
        var foregroundChannel = Convert.ToInt32(foreground[start..(start + 2)], 16);
        var backgroundChannel = Convert.ToInt32(background[start..(start + 2)], 16);
        return (int)Math.Round((foregroundChannel * foregroundWeight)
            + (backgroundChannel * (1 - foregroundWeight)));
    }

    private static string GetAccessibleTextColor(string background, string first, string second)
    {
        var foreground = ContrastRatio(first, background) >= ContrastRatio(second, background)
            ? first
            : second;
        if (ContrastRatio(foreground, background) >= 4.5)
            return foreground;

        var best = foreground;
        var bestRatio = ContrastRatio(best, background);
        for (var adjustment = 0.01; adjustment <= 1; adjustment += 0.01)
        {
            foreach (var target in new[] { 0, 255 })
            {
                var candidate = AdjustColor(foreground, target, adjustment);
                var ratio = ContrastRatio(candidate, background);
                if (ratio >= 4.5)
                    return candidate;
                if (ratio > bestRatio)
                {
                    best = candidate;
                    bestRatio = ratio;
                }
            }
        }

        return best;
    }

    private static string AdjustColor(string color, int target, double amount)
    {
        var channels = new int[3];
        for (var index = 0; index < channels.Length; index++)
        {
            var value = Convert.ToInt32(color[(1 + index * 2)..(3 + index * 2)], 16);
            channels[index] = (int)Math.Round(value + ((target - value) * amount));
        }

        return $"#{channels[0]:X2}{channels[1]:X2}{channels[2]:X2}";
    }

    private static string GetAccessibleTextVariant(string foreground, string background)
    {
        if (HasContrast(foreground, background))
            return foreground;

        for (var adjustment = 0.01; adjustment <= 1; adjustment += 0.01)
        {
            var darker = AdjustColor(foreground, 0, adjustment);
            if (HasContrast(darker, background))
                return darker;

            var lighter = AdjustColor(foreground, 255, adjustment);
            if (HasContrast(lighter, background))
                return lighter;
        }

        return foreground;
    }

    private static double ContrastRatio(string first, string second)
    {
        var firstLuminance = RelativeLuminance(first);
        var secondLuminance = RelativeLuminance(second);
        var lighter = Math.Max(firstLuminance, secondLuminance);
        var darker = Math.Min(firstLuminance, secondLuminance);
        return (lighter + 0.05) / (darker + 0.05);
    }

    private static bool HasContrast(string foreground, string background)
        => ContrastRatio(foreground, background) >= 4.5;

    private static double RelativeLuminance(string color)
    {
        var red = Linearize(Convert.ToInt32(color[1..3], 16) / 255d);
        var green = Linearize(Convert.ToInt32(color[3..5], 16) / 255d);
        var blue = Linearize(Convert.ToInt32(color[5..7], 16) / 255d);
        return (0.2126 * red) + (0.7152 * green) + (0.0722 * blue);
    }

    private static double Linearize(double channel)
        => channel <= 0.04045
            ? channel / 12.92
            : Math.Pow((channel + 0.055) / 1.055, 2.4);

    private static bool IsHexColor(string? color)
        => color is { Length: 7 }
           && color[0] == '#'
           && color.Skip(1).All(Uri.IsHexDigit);
}

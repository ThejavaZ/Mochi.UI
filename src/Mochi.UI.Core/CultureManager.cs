using System.Globalization;

namespace Mochi.UI.Core;

/// <summary>Reactive application culture used by localized resources.</summary>
public sealed class CultureManager
{
    public static CultureManager Current { get; } = new();

    public event Action<CultureInfo>? Changed;

    public CultureInfo CurrentCulture { get; private set; } =
        CultureInfo.CurrentUICulture;

    public void SetCulture(string name) =>
        SetCulture(CultureInfo.GetCultureInfo(name));

    public void SetCulture(CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        if (string.Equals(
                CurrentCulture.Name,
                culture.Name,
                StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        CurrentCulture = culture;
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        Changed?.Invoke(culture);
    }
}

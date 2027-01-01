using System.Globalization;
using Mochi.UI.Core;

namespace Mochi.UI.Tests;

public sealed class CultureManagerTests : IDisposable
{
    private readonly CultureInfo _culture = CultureInfo.CurrentUICulture;

    public void Dispose() => CultureManager.Current.SetCulture(_culture);

    [Fact]
    public void culture_changes_are_reactive()
    {
        var raised = new List<string>();
        void Changed(CultureInfo culture) => raised.Add(culture.Name);
        CultureManager.Current.Changed += Changed;

        try
        {
            CultureManager.Current.SetCulture("en-US");
            CultureManager.Current.SetCulture("es-MX");
            Assert.Equal(["en-US", "es-MX"], raised);
        }
        finally
        {
            CultureManager.Current.Changed -= Changed;
        }
    }
}

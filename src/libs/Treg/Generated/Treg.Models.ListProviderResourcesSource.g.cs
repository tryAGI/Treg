
#nullable enable

namespace Treg
{
    /// <summary>
    /// Default Value: auto
    /// </summary>
    public enum ListProviderResourcesSource
    {
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        Platform,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListProviderResourcesSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListProviderResourcesSource value)
        {
            return value switch
            {
                ListProviderResourcesSource.Auto => "auto",
                ListProviderResourcesSource.Platform => "platform",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListProviderResourcesSource? ToEnum(string value)
        {
            return value switch
            {
                "auto" => ListProviderResourcesSource.Auto,
                "platform" => ListProviderResourcesSource.Platform,
                _ => null,
            };
        }
    }
}

#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public enum FeedbackInCategory
    {
        /// <summary>
        ///
        /// </summary>
        Friction,
        /// <summary>
        ///
        /// </summary>
        Other,
        /// <summary>
        ///
        /// </summary>
        Pricing,
        /// <summary>
        ///
        /// </summary>
        Quality,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FeedbackInCategoryExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FeedbackInCategory value)
        {
            return value switch
            {
                FeedbackInCategory.Friction => "friction",
                FeedbackInCategory.Other => "other",
                FeedbackInCategory.Pricing => "pricing",
                FeedbackInCategory.Quality => "quality",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FeedbackInCategory? ToEnum(string value)
        {
            return value switch
            {
                "friction" => FeedbackInCategory.Friction,
                "other" => FeedbackInCategory.Other,
                "pricing" => FeedbackInCategory.Pricing,
                "quality" => FeedbackInCategory.Quality,
                _ => null,
            };
        }
    }
}
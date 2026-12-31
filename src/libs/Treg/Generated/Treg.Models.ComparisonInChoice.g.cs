
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public enum ComparisonInChoice
    {
        /// <summary>
        ///
        /// </summary>
        x1,
        /// <summary>
        ///
        /// </summary>
        x2,
        /// <summary>
        ///
        /// </summary>
        BothBad,
        /// <summary>
        ///
        /// </summary>
        Tie,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ComparisonInChoiceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ComparisonInChoice value)
        {
            return value switch
            {
                ComparisonInChoice.x1 => "1",
                ComparisonInChoice.x2 => "2",
                ComparisonInChoice.BothBad => "both_bad",
                ComparisonInChoice.Tie => "tie",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ComparisonInChoice? ToEnum(string value)
        {
            return value switch
            {
                "1" => ComparisonInChoice.x1,
                "2" => ComparisonInChoice.x2,
                "both_bad" => ComparisonInChoice.BothBad,
                "tie" => ComparisonInChoice.Tie,
                _ => null,
            };
        }
    }
}
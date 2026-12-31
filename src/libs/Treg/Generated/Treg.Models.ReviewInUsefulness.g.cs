
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public enum ReviewInUsefulness
    {
        /// <summary>
        ///
        /// </summary>
        NotSure,
        /// <summary>
        ///
        /// </summary>
        NotUseful,
        /// <summary>
        ///
        /// </summary>
        Partly,
        /// <summary>
        ///
        /// </summary>
        Useful,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ReviewInUsefulnessExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReviewInUsefulness value)
        {
            return value switch
            {
                ReviewInUsefulness.NotSure => "not_sure",
                ReviewInUsefulness.NotUseful => "not_useful",
                ReviewInUsefulness.Partly => "partly",
                ReviewInUsefulness.Useful => "useful",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReviewInUsefulness? ToEnum(string value)
        {
            return value switch
            {
                "not_sure" => ReviewInUsefulness.NotSure,
                "not_useful" => ReviewInUsefulness.NotUseful,
                "partly" => ReviewInUsefulness.Partly,
                "useful" => ReviewInUsefulness.Useful,
                _ => null,
            };
        }
    }
}

#nullable enable

namespace Treg
{
    /// <summary>
    /// Default Value: impression
    /// </summary>
    public enum ReviewInBasis
    {
        /// <summary>
        ///
        /// </summary>
        Bounced,
        /// <summary>
        ///
        /// </summary>
        CrossChecked,
        /// <summary>
        ///
        /// </summary>
        Impression,
        /// <summary>
        ///
        /// </summary>
        UserSaid,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ReviewInBasisExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReviewInBasis value)
        {
            return value switch
            {
                ReviewInBasis.Bounced => "bounced",
                ReviewInBasis.CrossChecked => "cross_checked",
                ReviewInBasis.Impression => "impression",
                ReviewInBasis.UserSaid => "user_said",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReviewInBasis? ToEnum(string value)
        {
            return value switch
            {
                "bounced" => ReviewInBasis.Bounced,
                "cross_checked" => ReviewInBasis.CrossChecked,
                "impression" => ReviewInBasis.Impression,
                "user_said" => ReviewInBasis.UserSaid,
                _ => null,
            };
        }
    }
}
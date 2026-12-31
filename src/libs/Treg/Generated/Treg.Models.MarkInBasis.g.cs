
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public enum MarkInBasis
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
    public static class MarkInBasisExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MarkInBasis value)
        {
            return value switch
            {
                MarkInBasis.Bounced => "bounced",
                MarkInBasis.CrossChecked => "cross_checked",
                MarkInBasis.Impression => "impression",
                MarkInBasis.UserSaid => "user_said",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MarkInBasis? ToEnum(string value)
        {
            return value switch
            {
                "bounced" => MarkInBasis.Bounced,
                "cross_checked" => MarkInBasis.CrossChecked,
                "impression" => MarkInBasis.Impression,
                "user_said" => MarkInBasis.UserSaid,
                _ => null,
            };
        }
    }
}
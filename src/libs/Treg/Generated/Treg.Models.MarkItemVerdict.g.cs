
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public enum MarkItemVerdict
    {
        /// <summary>
        ///
        /// </summary>
        Correct,
        /// <summary>
        ///
        /// </summary>
        Duplicate,
        /// <summary>
        ///
        /// </summary>
        Irrelevant,
        /// <summary>
        ///
        /// </summary>
        Missing,
        /// <summary>
        ///
        /// </summary>
        Other,
        /// <summary>
        ///
        /// </summary>
        Stale,
        /// <summary>
        ///
        /// </summary>
        Wrong,
        /// <summary>
        ///
        /// </summary>
        WrongEntity,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MarkItemVerdictExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MarkItemVerdict value)
        {
            return value switch
            {
                MarkItemVerdict.Correct => "correct",
                MarkItemVerdict.Duplicate => "duplicate",
                MarkItemVerdict.Irrelevant => "irrelevant",
                MarkItemVerdict.Missing => "missing",
                MarkItemVerdict.Other => "other",
                MarkItemVerdict.Stale => "stale",
                MarkItemVerdict.Wrong => "wrong",
                MarkItemVerdict.WrongEntity => "wrong_entity",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MarkItemVerdict? ToEnum(string value)
        {
            return value switch
            {
                "correct" => MarkItemVerdict.Correct,
                "duplicate" => MarkItemVerdict.Duplicate,
                "irrelevant" => MarkItemVerdict.Irrelevant,
                "missing" => MarkItemVerdict.Missing,
                "other" => MarkItemVerdict.Other,
                "stale" => MarkItemVerdict.Stale,
                "wrong" => MarkItemVerdict.Wrong,
                "wrong_entity" => MarkItemVerdict.WrongEntity,
                _ => null,
            };
        }
    }
}
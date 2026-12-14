using Apologist.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Apologist;

[JsonConverter(typeof(EvaluatorRequestReasoningEffort.EvaluatorRequestReasoningEffortSerializer))]
[Serializable]
public readonly record struct EvaluatorRequestReasoningEffort : IStringEnum
{
    public static readonly EvaluatorRequestReasoningEffort None = new(Values.None);

    public static readonly EvaluatorRequestReasoningEffort Minimal = new(Values.Minimal);

    public static readonly EvaluatorRequestReasoningEffort Low = new(Values.Low);

    public static readonly EvaluatorRequestReasoningEffort Medium = new(Values.Medium);

    public static readonly EvaluatorRequestReasoningEffort High = new(Values.High);

    public static readonly EvaluatorRequestReasoningEffort Xhigh = new(Values.Xhigh);

    public static readonly EvaluatorRequestReasoningEffort Max = new(Values.Max);

    public EvaluatorRequestReasoningEffort(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static EvaluatorRequestReasoningEffort FromCustom(string value)
    {
        return new EvaluatorRequestReasoningEffort(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(EvaluatorRequestReasoningEffort value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(EvaluatorRequestReasoningEffort value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(EvaluatorRequestReasoningEffort value) => value.Value;

    public static explicit operator EvaluatorRequestReasoningEffort(string value) => new(value);

    internal class EvaluatorRequestReasoningEffortSerializer
        : JsonConverter<EvaluatorRequestReasoningEffort>
    {
        public override EvaluatorRequestReasoningEffort Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new EvaluatorRequestReasoningEffort(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EvaluatorRequestReasoningEffort value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EvaluatorRequestReasoningEffort ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new EvaluatorRequestReasoningEffort(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EvaluatorRequestReasoningEffort value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string None = "none";

        public const string Minimal = "minimal";

        public const string Low = "low";

        public const string Medium = "medium";

        public const string High = "high";

        public const string Xhigh = "xhigh";

        public const string Max = "max";
    }
}

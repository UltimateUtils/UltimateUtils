using System.Text.Json;

namespace UltimateUtils.Extensions;

public static class JsonExtensions
{
    private static readonly JsonSerializerOptions CamelCaseOptions =
        new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
        };

    private static readonly JsonSerializerOptions CamelCaseIndentedOptions =
        new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
        };

    private static readonly JsonSerializerOptions CamelCasePropertyOnlyOptions =
        new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };

    private static readonly JsonSerializerOptions CamelCasePropertyOnlyIndentedOptions =
        new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
        };

    public static string Serialize<TValue>(this TValue value, JsonSerializerOptions? options = null)
    {
        return JsonSerializer.Serialize(value, options);
    }

    // Keep this overload, and keep `indented` required: assemblies compiled against 4.5.x or earlier bind to this exact signature
    // (removing it throws MissingMethodException), and a default value here would make `SerializeWithCamelCaseKey()` ambiguous.

    /// <summary>
    ///     Serializes <paramref name="value"/> to JSON with camelCase property names and camelCase dictionary keys.
    /// </summary>
    /// <param name="value">The value to serialize.</param>
    /// <param name="indented"><see langword="true"/> to write indented JSON.</param>
    /// <remarks>
    ///     To keep dictionary keys unchanged, use
    ///     <see cref="SerializeWithCamelCaseKey{TValue}(TValue, bool, bool)"/>.
    /// </remarks>
    public static string SerializeWithCamelCaseKey<TValue>(this TValue value, bool indented)
    {
        return value.SerializeWithCamelCaseKey(indented, convertDictionaryKeys: true);
    }

    /// <summary>
    ///     Serializes <paramref name="value"/> to JSON with camelCase property names and, by default, camelCase dictionary keys.
    /// </summary>
    /// <param name="value">The value to serialize.</param>
    /// <param name="indented"><see langword="true"/> to write indented JSON.</param>
    /// <param name="convertDictionaryKeys">
    ///     <see langword="true"/> to convert dictionary keys to camelCase;
    ///     <see langword="false"/> to write them unchanged.
    /// </param>
    /// <remarks>
    ///     Dictionary keys that differ only in the case of their first letters (e.g. <c>"Id"</c> and <c>"id"</c>) become the same key,
    ///     which produces JSON with duplicate keys. When the dictionary keys are data, keep them as they are by passing
    ///     <see langword="false"/> to <paramref name="convertDictionaryKeys"/>.
    /// </remarks>
    public static string SerializeWithCamelCaseKey<TValue>(
        this TValue value,
        bool indented = false,
        bool convertDictionaryKeys = true)
    {
        JsonSerializerOptions options =
            (convertDictionaryKeys, indented)
                switch
                {
                    (true, false) => CamelCaseOptions,
                    (true, true) => CamelCaseIndentedOptions,
                    (false, false) => CamelCasePropertyOnlyOptions,
                    (false, true) => CamelCasePropertyOnlyIndentedOptions,
                };

        return JsonSerializer.Serialize(value, options);
    }
}

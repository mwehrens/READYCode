// Copyright (c) 2026 Moonspace Labs, LLC
// Licensed under the MIT License. See LICENSE in the project root for license information.

using ReadyCode.Tokenizer;

namespace ReadyCode.Editor;

/// <summary>
/// BASIC keyword completion tables for C64 BASIC V2 and C128 BASIC 7.0.
/// Snippets use '|' to mark the initial caret position after insertion.
/// </summary>
public static class BasicCompletionProvider
{
    #region Public Properties

    /// <summary>
    /// Gets the full list of completion entries for the C64 BASIC V2 keyword set.
    /// </summary>
    public static readonly IReadOnlyList<KeywordCompletionData> AllItems = Build(BasicDialect.C64BasicV2);

    /// <summary>
    /// Gets the full list of completion entries for the C128 BASIC 7.0 keyword set.
    /// </summary>
    public static readonly IReadOnlyList<KeywordCompletionData> Basic7Items = Build(BasicDialect.C128Basic7);

    /// <summary>
    /// Gets the display order for keyword categories (e.g. for the "BASIC Keywords" reference panel).
    /// </summary>
    public static readonly IReadOnlyList<string> CategoryOrder =
    [
        "Control Flow",
        "Program Editing",
        "Variables & Data",
        "Math Functions",
        "String Functions",
        "Input & Output",
        "Files & Devices",
        "System & Memory",
        "Logical Operators",
        "Graphics & Sprites",
        "Sound & Music",
    ];

    #endregion

    #region Public Methods

    /// <summary>
    /// Returns all items whose Text starts with <paramref name="prefix"/> (case-insensitive),
    /// sorted alphabetically so the first entry is always the predictable ghost-text suggestion.
    /// </summary>
    public static List<KeywordCompletionData> GetMatches(string prefix)
        => GetMatches(prefix, BasicDialect.C64BasicV2);

    /// <summary>
    /// Returns all selected-dialect items whose text starts with <paramref name="prefix"/>,
    /// sorted alphabetically so the first entry is always the predictable ghost-text suggestion.
    /// </summary>
    public static List<KeywordCompletionData> GetMatches(string prefix, BasicDialect dialect)
    {
        if (string.IsNullOrEmpty(prefix)) return [];
        return [.. GetItems(dialect)
            .Where(i => i.Text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            .OrderBy(i => i.Text, StringComparer.OrdinalIgnoreCase)];
    }

    /// <summary>
    /// Gets the completion entries for the selected BASIC dialect.
    /// </summary>
    public static IReadOnlyList<KeywordCompletionData> GetItems(BasicDialect dialect) =>
        dialect switch
        {
            BasicDialect.C64BasicV2 => AllItems,
            BasicDialect.C128Basic7 => Basic7Items,
            _ => throw new ArgumentOutOfRangeException(nameof(dialect), dialect, "Unsupported BASIC dialect."),
        };

    #endregion

    #region Private Methods

    // BASIC V2 metadata comes from its token table; BASIC 7.0 adds its own two-byte-token metadata.
    // Keywords with no completion metadata (the single-character operators) are excluded.
    private static KeywordCompletionData[] Build(BasicDialect dialect)
    {
        var items = BasicTokens.Keywords
            .Where(kv => kv.Value.Snippet != null)
            .Select(kv => new KeywordCompletionData(kv.Key, kv.Value.Snippet!, kv.Value.Description!, kv.Value.Category!))
            .ToList();

        if (dialect == BasicDialect.C128Basic7)
        {
            items.AddRange(CbmBasic7Tokens.CompletionInfo.Select(kv =>
                new KeywordCompletionData(
                    kv.Key,
                    kv.Value.Snippet,
                    $"Syntax: {CbmBasic7Tokens.SyntaxInfo[kv.Key]}\r\n{kv.Value.Description}",
                    kv.Value.Category)));
        }

        return [.. items];
    }

    #endregion
}

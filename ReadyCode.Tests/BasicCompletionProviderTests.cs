// Copyright (c) 2026 Moonspace Labs, LLC
// Licensed under the MIT License. See LICENSE in the project root for license information.

using ReadyCode.Editor;
using ReadyCode.Tokenizer;
using Xunit;

namespace ReadyCode.Tests;

public class BasicCompletionProviderTests
{
    [Theory]
    [InlineData("BANK")]
    [InlineData("GRAPHIC")]
    [InlineData("INSTR")]
    [InlineData("POINTER")]
    public void GetMatches_Basic7IncludesExtendedKeywords(string keyword)
    {
        Assert.Contains(BasicCompletionProvider.GetMatches(keyword, BasicDialect.C128Basic7),
            item => item.Text == keyword);
        Assert.DoesNotContain(BasicCompletionProvider.GetMatches(keyword), item => item.Text == keyword);
    }

    [Theory]
    [InlineData("RGR", "0-9")]
    [InlineData("INSTR", "1-255", "0-255")]
    [InlineData("POT", "0-255", "256")]
    [InlineData("RSPPOS", "1-8", "0-511")]
    [InlineData("POINTER", "0 to 65535")]
    public void GetItems_Basic7FunctionTooltipsIncludeReferenceRanges(string keyword, params string[] ranges)
    {
        var item = Assert.Single(BasicCompletionProvider.GetItems(BasicDialect.C128Basic7),
            candidate => candidate.Text == keyword);
        string description = item.Description.ToString()!;

        foreach (string range in ranges)
            Assert.Contains(range, description);
    }

    [Fact]
    public void GetItems_EveryBasic7OnlyKeywordHasSyntaxOnItsTooltipSecondLine()
    {
        var basic2Keywords = BasicCompletionProvider.AllItems.Select(item => item.Text).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var basic7OnlyItems = BasicCompletionProvider.GetItems(BasicDialect.C128Basic7)
            .Where(item => !basic2Keywords.Contains(item.Text))
            .ToList();

        Assert.NotEmpty(basic7OnlyItems);
        foreach (var item in basic7OnlyItems)
        {
            string[] lines = item.Description.ToString()!.Split("\r\n");
            Assert.StartsWith("Syntax: ", lines[0]);
            Assert.True(lines.Length >= 2);
            Assert.NotEmpty(lines[1]);
        }

        var draw = Assert.Single(basic7OnlyItems, item => item.Text == "DRAW");
        Assert.Contains(
            "Syntax: DRAW [ colorSource ] [ { TO | , } { [ + | - ] xVal",
            draw.Description.ToString());
    }
}

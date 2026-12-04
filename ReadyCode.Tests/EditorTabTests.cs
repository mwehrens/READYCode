// Copyright (c) 2026 Moonspace Labs, LLC
// Licensed under the MIT License. See LICENSE in the project root for license information.

using ReadyCode.Models;
using ReadyCode.Tokenizer;
using Xunit;

namespace ReadyCode.Tests;

public class EditorTabTests
{
    [Fact]
    public void BasicDialect_NotifiesChangesForBoundControls()
    {
        var tab = new EditorTab();
        var changedProperties = new List<string?>();
        tab.PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName);

        tab.BasicDialect = BasicDialect.C128Basic7;

        Assert.Equal(BasicDialect.C128Basic7, tab.BasicDialect);
        Assert.Contains(nameof(EditorTab.BasicDialect), changedProperties);
    }
}

using WinInspector.Core.Gui;
using Xunit;

namespace WinInspector.Core.Tests;

public class TextScrollRuleTests
{
    // 100 characters; the view shows characters 0..19 at the top.
    private const int TextLength = 100;

    [Fact]
    public void ScrollingUpAtTheTopIsNotTaken()
    {
        Assert.False(TextScrollRule.ShouldTakeWheel(firstVisible: 0, lastVisible: 19, textLength: TextLength, up: true));
    }

    [Fact]
    public void ScrollingUpAwayFromTheTopIsTaken()
    {
        Assert.True(TextScrollRule.ShouldTakeWheel(firstVisible: 5, lastVisible: 24, textLength: TextLength, up: true));
    }

    [Fact]
    public void ScrollingDownAtTheEndIsNotTaken()
    {
        Assert.False(TextScrollRule.ShouldTakeWheel(firstVisible: 80, lastVisible: TextLength - 1, textLength: TextLength, up: false));
    }

    [Fact]
    public void ScrollingDownBeforeTheEndIsTaken()
    {
        Assert.True(TextScrollRule.ShouldTakeWheel(firstVisible: 0, lastVisible: 19, textLength: TextLength, up: false));
    }

    [Fact]
    public void ScrollingDownOneCharacterBeforeTheEndIsTaken()
    {
        Assert.True(TextScrollRule.ShouldTakeWheel(firstVisible: 0, lastVisible: TextLength - 2, textLength: TextLength, up: false));
    }

    [Fact]
    public void ScrollingUpOneCharacterAwayFromTheTopIsTaken()
    {
        Assert.True(TextScrollRule.ShouldTakeWheel(firstVisible: 1, lastVisible: 20, textLength: TextLength, up: true));
    }

    [Fact]
    public void SingleCharacterTextIsNotTakenInEitherDirection()
    {
        Assert.False(TextScrollRule.ShouldTakeWheel(firstVisible: 0, lastVisible: 0, textLength: 1, up: true));
        Assert.False(TextScrollRule.ShouldTakeWheel(firstVisible: 0, lastVisible: 0, textLength: 1, up: false));
    }

    [Fact]
    public void EmptyTextIsNotTakenInEitherDirection()
    {
        Assert.False(TextScrollRule.ShouldTakeWheel(firstVisible: 0, lastVisible: 0, textLength: 0, up: true));
        Assert.False(TextScrollRule.ShouldTakeWheel(firstVisible: 0, lastVisible: 0, textLength: 0, up: false));
    }

    [Fact]
    public void WholeTextVisibleIsNotTakenInEitherDirection()
    {
        Assert.False(TextScrollRule.ShouldTakeWheel(firstVisible: 0, lastVisible: TextLength - 1, textLength: TextLength, up: true));
        Assert.False(TextScrollRule.ShouldTakeWheel(firstVisible: 0, lastVisible: TextLength - 1, textLength: TextLength, up: false));
    }
}

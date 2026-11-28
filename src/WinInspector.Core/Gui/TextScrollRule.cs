namespace WinInspector.Core.Gui;

/// <summary>
/// Decides whether a multi-line text box should take the mouse wheel, based on the characters visible at its edges.
/// Pure logic; the caller reads the indexes from the control.
/// </summary>
public static class TextScrollRule
{
    /// <summary>
    /// True when the text box can still scroll in the wheel's direction. At the top when scrolling up, or at the end
    /// when scrolling down, it returns false so the wheel passes to the page. Empty text never takes the wheel.
    /// </summary>
    /// <param name="firstVisible">Index of the character at the top-left of the visible area.</param>
    /// <param name="lastVisible">Index of the character at the bottom-right of the visible area.</param>
    /// <param name="textLength">Total number of characters in the text.</param>
    /// <param name="up">True when the wheel is turning up.</param>
    public static bool ShouldTakeWheel(int firstVisible, int lastVisible, int textLength, bool up)
    {
        if (textLength <= 0) return false;
        if (up) return firstVisible > 0;
        return lastVisible < textLength - 1;
    }
}

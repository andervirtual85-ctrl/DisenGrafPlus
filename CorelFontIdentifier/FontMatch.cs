namespace DisenGraf.CorelFontIdentifier;

public sealed record FontMatch(
    int Index,
    string ObjectName,
    bool IsEditableText,
    string FontName,
    string FontStyle,
    string Size,
    string Text,
    string Note);


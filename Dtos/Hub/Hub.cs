namespace RealTimeCollaborativeApp.Dtos.Hub
{

    public class CursorPayload
    {
        public int Line { get; set; }
        public int Column { get; set; }
        public List<SelectionRange>? Selections { get; set; }
        public string? Color { get; set; }
    }

    public class SelectionRange
    {
        public int StartLine { get; set; }
        public int StartColumn { get; set; }
        public int EndLine { get; set; }
        public int EndColumn { get; set; }
    }

    public class CodeChange
    {
        public int Version { get; set; }
        public TextRange Range { get; set; } = new TextRange();
        public string Text { get; set; } = string.Empty;
    }

    public class TextRange
    {
        public int StartLine { get; set; }
        public int StartColumn { get; set; }
        public int EndLine { get; set; }
        public int EndColumn { get; set; }
    }
}

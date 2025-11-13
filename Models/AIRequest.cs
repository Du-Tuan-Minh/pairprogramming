namespace RealTimeCollaborativeApp.Models
{
    // Request Models
    public class CodeRequest
    {
        public string Code { get; set; }
        public string Language { get; set; }
    }

    public class ProblemHintRequest
    {
        public string ProblemDescription { get; set; }
    }

    public class SyntaxHintRequest
    {
        public string Code { get; set; }
        public string Language { get; set; }
        public string ErrorLog { get; set; }
    }

    public class LogicHintRequest
    {
        public string Code { get; set; }
        public string Problem { get; set; }
        public string TestCases { get; set; } 
        public string ErrorLog { get; set; }
    }

    public class QuestionGenerationRequest
    {
        public string Topics { get; set; }
        public int Quantity { get; set; }
        public int TimeLimit { get; set; }
        public string Difficulty { get; set; } 
        public string Description { get; set; }
        public int TestCaseCount { get; set; } 
    }
}

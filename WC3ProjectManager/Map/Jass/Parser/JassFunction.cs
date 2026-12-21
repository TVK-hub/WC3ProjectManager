namespace WC3ProjectManager.Map.Jass.Parser
{
    public class JassFunction : JassStmt
    {
        public string Name { get; set; } = "";
        public string Takes { get; set; } = "";
        public string Returns { get; set; } = "";
        public string Code { get; set; } = "";
        public int EndPos { get; set; } = 0;
    }
}

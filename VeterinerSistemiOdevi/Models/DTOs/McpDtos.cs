namespace VeterinerSistemiOdevi.Models.DTOs
{
    public class McpAracTanimiDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public object InputSchema { get; set; } = new();
    }

    public class McpCalistirIstekDto
    {
        public string ToolName { get; set; } = string.Empty;
        public Dictionary<string, string>? Arguments { get; set; }
    }

    public class AsistanSohbetIstekDto
    {
        public string Mesaj { get; set; } = string.Empty;
    }

    public class AsistanSohbetYanitDto
    {
        public string Yanit { get; set; } = string.Empty;
        public string? KullanilanArac { get; set; }
        public Dictionary<string, string>? AracParametreleri { get; set; }
        public string? AracCiktisiJson { get; set; }
    }
}

namespace CheckInProApiService.Models
{
    public class ToolConfig
    {
        public List<ToolDefinition> Tools { get; set; } = new List<ToolDefinition>();
    }


    public class ToolDefinition
    {
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public object? Parameters { get; set; }
    }

}

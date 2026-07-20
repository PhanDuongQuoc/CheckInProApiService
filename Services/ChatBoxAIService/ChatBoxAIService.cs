using Mscc.GenerativeAI;
using Mscc.GenerativeAI.Types;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using ToolConfigModel = CheckInProApiService.Models.ToolConfig;
using System.Text;
namespace CheckInProApiService.Services.ChatBoxAIService
{
    public class ChatBoxAIService
    {
        private readonly IConfiguration _config;
        private readonly AIToolFunction _toolFunc;


        public ChatBoxAIService(IConfiguration config, AIToolFunction toolFunc)
        {
            _config = config;
            _toolFunc = toolFunc;
        }


        public async Task<string> Ask(string question)
        {

            var apiKey = _config["Gemini:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException("Missing configuration value: Gemini:ApiKey");
            }


            var systemPrompt = LoadPrompt();

            var tools = LoadTools();

            var finalPrompt = $@"{systemPrompt}Câu hỏi của người dùng: {question}";


            var toolResult = await ExecuteMappedTool(question, tools);

            if (string.IsNullOrWhiteSpace(toolResult) == false)
            {
                return toolResult;
            }

            var googleAI = new GoogleAI(apiKey);


            var model = googleAI.GenerativeModel(
                model: Model.Gemini25Flash
            );


            var response = await model.GenerateContent(finalPrompt);


            return response.Text ?? string.Empty;
        }

        private async Task<string?> ExecuteMappedTool(string question, ToolConfigModel tools)
        {
           var handlers = new List<Func<string, ToolConfigModel, Task<string?>>>
           {
             _toolFunc.GetAIAllEmployeesAsync,
             _toolFunc.GetAIAllDepartmentsAsync
           };
            foreach (var handler in handlers)
            {
                var result = await handler(question, tools);
                if (result != null)
                {
                    return result;
                }

            }

            return null;
        }





        private string LoadPrompt()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "AIServices", "Prompts", "system_prompt.txt");


            if (!File.Exists(path))
            {
                throw new Exception($"Không tìm thấy prompt: {path}");
            }


            return File.ReadAllText(path, Encoding.UTF8);
        }

        private ToolConfigModel LoadTools()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "AIServices", "Tools", "tools.yaml");

            if (!File.Exists(path))
            {
                throw new Exception($"Không tìm thấy tools: {path}");
            }

            var yaml = File.ReadAllText(path, Encoding.UTF8);


            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .IgnoreUnmatchedProperties()
                .Build();


            return deserializer.Deserialize<ToolConfigModel>(yaml) ?? new ToolConfigModel();
        }

    }
}

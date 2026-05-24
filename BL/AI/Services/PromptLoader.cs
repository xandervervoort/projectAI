using IP.BL.Domain.Projects.Surveys;

namespace IP.BL.AI.Services;

public class PromptLoader
{
    private readonly Dictionary<string, string> _prompts = new();
    private readonly string _globalRoot;

    public PromptLoader(string promptsRoot)
    {
        _globalRoot = promptsRoot;
        LoadAll();
    }

    public string Get(string service, string promptName)
    {
        var key = $"{service}/{promptName}";
        if(_prompts.TryGetValue(key, out var prompt)) return prompt;
        throw new KeyNotFoundException($"Prompt not found: {promptName}");
    }

    public IEnumerable<(string service, string promptName, string content)> GetAll()
    {
        return _prompts.Select(kv =>
        {
            var parts = kv.Key.Split('/', 2);
            return (service: parts[0], promptName: parts[1], content: kv.Value);
        }).OrderBy(p => p.service).ThenBy(p => p.promptName);   
    }

    public void Save(string service, string promptName, string content)
    {
        var globalDir = Path.Combine(_globalRoot, "global");
        var serviceDir =  Path.Combine(globalDir, service);
        var filePath = Path.Combine(serviceDir, $"{promptName}.md");
        
        if(!File.Exists(filePath)) throw new FileNotFoundException($"Prompt file not found: {filePath}");
        
        File.WriteAllText(filePath, content.Trim());
        
        var key =  $"{service}/{promptName}";
        _prompts[key] = content.Trim();
    }

    public string BuildSurveyChatPrompt(IEnumerable<Question> questions, string projectPromptExstension)
    {
        var template = Get("survey-chat", "system");

        var questionList = questions.Select(q =>
        {
            var line = $"{q.Id} | {q.Type} | {q.QuestionTitle}";
            if(q.Options?.Any() == true)
                line += $" | Options: {string.Join(", ", q.Options.Select(o => o.Value))}";
            return line;
        });

        return template
            .Replace("{{PROJECT_PROMPT_EXTENSION}}", projectPromptExstension ?? string.Empty)
            .Replace("{{CURRENT_QUESTION}}", string.Join("\n", questionList));   
    }
    
    
    private void LoadAll()
    {
        var globalDir = Path.Combine(_globalRoot, "global");
        
        if (!Directory.Exists(_globalRoot)) throw new DirectoryNotFoundException($"Prompt directory not found: {_globalRoot}");

        foreach (var serviceDir in Directory.EnumerateDirectories(globalDir))
        {
            var serviceName = Path.GetFileName(serviceDir);

            foreach (var file in Directory.EnumerateFiles(serviceDir, "*.md"))
            {
                var promptName = Path.GetFileNameWithoutExtension(file);
                var key = $"{serviceName}/{promptName}";
                _prompts[key] = File.ReadAllText(file).Trim();
            }
        }
        
    }
}
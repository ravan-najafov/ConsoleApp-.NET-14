using System.Text.Json;

interface IQuestionStorage
{
    void SaveQuestions(List<Question> questions);
    List<Question> LoadQuestions();
}

interface IAdminStorage
{
    void SaveAdmins(List<Admin> admins);
    List<Admin> LoadAdmins();
}

class JsonQuestionStorage : IQuestionStorage
{
    private string filePath = "../../../questions.json";

    public void SaveQuestions(List<Question> questions)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(questions, options);
        File.WriteAllText(filePath, json);
    }

    public List<Question> LoadQuestions()
    {
        Console.WriteLine("Put k questions.json: " + Path.GetFullPath(filePath));
        if (!File.Exists(filePath))
        {
            return new List<Question>();
        }

        string json = File.ReadAllText(filePath);

        if (string.IsNullOrEmpty(json))
        {
            return new List<Question>();
        }

        return JsonSerializer.Deserialize<List<Question>>(json) ?? new List<Question>();
    }
}

class JsonAdminsStorage : IAdminStorage
{
    private string filePath = "../../../admins.json";
    public void SaveAdmins(List<Admin> admins)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(admins, options);
        File.WriteAllText(filePath, json);
    }
    public List<Admin> LoadAdmins()
    {
        if (!File.Exists(filePath))
        {
            return new List<Admin>();
        }
        string json = File.ReadAllText(filePath);
        if (string.IsNullOrEmpty(json))
        {
            return new List<Admin>();
        }
        return JsonSerializer.Deserialize<List<Admin>>(json) ?? new List<Admin>();
    }
}
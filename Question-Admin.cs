class Question
{
    public string? text { get; set; }
    public string[]? options { get; set; }
    public int[]? correctAnswers { get; set; }
    public string? category { get; set; }

    public Question(string text, string[] options, int[] correctAnswers, string category)
    {
        this.text = text;
        this.options = options;
        this.correctAnswers = correctAnswers;
        this.category = category;
    }
}

class Quiz
{
    public string category { set; get; }
    public List<Question> questions { set; get; }

    public Quiz(string category, List<Question> allQuestions)
    {
        this.category = category;
        this.questions = allQuestions
            .Where(q => q.category == category)
            .OrderBy(q => Guid.NewGuid())
            .Take(20)
            .ToList();
    }
}

class QuizAnswers
{
    public string login { get; set; }
    public int points { get; set; }
    public DateOnly date { get; set; }
    public string category { get; set; }
}

class adminSettings
{
    static public void createNewQuestionAndQuiz()
    {
        Console.Write("Input new question: ");
        string inputText = Console.ReadLine();

        Console.Write("Input new question's options (comma separated): ");
        string inputOptions = Console.ReadLine();
        string[] options = inputOptions.Split(',')
                                       .Select(o => o.Trim())
                                       .ToArray();

        Console.Write("Input new question's correct answers (for example 1,3): ");
        string inputAnswers = Console.ReadLine();
        int[] answers = inputAnswers.Split(',')
                                    .Select(a => int.Parse(a.Trim()) - 1)
                                    .ToArray();

        Console.Write("Input new question's category: ");
        string category = Console.ReadLine();

        var questionStorage = new JsonQuestionStorage();
        List<Question> allQuestions = questionStorage.LoadQuestions();

        bool categoryExists = allQuestions.Any(q => q.category == category);

        if (!categoryExists)
        {
            Console.WriteLine($"Category '{category}' doesn't exist yet. Creating new category!");
        }

        Console.WriteLine("Question added!");
        Console.WriteLine();
        Question newQuestion = new Question(inputText, options, answers, category);
        allQuestions.Add(newQuestion);
        questionStorage.SaveQuestions(allQuestions);
    }
    
    static public void deleteQuestion()
    {
        Console.Write("Input question's text to delete: ");
        string text = Console.ReadLine();

        var storageQuestions = new JsonQuestionStorage();
        List<Question> allQuestions = storageQuestions.LoadQuestions();

        bool questionExists = allQuestions.Any(q => q.text == text);

        if (!questionExists)
        {
            Console.WriteLine("This question doesn't exists!");
            return;
        }

        allQuestions.RemoveAll(q => q.text == text);
        storageQuestions.SaveQuestions(allQuestions);
        Console.WriteLine("Question deleted successfully!");
        Console.WriteLine();
    }
}
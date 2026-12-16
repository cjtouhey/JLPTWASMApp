namespace WebLASolution.Client;
using System.Net.Http.Json;

public class ConversationService(HttpClient http)
{
    public async Task<ConversationModel?> GetConversationAsync(int id)
    {
        return await http.GetFromJsonAsync<ConversationModel>(
            $"/api/conversations/{id}");
    }
}

public class ConversationModel
{
    public int ConversationId { get; set; }
    public string Title { get; set; } = "";
    public List<DialogueQuestionModel> Questions { get; set; } = new();
}

public class DialogueQuestionModel
{
    public int QuestionId { get; set; }

    public int ConversationId { get; set; }

    public int StepNumber { get; set; }

    public string QuestionText { get; set; } = "";

    public string CorrectAnswer { get; set; } = "";

    public string WrongAnswer1 { get; set; } = "";

    public string WrongAnswer2 { get; set; } = "";

    public string WrongAnswer3 { get; set; } = "";

    public string WrongAnswer4 { get; set; } = "";

}
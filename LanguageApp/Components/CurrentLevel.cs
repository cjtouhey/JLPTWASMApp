
public class CurrentLevel
{
    public int CurrentStudyType {get; set;}
    public int CurrentLevelIndex { get; set; }

    public void Reset()
    {
        CurrentLevelIndex = 0; // JLPT 1-5
        CurrentStudyType = 0; // 0 Conversation,  1 Vocab,  2 Grammar 
    }
}
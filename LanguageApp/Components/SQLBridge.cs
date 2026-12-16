namespace LanguageApp.Components;

public static class SQLBridge
{
    

}


public class DialogueTemplate
{
    // Parent Table
    public int ConvoId;
    public string ConvoName;
    
    //Sub Table
    public int QuestionId;
    public int StepNumber;
    public string QuestionText;
    public string CorrectAnswerText;
    public string WrongAnswerText1;
    public string WrongAnswerText2;
    public string WrongAnswerText3;
    public string WrongAnswerText4;
    public string WrongAnswerText5;

}
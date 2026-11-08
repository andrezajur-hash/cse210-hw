using System.Collections.Generic;

public class PromptGenerator
{
    public List<string> _prompts = new List<string>
    {
        "What did I learn today?",
        "What did I enjoy most today, and why?",
        "How did I take care of myself today?",
        "Who did I connect with today, and how did I feel?",
        "What would I like to do differently tomorrow?"
    };
    public string GetRandomPrompt()
    {
        Random random = new Random();
        int index = random.Next(_prompts.Count);
        return _prompts[index];
    }
}
namespace Domain;

public class Event
{
    public string Name{ get; private set; }
    public string Type{ get; private set; }
    
    public List<Choice> Choices{ get; private set; }

    public Event(string name, string type, List<Choice> choices)
    {
        Name = name;
        Type = type;
        Choices = choices;
    }
    
}
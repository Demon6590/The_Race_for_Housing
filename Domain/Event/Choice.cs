namespace Domain;

public class Choice
{
    public string Name{ get; private set; }
    
    public string Type{ get; private set; }
    
    private object? Value{ get; private set; }

    public Choice(string name, string type, object value)
    {
        Name = name;
        Type = type;
        Value = value;
    }
}
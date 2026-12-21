namespace Domain;

public abstract class Character
{
    
    protected string _lastName { get; }
    protected string _firstName { get; }
    protected Stand? _stand { get; private set; }
    protected int _healthier { get; }
    protected int _stamina { get; }

    public Character(string lastName, string firstName, int healthier, int stamina, Stand? stand = null)
    {
        _lastName = lastName;
        _firstName = firstName;
        _healthier = healthier;
        _stamina = stamina;
        _stand = stand;
    }

    public void SetStand(Stand stand) 
    {
        if (_stand == null)
        {
            _stand = stand;
        }
    }
}
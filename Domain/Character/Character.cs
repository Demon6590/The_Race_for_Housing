namespace Domain;

public abstract class Character
{
    
    protected string _lastName { get; private set;}
    protected string _firstName { get; private set;}
    protected Stand? _stand { get; private set; }
    protected int _healthier { get; private set;}
    protected int _stamina { get; private set;}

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
    
    public bool isAlive() 
    {
        if (_healthier <= 0)
        {
            return false
        }
        return true;
    }
}
namespace Domain;

public abstract class Character
{
    private string _lastName{ get;}
    private string _firstName{ get;}
    
    private Stand? _stand{get;}
    
    private int _healthier { get; }
    
    private int _stamina { get; }
    
    
    public Character(string lastName, string firstName, int healthier, int stamina, Stand? stand = null)
    {
        _lastName = lastName;
        _firstName = firstName;
        _healthier = healthier;
        _stamina = stamina;
        _stand = stand;
    }

    public void setStand(Stand stand)
    {
        if (_stand == null)
        {
            _stand = stand;
        }
        return;
    }
    
    
    
}
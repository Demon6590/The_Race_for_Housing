namespace Domain;

public class Battle
{
    public Character _Player { get; private set; }
    public Character _NPS { get; private set; }


    public Character Victory()
    {
        if (!_Player.isAlive)
        {
            return _NPS;
        }

        if (!_NPS.isAlive)
        {
            return _Player
        }

        if (_Player.isAlive && _NPS.isAlive)
        {
            return null;
        }
        
        
    }
    
}
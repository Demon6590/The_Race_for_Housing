namespace Domain;

public class Player : Character
{
    private List<string> Desires { get; };

    public Player(string lastName, string firstName, int healthier, int stamina, Stand? stand = null,
        List<string> desires)
        : base(lastName, firstName, healthier, stamina, stand)
    {
        Desires = desires;
    }
}
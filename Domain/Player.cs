namespace Domain;

public class Player : Character
{
    public Player(string lastName, string firstName, int healthier, int stamina, Stand? stand = null)
        : base(lastName, firstName, healthier, stamina, stand)
}
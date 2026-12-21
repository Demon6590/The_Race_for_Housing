namespace Domain;

public class NPC
{
    public NPC(string lastName, string firstName, int healthier, int stamina, Stand? stand = null)
        : base(lastName, firstName, healthier, stamina, stand)
}
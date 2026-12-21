namespace Domain;

public class NPC
{
    private string Motivation { get; }

    public NPC(string lastName, string firstName, int healthier, int stamina, Stand? stand = null, string motivation)
        : base(lastName, firstName, healthier, stamina, stand)
    {
        Motivation = motivation;
    }
}
namespace Domain;

public class NPC
{
    public string Motivation { get; private set; }

    public NPC(string lastName, string firstName, int healthier, int stamina, Stand? stand = null, string motivation)
        : base(lastName, firstName, healthier, stamina, stand)
    {
        Motivation = motivation;
    }
}
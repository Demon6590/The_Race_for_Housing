namespace Domain;

public class Player : Character
{
    public List<string> Desires { get; private set; };
	public int Age {get; private set;}

    public Player(string lastName, string firstName, int healthier, int stamina, Stand? stand = null,
        List<string> desires, int age)
        : base(lastName, firstName, healthier, stamina, stand)
    {
        Desires = desires;
		Age = age;
    }
	public void ageUP(int years){
		if (years <= 0){
			return;
		}
		Age += years
		
	}
}
namespace Domain;

public class Battle
{
    public Player Player { get; private set; } 
    public NPC Npc { get; private set; } 

    public Battle(Player player, NPC npc)
    {
        Player = player;
        Npc = npc;
    }

    public Character? Victory() 
    { 
        if (!Player.IsAlive) 
        { 
            return Npc; 
        } 
        
        if (!Npc.IsAlive) 
        { 
            return Player; 
        } 
    } 
    
}
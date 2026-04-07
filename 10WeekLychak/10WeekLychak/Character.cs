namespace _10WeekLychak;

public enum PersStatus
{
    Alive,
    Dead
}

public class Character
{
    public string Name { get; set; }
    public string Role { get; set; }
    public int LVL { get; set; }
    public double HP { get; set; }
    public double Aurum { get; set; }
    public PersStatus Status { get; set; } 

    public override string ToString() =>
        $"Name {Name}, ({Role}) | LVL {LVL} | HP {HP} | Coins {Aurum} | {Status}";
}

public class GameEvent
{
    public int TurnNumber { get; set; }
    public string Description { get; set; }
    public string Type { get; set; } 
    public string StatChange { get; set; }

    public override string ToString() => 
        $"Хід {TurnNumber} ({Type}) --- {Description} [{StatChange}]";
}
namespace DwarfColony.Dwarfs_settup;

public enum Profession
{
    Miner,
    Warrior,
    Builder,
    Farmer,
    Smith
}

public abstract class Dwarf
{
    private static int _nextId = 1;
    public int Id { get; protected set; }
    public string Name { get; protected init; }
    public Profession Profession { get; protected init; }
    public int Level {get; protected init;}
    public int Age {get; protected set;}

    protected Dwarf()
    {
        Id = _nextId++;
    }
    public abstract void Work();

    public override string? ToString()
    {
        return $"{Name} is a {Profession} and is {Level} years old. And my ID is {Id}";
    }
}
using DwarfColony.Dwarfs_settup;

namespace DwarfColony.Dwarfs_classes;

public class Warrior: Dwarf
{
    public Warrior(string name, int level, int age) : base()
    {
        Profession = Profession.Warrior;
        Name = name;
        Level = level;
        Age = age;
    }
    
    public override void Work()
    {
        Console.WriteLine("Fighting..");
    }
    
}
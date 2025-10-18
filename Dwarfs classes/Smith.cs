using DwarfColony.Dwarfs_settup;

namespace DwarfColony.Dwarfs_classes;

public class Smith: Dwarf
{
    public Smith(string name, int level, int age) : base()
    {
        Profession = Profession.Smith;
        Name = name;
        Level = level;
        Age = age;
    }
    
    public override void Work()
    {
        Console.WriteLine("Smithing..");
    }
    
}
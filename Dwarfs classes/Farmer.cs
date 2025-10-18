using DwarfColony.Dwarfs_settup;

namespace DwarfColony.Dwarfs_classes;

public class Farmer: Dwarf
{
    public Farmer(string name, int level, int age) : base()
    {
        Profession = Profession.Farmer;
        Name = name;
        Level = level;
        Age = age;
    }
    
    public override void Work()
    {
        Console.WriteLine("Farming..");
    }
}
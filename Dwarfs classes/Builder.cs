using DwarfColony.Dwarfs_settup;

namespace DwarfColony.Dwarfs_classes;

public class Builder: Dwarf
{
    public Builder(string name, int level, int age) : base()
    {
        Profession = Profession.Builder;
        Name = name;
        Level = level;
        Age = age;
    }
    
    public override void Work()
    {
        Console.WriteLine("Building..");
    }
}
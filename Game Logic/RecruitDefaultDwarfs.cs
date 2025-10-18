using DwarfColony;
using DwarfColony.Dwarfs_classes;
using DwarfColony.Dwarfs_settup;

namespace DwarfColony.Game_Logic;

public class RecruitDefaultDwarfs
{
    public readonly List<Dwarf> Dwarves = new List<Dwarf>();

    public RecruitDefaultDwarfs()
    {
        // Miners
        Dwarves.Add(new Miner("Thrain", 10, 165));
        Dwarves.Add(new Miner("Frerin", 5, 140));
        Dwarves.Add(new Miner("Dwalin", 6, 185));
        Dwarves.Add(new Miner("Dis", 3, 144));

        // Warriors
        Dwarves.Add(new Warrior("Thorin", 10, 210));
        Dwarves.Add(new Warrior("Balin", 6, 185));
        Dwarves.Add(new Warrior("Gimli", 4, 140));

        // Smiths
        Dwarves.Add(new Smith("Bombur", 8, 119));
        Dwarves.Add(new Smith("Bofur", 6, 160));
        Dwarves.Add(new Smith("Nori", 4, 134));

        // Builders
        Dwarves.Add(new Builder("Ori", 7, 201));
        Dwarves.Add(new Builder("Dori", 4, 188));
        Dwarves.Add(new Builder("Oin", 8, 223));

        // Farmers
        Dwarves.Add(new Farmer("Fundin", 8, 163));
        Dwarves.Add(new Farmer("Mundin", 5, 140));
    }

    public void RecruitDwarfMiner(string name, int level, int age)
    {
        Dwarves.Add(new Miner(name, level, age));
    }

    public void RecruitDwarfWarrior(string name, int level, int age)
    {
        Dwarves.Add(new Warrior(name, level, age));
    }

    public void RecruitDwarfSmith(string name, int level, int age)
    {
        Dwarves.Add(new Smith(name, level, age));
    }

    public void RecruitDwarfFarmer(string name, int level, int age)
    {
        Dwarves.Add(new Farmer(name, level, age));
    }
    
    public void RecruitDwarfBuilder(string name, int level, int age)
    {
        Dwarves.Add(new Builder(name, level, age));
    }
}
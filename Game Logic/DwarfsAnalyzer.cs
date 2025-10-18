using DwarfColony;
using DwarfColony.Dwarfs_settup;

namespace DwarfColony.Game_Logic;

public class DwarfsAnalyzer
{
    private readonly RecruitDefaultDwarfs _recruitDefaultDwarfs = new RecruitDefaultDwarfs();

    private string NamesByProfession(Profession profession, string separator = "\n")
    {
        return string.Join(separator,
            _recruitDefaultDwarfs.Dwarves
                .Where(d => d.Profession == profession)
                .OrderByDescending(d => d.Level)
                .Select(d => $"Name: {d.Name} Profession: {d.Profession} Level: {d.Level}")
        );
    }

    public DwarfsAnalyzer(RecruitDefaultDwarfs recruitDefaultDwarfs)
    {
        _recruitDefaultDwarfs = recruitDefaultDwarfs;
    }

    public string DwarfMiners()
    {
        return NamesByProfession(Profession.Miner);
    }

    public string DwarfWarriors()
    {
        return NamesByProfession(Profession.Warrior);
    }

    public string DwarfFarmers()
    {
        return NamesByProfession(Profession.Farmer);
    }

    public string DwarfBuilders()
    {
        return NamesByProfession(Profession.Builder);
    }

    public string DwarfSmiths()
    {
        return NamesByProfession(Profession.Smith);
    }

    public string SortByLevel(string separator = "\n")
    {
        return string.Join(separator, _recruitDefaultDwarfs.Dwarves
            .OrderByDescending(d => d.Level)
            .Select(d => $"{d.Name} : {d.Profession} Level: {d.Level}"));
    }

    public string SortedByAge(string separator = "\n")
    {
        return string.Join(separator, _recruitDefaultDwarfs.Dwarves
            .OrderByDescending(d => d.Age)
            .Select(d => $"{d.Name} : {d.Profession} Age: {d.Age}"));
    }

    public string SortedByOlderThan(int year, string separator = "\n")
    {
        return string.Join(separator, _recruitDefaultDwarfs.Dwarves
            .Where(d => d.Age > year)
            .OrderByDescending(d => d.Age)
            .Select(d => $"{d.Name} : {d.Profession} Age: {d.Age}"));
    }

    public string SortedByProfession(string separator = "\n")
    {
        return string.Join(separator,
            _recruitDefaultDwarfs.Dwarves
                // .Where(d => d.Profession == profession)
                .OrderByDescending(d => d.Profession)
                .Select(d => $"{d.Name} : {d.Profession} Level: {d.Level}"));
    }

    public double AverageLevel()
    {
        return _recruitDefaultDwarfs.Dwarves.Average(d => d.Level);
    }

    public int CountDwarfsByProfession(Profession profession)
    {
        return _recruitDefaultDwarfs.Dwarves.Count(d => d.Profession == profession);
    }

    public string FindOldestDwarf()
    {
        Console.WriteLine("Oldest Dwarf:");
        int oldestDwarf = _recruitDefaultDwarfs.Dwarves.Max(d => d.Age);
        var oldest = _recruitDefaultDwarfs.Dwarves
            .First(d => d.Age == oldestDwarf);
        return string.Format($"{oldest.Name} : {oldest.Profession} Level: {oldest.Level} Age: {oldest.Age}");
    }

    public string SortedByNames(string separator = "\n")
    {
        return string.Join(separator, _recruitDefaultDwarfs.Dwarves
            .OrderBy(d => d.Name)
            .Select(d => $"{d.Name} : {d.Profession} Name: {d.Level}"));
    }

    public string AllDwarfs(string separator = "\n")
    {
        return string.Join(separator,
            _recruitDefaultDwarfs.Dwarves
                .OrderBy(d => d.Profession)
                .Select(d => $"Name: {d.Name} Age: {d.Age} {d.Profession}")
        );
    }
}
namespace DwarfColony.Validation;

public class DwarfValidation
{
    private bool _nameValidation;
    private int _age;
    private readonly Random _random = new Random();
    private int maxAge = 180;
    private int minAge = 40;

    public string NameValidation()
    {
        string name = "";
        _nameValidation = false;
        while (!_nameValidation)
        {
            Console.Write("Enter dwarf name: ");
            name = Console.ReadLine()?.Trim() ?? "";
            if (name.Length < 3)
            {
                Console.WriteLine("Name must be at least 3 characters long.");
                continue;
            }

            char[] banned = { ' ', '?', '@', '#', '!' ,'1', '2', '3', '4', '5', '6', '7', '8', '9', '0' };
            if (name.Any(c => banned.Contains(c)))
            {
                Console.WriteLine("Name cannot contain special characters included numbers.");
                continue;
            }

            name = name.Length > 0 ? char.ToUpper(name[0]) + name[1..].ToLower() : name;
            _nameValidation = true;
        }
        
        return name;
    }

    public int GetRandomAge()
    {
        _age = _random.Next(minAge, maxAge);
        return _age;
    }
    
}

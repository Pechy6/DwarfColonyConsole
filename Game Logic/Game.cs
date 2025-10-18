using DwarfColony.Dwarfs_settup;
using DwarfColony.Validation;

namespace DwarfColony.Game_Logic;

public class Game
{
    private readonly DwarfValidation _dwarfValidation = new DwarfValidation();
    private RecruitDefaultDwarfs _recruitDefaultDwarfs = new RecruitDefaultDwarfs();
    private readonly DwarfsAnalyzer _dwarfAnalyzer;
    private bool _choiceMenuBool = false;
    private bool _exitGame = false;
    private int _level = 1;
    private bool professionBool = false;

    public Game()
    {
        _dwarfAnalyzer = new DwarfsAnalyzer(_recruitDefaultDwarfs);
    }


    public void Start()
    {
        TopText();
        BaseIntroduction();
        ChoiceMenu();
    }

    private void AddMoreUser()
    {
        while (true)
        {
            Console.WriteLine("Do you want to add more dwarfs? (y/n)");
            var input = Console.ReadKey().KeyChar;
            if (input == 'y')
            {
                ChooseProfession();
                break;
            }
            else if (input == 'n')
            {
                ChoiceMenu();
                professionBool = true;
                break;
            }
            else
            {
                Console.WriteLine("Please enter a valid option.");
                continue;
            }
        }
    }

    private void BaseIntroduction()
    {
        Console.WriteLine("We will show you all dwarfs in your base");
        Console.WriteLine("Press any key to continue..");
        Console.ReadKey();
        Console.Clear();

        TopText();
        Console.WriteLine("ALL DWARFS IN YOUR BASEMENT");
        Console.WriteLine(_dwarfAnalyzer.AllDwarfs());
        Console.WriteLine("Press any key to continue..");
        Console.ReadKey();
        Console.Clear();
    }

    private void TopText()
    {
        Console.WriteLine("Created by Hedgehog6 Studio");
        Console.WriteLine("----DWARFS COLONY-----");
    }

    private void ContinueText()
    {
        Console.WriteLine("Press any key to continue..");
        Console.ReadKey();
        Console.Clear();
    }

    private void ListOfDwarfs()
    {
        Console.WriteLine("List of all Dwarfs");
        Console.WriteLine(_dwarfAnalyzer.AllDwarfs());
    }

    private void ChooseProfession()
    {
        professionBool = false;
        Console.Clear();
        Console.WriteLine("---DWARFS PROFESSION---");
        Console.WriteLine("Choose a profession");
        Console.WriteLine("1. Miner\n2. Warrior\n3. Smith\n4. Builder\n5.Farmer\n6.Back to main menu");
        
        while (!professionBool)
        {
            int professionInput;
            while (!int.TryParse(Console.ReadLine(), out professionInput))
            {
                Console.WriteLine("Please enter a valid option.");
            }

            if (professionInput is > 6 or <= 0)
            {
                Console.WriteLine("Please enter a valid option.");
                continue;
            }

            if (professionInput == 6)
            {
                professionBool = true;
                Console.Clear();
                ChoiceMenu();
                break;
            }
            
            var (name, level, age) = GetDwarf();
            switch (professionInput)
            {
                case 1:
                    _recruitDefaultDwarfs.RecruitDwarfMiner(name, level, age);
                    Console.WriteLine("Dwarf added to base.");
                    AddMoreUser();
                    break;
                case 2:
                    _recruitDefaultDwarfs.RecruitDwarfWarrior(name, level, age);
                    Console.WriteLine("Dwarf added to base.");
                    AddMoreUser();
                    break;
                case 3:
                    _recruitDefaultDwarfs.RecruitDwarfSmith(name, level, age);
                    Console.WriteLine("Dwarf added to base.");
                    AddMoreUser();
                    break;
                case 4:
                    _recruitDefaultDwarfs.RecruitDwarfBuilder(name, level, age);
                    Console.WriteLine("Dwarf added to base.");
                    AddMoreUser();
                    break;
                case 5:
                    _recruitDefaultDwarfs.RecruitDwarfFarmer(name, level, age);
                    Console.WriteLine("Dwarf added to base.");
                    AddMoreUser();
                    break;
            }
        }
    }

    private (string name, int level, int age) GetDwarf()
    {
        var name = _dwarfValidation.NameValidation();
        var level = _level;
        var age = _dwarfValidation.GetRandomAge();
        return (name, level, age);
    }

    private void ExitGame()
    {
        Console.Clear();
        TopText();
        Console.WriteLine("Thank you for playing!");
    }

    private void ChoiceMenu()
    {
        TopText();


        while (!_choiceMenuBool)
        {
            Console.WriteLine("Choose an option:");
            Console.WriteLine(
                "1. Sort dwarfs by level\n2. Oldest dwarf\n3.Dwarfs older than 150 years" +
                "\n4. Average level of dwarfs\n5. Sort dwarfs by profession\n6.Count of dwarfs by profession" +
                "\n7. Sorted dwarfs by name\n8. Show all dwarfs in base\n9. Add dwarf to base\n10. Exit");

            int profession;
            while (!int.TryParse(Console.ReadLine(), out profession))
            {
                Console.WriteLine("Please enter a valid option.");
            }

            switch (profession)
            {
                case 1:
                    _choiceMenuBool = true;
                    Console.Clear();
                    TopText();
                    Console.WriteLine(_dwarfAnalyzer.SortByLevel());
                    break;
                case 2:
                    _choiceMenuBool = true;
                    Console.Clear();
                    TopText();
                    Console.WriteLine(_dwarfAnalyzer.FindOldestDwarf());
                    break;
                case 3:
                    _choiceMenuBool = true;
                    Console.Clear();
                    TopText();
                    Console.WriteLine(_dwarfAnalyzer.SortedByOlderThan(150));
                    break;
                case 4:
                    _choiceMenuBool = true;
                    Console.Clear();
                    TopText();
                    Console.WriteLine(_dwarfAnalyzer.AverageLevel());
                    break;
                case 5:
                    _choiceMenuBool = true;
                    Console.Clear();
                    TopText();
                    Console.WriteLine(_dwarfAnalyzer.SortedByProfession());
                    break;
                case 6:
                    _choiceMenuBool = true;
                    Console.Clear();
                    TopText();
                    Console.WriteLine("Miners:");
                    Console.WriteLine(_dwarfAnalyzer.CountDwarfsByProfession(Profession.Miner));
                    Console.WriteLine("Warriors:");
                    Console.WriteLine(_dwarfAnalyzer.CountDwarfsByProfession(Profession.Warrior));
                    Console.WriteLine("Smiths:");
                    Console.WriteLine(_dwarfAnalyzer.CountDwarfsByProfession(Profession.Smith));
                    Console.WriteLine("Builders:");
                    Console.WriteLine(_dwarfAnalyzer.CountDwarfsByProfession(Profession.Builder));
                    Console.WriteLine("Farmers:");
                    Console.WriteLine(_dwarfAnalyzer.CountDwarfsByProfession(Profession.Farmer));
                    break;
                case 7:
                    _choiceMenuBool = true;
                    Console.Clear();
                    TopText();
                    Console.WriteLine(_dwarfAnalyzer.SortByLevel());
                    break;
                case 8:
                    _choiceMenuBool = true;
                    Console.Clear();
                    TopText();
                    Console.WriteLine(_dwarfAnalyzer.AllDwarfs());
                    break;
                case 9:
                    _choiceMenuBool = true;
                    Console.Clear();
                    TopText();
                    ChooseProfession();
                    break;
                case 10:
                    ExitGame();
                    _choiceMenuBool = true;
                    _exitGame = true;
                    break;
                default:
                    _choiceMenuBool = false;
                    Console.WriteLine("Please enter a valid option.");
                    break;
            }

            if (!_exitGame)
            {
                ContinueText();
                _choiceMenuBool = false;
                ChoiceMenu();
            }
        }
    }
}
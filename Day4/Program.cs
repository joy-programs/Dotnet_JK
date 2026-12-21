namespace Dotnet_JK
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Warrior Opponent1 = new Warrior();            
            Mage Opponent2 = new Mage();

            Opponent2.Attack();
            Opponent1.Attack();
            Opponent2.Fly();
        }
    }

    public class Character
    {
        public virtual void Attack() { }
    }
    public interface IFlyable
    {
        public void Fly();
    }

    public class Warrior : Character
    {
        public override void Attack()
        {
            Console.WriteLine("Warrior is Attacking Joy!");
        }
    }

    public class Mage : Character, IFlyable
    {
        public override void Attack()
        {
            Console.WriteLine("Mage is Attacking Joy!");
        }
        public void Fly()
        {
             Console.WriteLine("Mage is Flying with Joy!");
        }
    }
}



// var cities = new List<string> {"Jaipur", "Delhi", "Mumbai"};
// Console.WriteLine($"Total Cities: {cities.Count}");

// foreach (string city in cities)
// {
//     Console.WriteLine($"- {city}");
// }
// cities.Add("Surat");
// cities.Remove("Delhi");




// var studentScores = new Dictionary<string, int>
// {
//     {"Aarav", 88},
//     {"Priya", 94}
// };

// foreach (var entry in studentScores)
// {
//     Console.WriteLine($"{entry.Key}: {entry.Value}");
// }
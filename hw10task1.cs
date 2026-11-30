


public class Program
{

    class Player
    {
        string Name = "";
        int Kills;
        int Gold;
        public event Action<string, int>? StatChanged;
        public void AddKill()
        {
            Kills += 1;
            StatChanged?.Invoke("Kills", Kills);
        }

        public void AddGold(int amount)
        {
            Gold += amount;
            StatChanged?.Invoke("Gold", Gold);
        }
    }

    class AchievementSystem
    {
        public List<string> Unlocked = new List<string>();
        public void Check(string stat, int value)
        {
            if (stat == "Kills" && value >= 1 && !Unlocked.Contains("Первая кровь"))
            {
                Unlocked.Add("Первая кровь");
                Console.WriteLine("Достижение разблокировано: Первая кровь");
            }

            if (stat == "Kills" && value >= 10 && !Unlocked.Contains("Охотник"))
            {
                Unlocked.Add("Охотник");
                Console.WriteLine("Достижение разблокировано: Охотник");
            }

            if (stat == "Gold" && value >= 100 && !Unlocked.Contains("Богач"))
            {
                Unlocked.Add("Богачь");
                Console.WriteLine("Достижение разблокировано: Богач");
            }
        }
    }
    public static void Main()
    {
        Player player = new Player();

        AchievementSystem achievements = new AchievementSystem();

        player.StatChanged += achievements.Check;
        player.AddKill();
        for (int i = 0; i < 9; i++)
        {
            player.AddKill();
        }
        player.AddGold(150);

        foreach (string el in achievements.Unlocked)
        {
            Console.WriteLine(el);
        }
    }
}

// Достижение разблокировано: Первая кровь
// Достижение разблокировано: Охотник
// Достижение разблокировано: Богач
// Первая кровь
// Охотник
// Богачь

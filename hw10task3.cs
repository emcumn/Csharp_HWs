
class Program
{
    public class EventBus
    {
        private Dictionary<string, Action<string>?> events =
        new Dictionary<string, Action<string>?>();


        public void Subscribe(string eventName, Action<string> handler)
        {
            if (!events.ContainsKey(eventName))
            {
                events[eventName] = null;
            }

            events[eventName] += handler;
        }

        public void Unsubscribe(string eventName, Action<string> handler)
        {
            if (events.ContainsKey(eventName))
            {
                events[eventName] -= handler;
            }
        }

        public void Publish(string eventName, string data)
        {
            if (events.ContainsKey(eventName))
            {
                events[eventName]?.Invoke(data);
            }
        }
    }

    static void LogSystem(string msg)
    {
        Console.WriteLine($"[Лог] {msg}");
    }
    static void UISystem(string msg)
    {
        Console.WriteLine($"[Интерфейс] {msg}");
    }
    static void SoundSystem(string msg)
    {
        Console.WriteLine($"[Звук] {msg}");
    }


    public static void Main()
    {
        EventBus bus = new EventBus();

        bus.Subscribe("EnemyKilled", LogSystem);
        bus.Subscribe("EnemyKilled", UISystem);

        bus.Subscribe("ItemPicked", LogSystem);
        bus.Subscribe("ItemPicked", SoundSystem);

        bus.Publish("EnemyKilled", "Гоблин повержен");
        bus.Publish("ItemPicked", "Поднят зелье здоровья");

        bus.Unsubscribe("EnemyKilled", LogSystem);
        bus.Publish("EnemyKilled", "Скелет повержен");

    }
}

// [Лог] Гоблин повержен
// [Интерфейс] Гоблин повержен
// [Лог] Поднят зелье здоровья
// [Звук] Поднят зелье здоровья
// [Интерфейс] Скелет повержен
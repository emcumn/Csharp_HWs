
public interface IEntityVisitor
{
    void Visit(Chest chest);
    void Visit(Trap trap);
    void Visit(Campfire campfire);
}

public interface IEntity : IEntityVisitor
{
    string Name { get; }
    int HP { get; }
    void InteractWith(IEnvironmentObject obj);
}

public interface IEnvironmentObject
{
    void Accept(IEntity entity);
}

////
///



public abstract class Entity : IEntity
{
    public string Name { get; }
    public int HP { get; private set; }

    protected Entity(string name, int hp)
    {
        Name = name;
        HP = hp;
    }

    public void InteractWith(IEnvironmentObject obj)
    {
        obj.Accept(this);
    }

    protected void TriggerTrap(Trap trap)
    {
        if (!trap.IsArmed)
        {
            Console.WriteLine($"{Name} проходит мимо обезвреженной ловушки.");
            return;
        }

        HP = Math.Max(0, HP - trap.Damage);
        Console.WriteLine($"{Name} попадает в ловушку. Осталось {HP} HP.");
    }

    public abstract void Visit(Chest chest);
    public abstract void Visit(Trap trap);
    public abstract void Visit(Campfire campfire);
}

public class Player : Entity
{
    public int Gold { get; private set; }

    public Player(string name) : base(name, 100) { }

    public override void Visit(Chest chest)
    {
        int amount = chest.TakeGold();
        Gold += amount;
        Console.WriteLine($"{Name} забирает из сундука {amount} золота. Всего: {Gold}.");
    }

    public override void Visit(Trap trap)
    {
        if (trap.IsArmed)
        {
            trap.Disarm();
            Console.WriteLine($"{Name} обезвреживает ловушку.");
        }
        else
        {
            Console.WriteLine($"{Name} видит, что ловушка уже обезврежена.");
        }
    }

    public override void Visit(Campfire campfire)
    {
        campfire.Light();
        Console.WriteLine($"{Name} разжигает костёр.");
    }
}

public class Enemy : Entity
{
    public Enemy(string name) : base(name, 80) { }

    public override void Visit(Chest chest)
    {
        Console.WriteLine($"{Name} ударяет по сундуку и уходит без золота.");
    }

    public override void Visit(Trap trap)
    {
        TriggerTrap(trap);
    }

    public override void Visit(Campfire campfire)
    {
        if (campfire.IsLit)
        {
            campfire.Extinguish();
            Console.WriteLine($"{Name} тушит костёр.");
        }
        else
        {
            Console.WriteLine($"{Name} проходит мимо потухшего костра.");
        }
    }
}

public class Ally : Entity
{
    public Ally(string name) : base(name, 90) { }

    public override void Visit(Chest chest)
    {
        Console.WriteLine($"{Name} оставляет сундук игроку.");
    }

    public override void Visit(Trap trap)
    {
        TriggerTrap(trap);
    }

    public override void Visit(Campfire campfire)
    {
        if (campfire.IsLit)
            Console.WriteLine($"{Name} греется у костра.");
        else
            Console.WriteLine($"{Name} осматривает холодное кострище.");
    }
}

/// <summary>
/// /
/// </summary>
public class Chest : IEnvironmentObject
{
    public int Gold { get; private set; } = 67;

    public int TakeGold()
    {
        int amount = Gold;
        Gold = 0;
        return amount;
    }

    public void Accept(IEntity entity)
    {
        entity.Visit(this);
    }
}

public class Trap : IEnvironmentObject
{
    public int Damage { get; } = 15;
    public bool IsArmed { get; private set; } = true;

    public void Disarm()
    {
        IsArmed = false;
    }

    public void Accept(IEntity entity)
    {
        entity.Visit(this);
    }
}

public class Campfire : IEnvironmentObject
{
    public bool IsLit { get; private set; }

    public void Extinguish()
    {
        IsLit = false;
    }

    public void Light()
    {
        IsLit = true;
    }
    public void Accept(IEntity entity)
    {
        entity.Visit(this);
    }
}

/////
///


public class Program
{
    public static void Main()
    {
        List<IEntity> entities = new List<IEntity>
        {
            new Ally("Лекарь"),
            new Player("Djeison"),
            new Enemy("Гоблин")
        };

        List<IEnvironmentObject> objects = new List<IEnvironmentObject>
        {
            new Chest(),
            new Trap(),
            new Campfire()
        };

        foreach (IEntity entity in entities)
        {
            Console.WriteLine($"\n{entity.Name} подходит к объектам:");

            foreach (IEnvironmentObject obj in objects)
            {
                entity.InteractWith(obj);
            }
        }
    }
}
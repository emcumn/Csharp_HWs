public interface IStatusEffect
{
    public string Name { get; }
    public int Remainingmoves { get; }
    public bool CanStack { get; }

    void Apply(Character target);
    bool Tick();
    void Reapply(int duration);

}

public abstract class StatusEffect : IStatusEffect {
    public abstract string Name { get; }
    public int Remainingmoves { get; private set; }
    public abstract bool CanStack { get; }
    

    protected StatusEffect(int duration)
    {
        Remainingmoves = duration;
    }
    public abstract void Apply(Character target);
    public bool Tick() {
        Remainingmoves--;
        return Remainingmoves == 0;
    }

    public void Reapply(int duration)
    {
        if (CanStack) Remainingmoves += duration;
        else Remainingmoves = duration;
    }
}

/// <summary>
/// /////////////////////////////
/// </summary>
/// 
public class PoisonEffect : StatusEffect {
    public override string Name => "Poison";
    public override bool CanStack => true;

    public PoisonEffect() : base(3) { }

    public override void Apply(Character target)
    {
        target.TakeDamage(5);
    }
}
public class BurnEffect : StatusEffect {
    public override string Name => "Burn";
    public override bool CanStack => false;

    public BurnEffect() : base(2) { }

    public override void Apply(Character target)
    {
        int damage = Math.Max(0, 10 - target.Armor);
        target.TakeDamage(damage);
    }
}
public class RegenerationEffect : StatusEffect {
    public override string Name => "Regeneration";
    public override bool CanStack => false;

    public RegenerationEffect() : base(4) { }

    public override void Apply(Character target)
    {
        target.Heal(2);
    }
}
public class FreezeEffect : StatusEffect {
    public override string Name => "Poison";
    public override bool CanStack => false;

    public FreezeEffect() : base(1) { }

    public override void Apply(Character target)
    {
        target.ActBlock();
    }  
}


/// <summary>
/// ///////////////////////////////////
/// </summary>
/// 

public class Character
{
    public string Name { get; }
    public int HP { get; private set; }
    public int MaxHP { get; }
    public int Armor { get; }

    public bool CanAct { get; private set; } = true;

    private readonly List<IStatusEffect> _effects = new List<IStatusEffect>();

    public Character(string name, int maxHP, int armor)
    {
        Name = name;
        HP = maxHP;
        MaxHP = maxHP;
        Armor = armor;
    }

    public void TakeDamage(int amount)
    {
        if (HP - amount < 0) HP = 0;
        else HP -= amount;
    }
    public void Heal(int amount)
    {
        if (HP + amount > MaxHP) HP = MaxHP;
        else HP += amount;
    }

    public void ActBlock()
    {
        CanAct = false;
    }

    public void ApplyEffect(IStatusEffect effect)
    {
        foreach (IStatusEffect ActiveEffect in _effects)
        {
            if (ActiveEffect.GetType() == effect.GetType())
            {
                ActiveEffect.Reapply(effect.Remainingmoves);
                return;
            }
        }
        _effects.Add(effect);
    }

    public void ProcessTurn()
    {
        CanAct = true;

        foreach (IStatusEffect effect in _effects)
        {
            effect.Apply(this);
            effect.Tick();
        }
        _effects.RemoveAll(effect => effect.Remainingmoves == 0);

    }

}


public class Program
{
    public static void Main()
    {
        Character hero = new Character("Djeison", 100, 4);

        hero.ApplyEffect(new PoisonEffect());
        hero.ApplyEffect(new BurnEffect());
        hero.ApplyEffect(new RegenerationEffect());
        hero.ApplyEffect(new FreezeEffect());

        for (int turn = 1; turn < 10; turn++)
        {
            Console.WriteLine($"\nХод {turn}");

            if (turn == 3)
            {
                Console.WriteLine("Повторно накладываем яд и горение.");
                hero.ApplyEffect(new PoisonEffect());
                hero.ApplyEffect(new BurnEffect());
            }

            hero.ProcessTurn();

            if (hero.CanAct)
                Console.WriteLine($"{hero.Name} {hero.HP} ход");

            else
                Console.WriteLine($"{hero.Name} ХП = {hero.HP}заморожен и пропускает ход.");

        }
    }
}



class Program
{
    public class DamageProcessor
    {
        private List<Func<float, float>> modifiers = new List<Func<float, float>>();

        public void AddModifier(Func<float, float> modifier)
        {
            modifiers.Add(modifier);
        }

        public void RemoveLastModifier()
        {
            modifiers.RemoveAt(modifiers.Count - 1);
        }

        public float Process(float baseDamage)
        {
            float damage = baseDamage;

            foreach (Func<float, float> mod in modifiers)
            {
                damage = mod(damage);
            }

            return damage;
        }
    }


    public static void Main()
    {
        DamageProcessor processor = new DamageProcessor();

        processor.AddModifier(dmg => dmg * 2.0f);
        processor.AddModifier(dmg => dmg - 10.0f);
        processor.AddModifier(dmg => Math.Max(1.0f, dmg * 0.5f));

        float result = processor.Process(30f);
        Console.WriteLine($"result урон =  {result}");

        processor.RemoveLastModifier();
        result = processor.Process(30f);
        Console.WriteLine($"result урон no fire =  {result}");
    }
}

// result урон =  25
// result урон no fire =  50


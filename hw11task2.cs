public static class Program
{

    public interface IPoolable
    {
        bool IsActive { get; }
        void Activate();
        void Deactivate();
        void Reset();
    }


    public class ObjectPool<T> where T : class, IPoolable, new()
    {
        private T[] _objects;
        private int _poolSize;

        public ObjectPool(int size)
        {
            if (size < 1) throw new ArgumentException("public ObjectPool(int size)");

            _poolSize = size;
            _objects = new T[_poolSize];

            for (int i = 0; i < _poolSize; i++)
            {
                _objects[i] = new T();
                _objects[i].Deactivate();
            }
        }

        public T? Get()
        {
            for (int i = 0; i < _poolSize; i++)
            {
                if (_objects[i].IsActive == false)
                {
                    _objects[i].Reset();
                    _objects[i].Activate();
                    return _objects[i];
                }
            }
            return null;
        }

        public void Return(T obj)
        {
            for (int i = 0; i < _poolSize; i++)
            {
                if (object.ReferenceEquals(_objects[i], obj))
                {
                    _objects[i].Deactivate();
                    return;
                }
            }

            throw new ArgumentException("public void Return(T obj)");
        }

        public int ActiveCount
        {
            get
            {
                int cnt = 0;
                for (int i = 0; i < _poolSize; i++)
                {
                    if (_objects[i].IsActive) cnt++;
                }
                return cnt;
            }
        }

        public int AvailableCount
        {
            get
            { return _poolSize - ActiveCount; }
        }

        public void ReturnAll()
        {
            for (int i = 0; i < _poolSize; i++) _objects[i].Deactivate();
        }




    }



    public class Bullet : IPoolable
    {
        public bool IsActive { get; private set; }
        public float X;
        public float Y;
        public float Damage;

        public void Activate()
        {
            IsActive = true;
        }
        public void Deactivate()
        {
            IsActive = false;
        }

        public void Reset()
        {
            X = 0;
            Y = 0;
            Damage = 0;
        }

        public void Setup(float x, float y, float damage)
        {
            X = x;
            Y = y;
            Damage = damage;
        }
        public override string ToString()
        {
            return $"Bullet({X}, {Y}) dmg={Damage} [active={IsActive}]";
        }
    }

    public class ParticleEffect : IPoolable
    {
        public bool IsActive { get; private set; }
        public string EffectName = "";
        public float Duration;
        public float TimeAlive;

        public void Activate()
        {
            IsActive = true;
        }
        public void Deactivate()
        {
            IsActive = false;
        }

        public void Reset()
        {
            EffectName = "";
            Duration = 0;
            TimeAlive = 0;
        }

        public void Setup(string name, float duration)
        {
            EffectName = name;
            Duration = duration;
        }
        public override string ToString()
        {
            return $"Particle '{EffectName}' dur={Duration} alive={TimeAlive} [active={IsActive}]";
        }
    }


    public static void Main()
    {
        // Создаём пул на 3 пули
        ObjectPool<Bullet> bulletPool = new ObjectPool<Bullet>(3);
        Console.WriteLine(bulletPool.AvailableCount);  // 3
        Console.WriteLine(bulletPool.ActiveCount);
        // 0
        // Берём пулю из пула
        Bullet? b1 = bulletPool.Get();
        b1?.Setup(10, 20, 25);
        Console.WriteLine(b1);
        //[active=True]
        Console.WriteLine(bulletPool.AvailableCount);  // 2
        // Bullet(10, 20) dmg=25 
        // Берём ещё две
        Bullet? b2 = bulletPool.Get();
        b2?.Setup(30, 40, 15);
        Bullet? b3 = bulletPool.Get();
        b3?.Setup(50, 60, 30);
        Console.WriteLine(bulletPool.AvailableCount);  // 0
        // Пул исчерпан
        Bullet? b4 = bulletPool.Get();
        Console.WriteLine(b4 == null);
        // Возвращаем одну пулю
        bulletPool.Return(b1);
        Console.WriteLine(bulletPool.AvailableCount);  // 1
        Console.WriteLine(b1.IsActive);
        //[active=True]
        // True
        // False
        // Снова берём - получим тот же объект, но сброшенный
        Bullet? reused = bulletPool.Get();
        Console.WriteLine(reused?.Damage);
        // 0 (Reset сбросил)
        reused?.Setup(70, 80, 50);
        Console.WriteLine(reused);
        // Bullet(70, 80) dmg=50 
        // Возвращаем всё
        bulletPool.ReturnAll();
        Console.WriteLine(bulletPool.AvailableCount);  // 3 
        // Пул частиц
        ObjectPool<ParticleEffect> particles = new ObjectPool<ParticleEffect>(5);
        ParticleEffect? p = particles.Get();
        p?.Setup("Explosion", 2.5f);
        Console.WriteLine(p);  // Particle 'Explosion' dur=2.5 alive=0 [active=True]
    }
}




// 3
// 0
// Bullet(10, 20) dmg=25 [active=True]
// 2
// 0
// True
// 1
// False
// 0
// Bullet(70, 80) dmg=50 [active=True]
// 3
// Particle 'Explosion' dur=2.5 alive=0 [active=True]
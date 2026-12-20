using UnityEngine;

namespace LastLantern.Events
{
    /// <summary>Bir düşman sahneye girdi. Transform yalnızca konum okumak içindir.</summary>
    public readonly struct EnemySpawned
    {
        public readonly int Id;
        public readonly Transform Transform;

        public EnemySpawned(int id, Transform transform)
        {
            Id = id;
            Transform = transform;
        }
    }

    /// <summary>Bir düşman sahneden çıktı (öldü, kaçtı ya da oda atlandı).</summary>
    public readonly struct EnemyRemoved
    {
        public readonly int Id;

        public EnemyRemoved(int id)
        {
            Id = id;
        }
    }

    /// <summary>Bir düşmana hasar ve isteğe bağlı sersemletme uygulanmak isteniyor.</summary>
    public readonly struct EnemyDamageRequested
    {
        public readonly int Id;
        public readonly float Amount;
        public readonly float StunSeconds;

        public EnemyDamageRequested(int id, float amount, float stunSeconds)
        {
            Id = id;
            Amount = amount;
            StunSeconds = stunSeconds;
        }
    }

    /// <summary>Bir düşman hasar aldı.</summary>
    public readonly struct EnemyDamaged
    {
        public readonly int Id;
        public readonly float Amount;

        public EnemyDamaged(int id, float amount)
        {
            Id = id;
            Amount = amount;
        }
    }

    /// <summary>Bir düşman öldü ve Kıvılcım düşürdü.</summary>
    public readonly struct EnemyKilled
    {
        public readonly int Id;
        public readonly int Sparks;

        public EnemyKilled(int id, int sparks)
        {
            Id = id;
            Sparks = sparks;
        }
    }

    /// <summary>Bir düşman kahramana vurdu; HeroDefense isabet edip etmediğine karar verir.</summary>
    public readonly struct HeroAttacked
    {
        public readonly int SourceId;
        public readonly float Damage;

        public HeroAttacked(int sourceId, float damage)
        {
            SourceId = sourceId;
            Damage = damage;
        }
    }

    /// <summary>Bir düşman vuruşu kahramana isabet etti.</summary>
    public readonly struct HeroHitLanded
    {
        public readonly int SourceId;
        public readonly float Damage;

        public HeroHitLanded(int sourceId, float damage)
        {
            SourceId = sourceId;
            Damage = damage;
        }
    }

    /// <summary>Oyuncu ekrana dokundu.</summary>
    public readonly struct FlareRequested
    {
    }

    /// <summary>Fener Parlaması ateşlendi.</summary>
    public readonly struct FlareFired
    {
    }

    /// <summary>Oyuncu yana kaydırdı. Direction: -1 sol, +1 sağ.</summary>
    public readonly struct DodgeRequested
    {
        public readonly int Direction;

        public DodgeRequested(int direction)
        {
            Direction = direction;
        }
    }

    /// <summary>Kaçınma başladı; Duration boyunca kahraman hasar almaz.</summary>
    public readonly struct DodgeStarted
    {
        public readonly int Direction;
        public readonly float Duration;

        public DodgeStarted(int direction, float duration)
        {
            Direction = direction;
            Duration = duration;
        }
    }

    /// <summary>Parlama ve kaçınma bekleme süreleri.</summary>
    public readonly struct CooldownsChanged
    {
        public readonly float FlareRemaining;
        public readonly float FlareTotal;
        public readonly float DodgeRemaining;
        public readonly float DodgeTotal;

        public CooldownsChanged(float flareRemaining, float flareTotal, float dodgeRemaining, float dodgeTotal)
        {
            FlareRemaining = flareRemaining;
            FlareTotal = flareTotal;
            DodgeRemaining = dodgeRemaining;
            DodgeTotal = dodgeTotal;
        }
    }
}

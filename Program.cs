using System;

namespace BoringRPG
{
  internal abstract class Archetype
  {
    private static readonly Random random = new Random();

    public string Name { get; private set; }
    public int Hp { get; protected set; }
    public int MaxHp { get; private set; }
    public int Mp { get; protected set; }
    public int MaxMp { get; private set; }
    public int Ammo { get; protected set; }
    public int MaxAmmo { get; private set; }
    public int Damage { get; private set; }
    public double CritChance { get; private set; }
    public bool LastHitWasCrit { get; protected set; }

    protected static Random Rng => random;

    protected Archetype(string name, int baseHp, int baseMp, int baseAmmo,
                       int baseDamage, double baseCritChance)
    {
      Name = name;
      MaxHp = baseHp;
      Hp = baseHp;
      MaxMp = baseMp;
      Mp = baseMp;
      MaxAmmo = baseAmmo;
      Ammo = baseAmmo;
      Damage = baseDamage;
      CritChance = baseCritChance;
      LastHitWasCrit = false;
    }

    // Публичный метод для получения урона
    public void TakeDamage(int damage)
    {
      Hp -= damage;
    }

    public abstract void Hit(Archetype target);
    public abstract string GetInfo();
  }

  internal class DummyClass : Archetype
  {
    public DummyClass(string name) : base(name, 100, 50, 10, 20, 0.15)
    {
    }

    public static DummyClass operator +(DummyClass dummy, int hpIncrease)
    {
      dummy.Hp += hpIncrease;
      return dummy;
    }

    public static DummyClass operator -(DummyClass dummy, int hpDecrease)
    {
      dummy.Hp -= hpDecrease;
      return dummy;
    }

    public override void Hit(Archetype target)
    {
      LastHitWasCrit = Rng.NextDouble() < CritChance;
      int damage = Damage;

      if (LastHitWasCrit)
      {
        damage *= 2;
      }

      target.TakeDamage(damage);
    }

    public override string GetInfo()
    {
      return $"Тестовый герой {Name}: ❤️ {Hp}/{MaxHp} 🧙 {Mp}/{MaxMp} " +
             $"🏹 {Ammo}/{MaxAmmo} ⚔️ {Damage} 🎯 {CritChance * 100:F0}%";
    }
  }

  internal class Warrior : Archetype
  {
    private int HpCost;
    private int BonusDamage;
    private int MinHpForAttack;

    public Warrior(string name) : base(
        name: name,
        baseHp: 120,
        baseMp: 20,
        baseAmmo: 0,
        baseDamage: 25,
        baseCritChance: 0.10
    )
    {
      HpCost = 5;
      BonusDamage = 5;
      MinHpForAttack = 5;
    }

    public static Warrior operator +(Warrior warrior, int hpIncrease)
    {
      warrior.Hp += hpIncrease;
      return warrior;
    }

    public static Warrior operator -(Warrior warrior, int hpDecrease)
    {
      warrior.Hp -= hpDecrease;
      return warrior;
    }

    public override void Hit(Archetype target)
    {
      LastHitWasCrit = Rng.NextDouble() < CritChance;
      int finalDamage;

      if (Hp <= MinHpForAttack)
      {
        finalDamage = 0;
      }
      else
      {
        Hp -= HpCost;
        finalDamage = Damage + BonusDamage;
      }

      if (LastHitWasCrit)
      {
        finalDamage *= 2;
      }

      target.TakeDamage(finalDamage);
    }

    public override string GetInfo()
    {
      return $"Воин {Name}: ❤️ {Hp}/{MaxHp} 🧙 {Mp}/{MaxMp} " +
             $"🏹 {Ammo}/{MaxAmmo} ⚔️ {Damage} 🎯 {CritChance * 100:F0}%";
    }
  }

  internal class Mage : Archetype
  {
    private int MpCost;
    private int MinMpForAttack;

    public Mage(string name) : base(
        name: name,
        baseHp: 60,
        baseMp: 100,
        baseAmmo: 0,
        baseDamage: 35,
        baseCritChance: 0.05
    )
    {
      MpCost = 10;
      MinMpForAttack = 10;
    }

    public static Mage operator +(Mage mage, int hpIncrease)
    {
      mage.Hp += hpIncrease;
      return mage;
    }

    public static Mage operator -(Mage mage, int hpDecrease)
    {
      mage.Hp -= hpDecrease;
      return mage;
    }

    public override void Hit(Archetype target)
    {
      LastHitWasCrit = Rng.NextDouble() < CritChance;
      int finalDamage;

      if (Mp >= MinMpForAttack)
      {
        Mp -= MpCost;
        finalDamage = Damage;
      }
      else
      {
        finalDamage = 0;
      }

      if (LastHitWasCrit)
      {
        finalDamage *= 2;
      }

      target.TakeDamage(finalDamage);
    }

    public override string GetInfo()
    {
      return $"Маг {Name}: ❤️ {Hp}/{MaxHp} 🧙 {Mp}/{MaxMp} " +
             $"🏹 {Ammo}/{MaxAmmo} ⚔️ {Damage} 🎯 {CritChance * 100:F0}%";
    }
  }

  internal class Archer : Archetype
  {
    private int AmmoCost;
    private int MinAmmoForAttack;

    public Archer(string name) : base(
        name: name,
        baseHp: 80,
        baseMp: 30,
        baseAmmo: 20,
        baseDamage: 20,
        baseCritChance: 0.25
    )
    {
      AmmoCost = 1;
      MinAmmoForAttack = 0;
    }

    public static Archer operator +(Archer archer, int hpIncrease)
    {
      archer.Hp += hpIncrease;
      return archer;
    }

    public static Archer operator -(Archer archer, int hpDecrease)
    {
      archer.Hp -= hpDecrease;
      return archer;
    }

    public override void Hit(Archetype target)
    {
      LastHitWasCrit = Rng.NextDouble() < CritChance;
      int finalDamage;

      if (Ammo > MinAmmoForAttack)
      {
        Ammo -= AmmoCost;
        finalDamage = Damage;
      }
      else
      {
        finalDamage = 0;
      }

      if (LastHitWasCrit)
      {
        finalDamage *= 2;
      }

      target.TakeDamage(finalDamage);
    }

    public override string GetInfo()
    {
      return $"Лучник {Name}: ❤️ {Hp}/{MaxHp} 🧙 {Mp}/{MaxMp} " +
             $"🏹 {Ammo}/{MaxAmmo} ⚔️ {Damage} 🎯 {CritChance * 100:F0}%";
    }
  }

  internal class Paladin : Archetype
  {
    private int MpCostForBonus;
    private int BonusDamage;

    public Paladin(string name) : base(
        name: name,
        baseHp: 100,
        baseMp: 40,
        baseAmmo: 0,
        baseDamage: 20,
        baseCritChance: 0.10
    )
    {
      MpCostForBonus = 10;
      BonusDamage = 5;
    }

    public static Paladin operator +(Paladin paladin, int hpIncrease)
    {
      paladin.Hp += hpIncrease;
      return paladin;
    }

    public static Paladin operator -(Paladin paladin, int hpDecrease)
    {
      paladin.Hp -= hpDecrease;
      return paladin;
    }

    public override void Hit(Archetype target)
    {
      LastHitWasCrit = Rng.NextDouble() < CritChance;
      int finalDamage;

      if (Mp >= MpCostForBonus)
      {
        Mp -= MpCostForBonus;
        finalDamage = Damage + BonusDamage;
      }
      else
      {
        finalDamage = Damage;
      }

      if (LastHitWasCrit)
      {
        finalDamage *= 2;
      }

      target.TakeDamage(finalDamage);
    }

    public override string GetInfo()
    {
      return $"Паладин {Name}: ❤️ {Hp}/{MaxHp} 🧙 {Mp}/{MaxMp} " +
             $"🏹 {Ammo}/{MaxAmmo} ⚔️ {Damage} 🎯 {CritChance * 100:F0}%";
    }
  }

  internal class Rogue : Archetype
  {
    private int AmmoCost;
    private int DamageDivider;
    private int MinAmmoForFullDamage;

    public Rogue(string name) : base(
        name: name,
        baseHp: 70,
        baseMp: 20,
        baseAmmo: 10,
        baseDamage: 30,
        baseCritChance: 0.30
    )
    {
      AmmoCost = 1;
      DamageDivider = 2;
      MinAmmoForFullDamage = 0;
    }

    public static Rogue operator +(Rogue rogue, int hpIncrease)
    {
      rogue.Hp += hpIncrease;
      return rogue;
    }

    public static Rogue operator -(Rogue rogue, int hpDecrease)
    {
      rogue.Hp -= hpDecrease;
      return rogue;
    }

    public override void Hit(Archetype target)
    {
      LastHitWasCrit = Rng.NextDouble() < CritChance;
      int finalDamage;

      if (Ammo > MinAmmoForFullDamage)
      {
        Ammo -= AmmoCost;
        finalDamage = Damage;
      }
      else
      {
        finalDamage = Damage / DamageDivider;
      }

      if (LastHitWasCrit)
      {
        finalDamage *= 2;
      }

      target.TakeDamage(finalDamage);
    }

    public override string GetInfo()
    {
      return $"Разбойник {Name}: ❤️ {Hp}/{MaxHp} 🧙 {Mp}/{MaxMp} " +
             $"🏹 {Ammo}/{MaxAmmo} ⚔️ {Damage} 🎯 {CritChance * 100:F0}%";
    }
  }

  internal class Cleric : Archetype
  {
    private int MpCost;
    private int HpRestoreAmount;

    public Cleric(string name) : base(
        name: name,
        baseHp: 75,
        baseMp: 80,
        baseAmmo: 0,
        baseDamage: 15,
        baseCritChance: 0.05
    )
    {
      MpCost = 10;
      HpRestoreAmount = 10;
    }

    public static Cleric operator +(Cleric cleric, int hpIncrease)
    {
      cleric.Hp += hpIncrease;
      return cleric;
    }

    public static Cleric operator -(Cleric cleric, int hpDecrease)
    {
      cleric.Hp -= hpDecrease;
      return cleric;
    }

    public override void Hit(Archetype target)
    {
      LastHitWasCrit = Rng.NextDouble() < CritChance;
      int targetHpBeforeHit = target.Hp;

      if (Mp >= MpCost)
      {
        Mp -= MpCost;
        int finalDamage = Damage;

        if (LastHitWasCrit)
        {
          finalDamage *= 2;
        }

        target.TakeDamage(finalDamage);

        if (target.Hp <= 0 && targetHpBeforeHit > 0)
        {
          Hp += HpRestoreAmount;
        }
      }
      else
      {
        target.TakeDamage(0);
      }
    }

    public override string GetInfo()
    {
      return $"Клерик {Name}: ❤️ {Hp}/{MaxHp} 🧙 {Mp}/{MaxMp} " +
             $"🏹 {Ammo}/{MaxAmmo} ⚔️ {Damage} 🎯 {CritChance * 100:F0}%";
    }
  }

  internal class Program
  {
    private int HpIncreaseAmount;
    private int HpDecreaseAmount;

    static void Main(string[] args)
    {
      Program program = new Program();
      program.HpIncreaseAmount = 10;
      program.HpDecreaseAmount = 15;

      Warrior lancelot = new Warrior("Ланселот Ловкий");
      DummyClass artur = new DummyClass("Артур Пендрагон");

      Console.WriteLine($"НАЧАЛО БИТВЫ. Исходное состояние: \n" +
                        $"==================\n" +
                        $"{lancelot.GetInfo()}\n" +
                        $"{artur.GetInfo()}\n");

      Console.WriteLine($"{lancelot.Name} атакует {artur.Name}!");

      int beforeHp = artur.Hp;
      lancelot.Hit(artur);
      int damage = beforeHp - artur.Hp;

      string critText = lancelot.LastHitWasCrit ? " - КРИТИЧЕСКИЙ УДАР!" : "";

      Console.WriteLine($"Нанесено {damage} урона{critText}\n");

      Console.WriteLine("ИТОГОВОЕ СОСТОЯНИЕ:");
      Console.WriteLine("======================");
      Console.WriteLine(lancelot.GetInfo());
      Console.WriteLine(artur.GetInfo());

      Console.WriteLine("\nДемонстрация работы операторов + и -:");
      Console.WriteLine($"Текущее HP воина: {lancelot.Hp}");

      lancelot = lancelot + program.HpIncreaseAmount;
      Console.WriteLine($"После +{program.HpIncreaseAmount}: {lancelot.Hp}");

      lancelot = lancelot - program.HpDecreaseAmount;
      Console.WriteLine($"После -{program.HpDecreaseAmount}: {lancelot.Hp}");

      Console.WriteLine("\n--- Демонстрация других классов ---");

      Mage merlin = new Mage("Мерлин");
      Archer robin = new Archer("Робин Гуд");
      Paladin arthur = new Paladin("Король Артур");

      Console.WriteLine(merlin.GetInfo());
      Console.WriteLine(robin.GetInfo());
      Console.WriteLine(arthur.GetInfo());

      Console.ReadKey();
    }
  }
}
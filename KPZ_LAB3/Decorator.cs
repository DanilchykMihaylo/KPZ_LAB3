using System;

abstract class Hero
{
    public abstract string GetInfo();
    public abstract int GetPower();
}

class Warrior : Hero
{
    public override string GetInfo()
    {
        return "Warrior";
    }

    public override int GetPower()
    {
        return 50;
    }
}

class Mage : Hero
{
    public override string GetInfo()
    {
        return "Mage";
    }

    public override int GetPower()
    {
        return 30;
    }
}

class Palladin : Hero
{
    public override string GetInfo()
    {
        return "Palladin";
    }

    public override int GetPower()
    {
        return 40;
    }
}

abstract class InventoryDecorator : Hero
{
    protected Hero hero;

    public InventoryDecorator(Hero hero)
    {
        this.hero = hero;
    }
}

class Sword : InventoryDecorator
{
    public Sword(Hero hero) : base(hero) { }

    public override string GetInfo()
    {
        return hero.GetInfo() + " + Sword";
    }

    public override int GetPower()
    {
        return hero.GetPower() + 20;
    }
}

class Armor : InventoryDecorator
{
    public Armor(Hero hero) : base(hero) { }

    public override string GetInfo()
    {
        return hero.GetInfo() + " + Armor";
    }

    public override int GetPower()
    {
        return hero.GetPower() + 15;
    }
}

class Ring : InventoryDecorator
{
    public Ring(Hero hero) : base(hero) { }

    public override string GetInfo()
    {
        return hero.GetInfo() + " + Ring";
    }

    public override int GetPower()
    {
        return hero.GetPower() + 10;
    }
}

class Decorator
{
    static void Main()
    {
        Hero warrior = new Warrior();
        warrior = new Sword(warrior);
        warrior = new Armor(warrior);

        Console.WriteLine(warrior.GetInfo());
        Console.WriteLine("Power: " + warrior.GetPower());

        Console.WriteLine();

        Hero mage = new Mage();
        mage = new Ring(mage);
        mage = new Sword(mage);

        Console.WriteLine(mage.GetInfo());
        Console.WriteLine("Power: " + mage.GetPower());

        Console.WriteLine();
        Hero palladin = new Palladin();
        palladin = new Armor(palladin);
        palladin = new Ring(palladin);
        palladin = new Sword(palladin);

        Console.WriteLine(palladin.GetInfo());
        Console.WriteLine("Power: " + palladin.GetPower());
    }
}
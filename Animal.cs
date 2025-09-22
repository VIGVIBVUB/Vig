using UnityEngine;

public enum Food
{
    Vegetable,
    Meat,
    Grain
}

public abstract class Animal : MonoBehaviour
{
    public string Name = "Animal";
    public int Hunger = 50;
    public int Happiness = 50;

    public abstract void MakeSound();
    public abstract void ProduceResource();

    public virtual void Feed(Food foodType, int amount)
    {
        
        Hunger -= amount;
        if (Hunger < 0) Hunger = 0;
        Happiness += amount / 2;
        if (Happiness > 100) Happiness = 100;
        Debug.Log($"{Name} was fed {amount} of {foodType}. Hunger: {Hunger}, Happiness: {Happiness}");
    }

    public virtual void Feed(int amount)
    {
        Hunger = Mathf.Max(0, Hunger - amount);
        Happiness += amount;
        if (Happiness > 100) Happiness = 100;
        Debug.Log($"{Name} was fed {amount} units. Hunger: {Hunger}, Happiness: {Happiness}");
    }

}

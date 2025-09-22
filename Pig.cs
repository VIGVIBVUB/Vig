using UnityEngine;

public class Pig : Animal
{
    public int Truffles = 0;

    void Start()
    {
        Name = "Piggy";
        Hunger = 15;
        Happiness = 5;
    }

    public override void ProduceResource()
    {
        Truffles++;
        Hunger += 4;
        if (Hunger > 100) Hunger = 100;
        Happiness += 3;
        if (Happiness > 100) Happiness = 100;

        Debug.Log($"{Name} found a truffle. Total truffles: {Truffles}, Hunger: {Hunger}, Happiness: {Happiness}");
    }

    public override void MakeSound()
    {
        Debug.Log($"{Name} says Oink!");
    }

    public override void Feed(Food foodType, int amount)
    {
        if (amount <= 0) return;

        if (foodType == Food.Vegetable)
        {
            Hunger = Mathf.Max(0, Hunger - amount * 2);
            Happiness += 15;
            if (Happiness > 100) Happiness = 100;
            Debug.Log($"{Name} was fed {amount} of Vegetable.");
        }
        else
        {
            base.Feed(foodType, amount);
        }
    }
}

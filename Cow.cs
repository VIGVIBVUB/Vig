using UnityEngine;

public class Cow : Animal
{
    public int Milk = 0;

    public override void ProduceResource()
    {
        Milk++;
        Hunger += 5;
        if (Hunger > 100) Hunger = 100;
        Happiness += 3;
        if (Happiness > 100) Happiness = 100;

        Debug.Log($"{Name} produced milk. Total milk: {Milk}, Hunger: {Hunger}, Happiness: {Happiness}");
    }

    public override void MakeSound()
    {
        Debug.Log($"{Name} says Moo!");
    }
}

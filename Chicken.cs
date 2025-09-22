using UnityEngine;

public class Chicken : Animal
{
    public int Eggs = 0;

    public override void ProduceResource()
    {
        Eggs++;
        Hunger += 5;
        if (Hunger > 100) Hunger = 100;
        Happiness += 2;
        if (Happiness > 100) Happiness = 100;

        Debug.Log($"{Name} laid an egg. Total eggs: {Eggs}, Hunger: {Hunger}, Happiness: {Happiness}");
    }

    public override void MakeSound()
    {
        Debug.Log($"{Name} says Ekk!");
    }
}

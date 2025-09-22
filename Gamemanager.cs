using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Chicken chicken;
    public Cow cow;
    public Pig pig;

    public Animal[] animals; 

    void Start()
    {
        ShowStatus();
        MakeAllSounds();
        FeedAll(5);
        ShowStatus();
    }

    public void ShowStatus()
    {
        foreach (var a in animals)
        {
            if (a != null)
                Debug.Log($"{a.Name} -> Hunger: {a.Hunger} | Happiness: {a.Happiness}");
        }
    }

    public void MakeAllSounds()
    {
        foreach (var a in animals)
            if (a != null)
                a.MakeSound();
    }

    public void FeedAll(int amount)
    {
        foreach (var a in animals)
            if (a != null)
                a.Feed(amount);
    }
}


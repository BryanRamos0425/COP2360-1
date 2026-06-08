using System;

public class Bunny
{
    public string Name;
    public bool LikesCarrots;
    public bool LikesHumans;
}

public class Program
{
    public static void Main()
    {
        Bunny myBunny = new Bunny
        {
            Name = "Bubby",
            LikesBananas = true,
            LikesBeingPet = true,
        };

        Console.WriteLine("Bunny Name: " + myBunny.Name);
        Console.WriteLine("Likes Bananas : " + myBunny.LikesBananas);
        Console.WriteLine("Likes being Pet: " + myBunny.LikesBeingPet);
    }
}

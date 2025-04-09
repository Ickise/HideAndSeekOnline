using System.Collections.Generic;

public static class ListExtensions
{
    private static System.Random rng = new System.Random();

    public static void Shuffle<T>(this List<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            (list[n], list[k]) = (list[k], list[n]);
        }
    }

    public static void ShufflePlayers(List<PlayerNetwork> players)
    {
        System.Random random = new System.Random();
        for (int i = players.Count - 1; i > 0; i--)
        {
            int j = random.Next(0, i + 1);
            var temp = players[i]; 
            players[i] = players[j];
            players[j] = temp;
        }
    }
}
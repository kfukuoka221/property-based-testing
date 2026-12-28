namespace Pbt;

public static class Thinking
{
    public static int Biggest(int[] xs)
    {
        var biggest = xs[0];
        foreach (var x in xs)
        {
            if (x > biggest)
                biggest = x;
        }
        return biggest;
    }
}

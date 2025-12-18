public class Math
{
    const double PI = 3.14;
    const double E = 2.71;
    public double Abs(double value)
    {
        if (value < 0)
        {
            return value - value - value;
        }
        else
        {
            return value;
        }
    }
    public float Abs(float value)
    {
        if (value < 0)
        {
            return value - value - value;
        }
        else
        {
            return value;
        }
    }
    public int Abs(int value)
    {
        if (value < 0)
        {
            return value - value - value;
        }
        else
        {
            return value;
        }
    }
    public double Pow(double x, double y)
    {
        double zarb = 1;
        for (int i = 1; i <= y; i++)
        {
            zarb = x * i;
        }
        return zarb;
    }
    public double Sqrt(int d)
    {
        return System.Math.Sqrt(d);
    }
    public int Max(int val1, int val2)
    {
        if (val1 > val2) return val1;
        else return val2;
    }
    public int Min(int val1, int val2)
    {
        if (val1 < val2) return val1;
        else return val2;
    }
}
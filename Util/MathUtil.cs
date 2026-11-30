namespace Util;

public static class MathUtil
{
    public static int Mod(int value, int mod)
    {
        return ((value % mod) + mod) % mod;
    }
}

namespace GitHubPackageSorter;

public enum PackageCategory
{
    STANDARD,
    SPECIAL,
    REJECTED
}

public static class PackageSorter
{
    public static PackageCategory Sort(int width, int height, int length, int mass)
    {
        if (width <= 0 || height <= 0 || length <= 0)
        {
            throw new ArgumentException("Dimensions must be positive non-zero integers.");
        }

        if (mass < 0)
        {
            throw new ArgumentException("Mass cannot be negative.");
        }

        long volume = (long)width * height * length;

        bool bulky = volume >= 1_000_000
                     || width >= 150
                     || height >= 150
                     || length >= 150;

        bool heavy = mass >= 20;

        if (bulky && heavy)
        {
            return PackageCategory.REJECTED;
        }

        if (bulky || heavy)
        {
            return PackageCategory.SPECIAL;
        }

        return PackageCategory.STANDARD;
    }
}
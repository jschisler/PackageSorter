using GitHubPackageSorter;

class Program
{
    static void Main()
    {
        Console.WriteLine("Package Sorting Demo");
        Console.WriteLine("--------------------");

        Console.WriteLine(PackageSorter.Sort(100, 100, 100, 10)); 
        Console.WriteLine(PackageSorter.Sort(150, 50, 50, 10));   
        Console.WriteLine(PackageSorter.Sort(100, 100, 100, 25)); 
        Console.WriteLine(PackageSorter.Sort(200, 200, 200, 25)); 
    }
}
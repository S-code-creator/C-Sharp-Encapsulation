
class Person
{
    public string name;
    private int age;

    public void SetAge(int a)
    {
        age = a;
    }

    public int GetAge()
    {
        return age;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Name:{name} Age:{age}");
    }

}
public class Encapsulation
{
    public static void Main(string[] args)
    {
        Person p1 = new Person();
        p1.name = "Sabbir";
        p1.SetAge(23);
        p1.DisplayInfo();


    }
}
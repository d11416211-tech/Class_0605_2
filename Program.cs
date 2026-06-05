namespace Class_0605_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p1;

            string input = Console.ReadLine();

            if (input == "1")
            {
                p1 = new Student();
            }
            else
            {
                p1 = new Teacher();
            }

            Console.WriteLine(p1.GetName());

        }
    }
}

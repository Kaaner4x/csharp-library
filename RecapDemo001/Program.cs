namespace RecapDemo001
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Kullanıcıdan ad, soyad ve doğum yılını alarak yaşını bulan programı yazınız. 

            Console.Write("Enter your first name: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Enter your last name: ");
            string lastName = Console.ReadLine() ?? "";

            Console.Write("Enter your birth year: ");
            int age = DateTime.Now.Year - Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Hello {firstName} {lastName} ({age})");
        }
    }
}

using Microsoft.VisualBasic;
using System.Drawing;

namespace c_basics_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01
            // Add a private string password = "secret"; field to a Book class. Try to print it from Main 
            //(outside the class). What happens, and why?

            //Book book = new Book();
            //Console.WriteLine(book.password);   
            // cannot access password because it is only accessible inside the class - it has private access modifier
            #endregion

            #region Question02
            // Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? 
            // Why ?

            //Book book = new Book();
            //Console.WriteLine(book.copiesInStock);

            // it compiles because internal mean that it is accessible within the same project .

            #endregion

            #region Question03
            // Add a public string Title; field to Book. Set it and print it from Main.

            //Book book = new Book();
            //book.title = "Clean Code";
            //Console.WriteLine(book.title);

            #endregion

            #region Question04
            // Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book, 
            // assign it Genre.Science, and print it.

            //Book book = new Book();
            //book.genre = Genre.Science;
            //Console.WriteLine(book.genre);

            #endregion

            #region Question05
            // Using the Genre enum above, print the underlying int value of 
            // Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.

            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);

            #endregion

            #region Question06
            // Given int genreNumber = 1;, cast it into a Genre value and print the result.

            //int genreNumber = 1;
            //Genre genre = (Genre)genreNumber;
            //Console.WriteLine(genre);

            #endregion

            #region Question07
            // Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.

            //Genre genre = Genre.Fiction;
            //string genreName = genre.ToString();
            //Console.WriteLine(genreName);

            #endregion

            #region Question08
            // Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and 
            // print the result.

            //string genreText = "Science";
            //Genre genre = Enum.Parse<Genre>(genreText);
            //Console.WriteLine(genre);

            #endregion

            #region Question09
            // Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to 
            //attempt the conversion.Print "Unknown genre" if it fails.

            //string genreText = "Mystery";

            //if (Enum.TryParse<Genre>(genreText , out Genre genre))
            //    Console.WriteLine(genre);
            //else
            //    Console.WriteLine("Unknown genre");

            #endregion

            #region Task : Gym Management System

            Member member = new Member();

            // Id 
            int id;
            bool isParsed;
            do
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Enter Id: ");
                Console.ResetColor();

                isParsed = int.TryParse(Console.ReadLine(), out id);
            } while (!isParsed ||  !(id > 0));

            member.id = id;
            Console.WriteLine("----------------------------------------------------------");

            // Name 
            string? name;

            do
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Enter Name: ");
                Console.ResetColor();

                name = Console.ReadLine();
                
                if(name == null || name.IsWhiteSpace() )
                    Console.WriteLine("Invalid Name");

            } while (name == null || name.IsWhiteSpace());

            member.name = name;
            Console.WriteLine("----------------------------------------------------------");


            // Age 
            int age;
            do
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Enter Age: ");
                Console.ResetColor();

                isParsed = int.TryParse(Console.ReadLine(), out age);
                if(!isParsed || age < 16 || age > 50)
                    Console.WriteLine("Age must be between 16 and 50");
            } while (!isParsed || age < 16 || age > 50);

            member.age= age;
            Console.WriteLine("----------------------------------------------------------");

            // Gender
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Choose Gender: ");
            Console.ResetColor();
            Console.WriteLine("1. Male\n2. Female");

            Gender gender;
            do
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Choice: ");
                Console.ResetColor();
                isParsed = Enum.TryParse<Gender>(Console.ReadLine(), out gender);
                if(!isParsed || !Enum.IsDefined<Gender>(gender))
                    Console.WriteLine("Please Enter 1 for Male or 2 for Female");

            } while (!isParsed || !Enum.IsDefined<Gender>(gender));

            member.gender = gender;
            Console.WriteLine("----------------------------------------------------------");


            // Membership Type

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Choose Membership Type: ");
            Console.ResetColor();
            Console.WriteLine("1. Standard\n2. Premium");

            MembershipType membershipType;
            do
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Choice: ");
                Console.ResetColor();
                isParsed = Enum.TryParse<MembershipType>(Console.ReadLine(), out membershipType);
                if (!isParsed || !Enum.IsDefined<MembershipType>(membershipType))
                    Console.WriteLine("Please Enter 1 for Standard or 2 for Premium");

            } while (!isParsed || !Enum.IsDefined<MembershipType>(membershipType));

            member.type = membershipType;

            // Membership Price
            if (member.type == MembershipType.Standard)
                member.membershipPrice = 500;
            else member.membershipPrice = 700;
            Console.WriteLine("----------------------------------------------------------");

            // Displaying Data
            Console.ForegroundColor= ConsoleColor.Green;
            Console.WriteLine("========== Member Data ==========");
            Console.ResetColor();

            // Id
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"Id: ");
            Console.ResetColor();
            Console.WriteLine(member.id);

            // Name
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"Name: ");
            Console.ResetColor();
            Console.WriteLine(member.name);

            // Age 
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"Age: ");
            Console.ResetColor();
            Console.WriteLine(member.age);

            // Gender
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"Gender: ");
            Console.ResetColor();
            Console.WriteLine(member.gender);

            // Membership Type
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"Membership: ");
            Console.ResetColor();
            Console.WriteLine(member.type);

            // Membership Price
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"Membership Price: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(member.membershipPrice);
            Console.ResetColor();

            #endregion
        }
    }
}

namespace c_basics_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01
            // Add a private string password = "secret"; field to a Book class. Try to print it from Main 
            //(outside the class). What happens, and why?

            Book book = new Book();
            Console.WriteLine(book.password);   
            // cannot access password because it is only accessible inside the class - it has private access modifier
            #endregion
    }
    }
}

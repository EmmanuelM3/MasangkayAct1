using System;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Login Form"); ;
        string username = "manumasangkay";
        string password = "mooncatthegreat";
        Console.WriteLine("Username:");
        string uname = Console.ReadLine();
        Console.WriteLine("Password:");
        string pword = Console.ReadLine();
        if (uname == username && pword == password)
        {
            Console.WriteLine("MABUHAY WELCOME" + username);
        } else
        {
            Console.WriteLine("Mali ang iyong password o ang iyong username, subukan mo uli");
        }






    }





}
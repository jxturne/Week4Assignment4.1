namespace Week4Assignment4._1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Person person = new Person();

            person.Fname = "James";
            person.Lname = "Smith";
            person.MobileNum = 1234567890;
            person.WorkNum = 987654321;
            person.Address = "123 Main St, Anytown, USA";
            Person person2 = new Person();

            person2.Fname = "Maria";
            person2.Lname = "Garcia";
            person2.MobileNum = 234567890;
            person2.WorkNum = 876543219;
            person2.Address = "456 Oak Ave, Sometown, USA";
            PhoneBook.list.Add(person2.Fname + person2.Lname, person2);


            PhoneBook.list.Add(person.Fname + person.Lname, person);
            Application.Run(new Form1());
        }
    }
}
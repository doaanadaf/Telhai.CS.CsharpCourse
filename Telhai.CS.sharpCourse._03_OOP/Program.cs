namespace Telhai.CS.sharpCourse._03_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userName = Environment.UserName;
            string machineName = Environment.MachineName;
            string osVersion = Environment.OSVersion.ToString();

            Console.WriteLine($"Current User: {userName}");
            Console.WriteLine($"Machine Name: {machineName}");
            Console.WriteLine($"Operating System: {osVersion}");
            Console.WriteLine("-----------");


            PlayList l1 = new PlayList();
            Type type = l1.GetType();
            type.ToString();

            // we need validation here
            //l1.name = string.Empty;

            l1.Name = "CHIL_LOUT"; //set
            var name_PlayList = l1.Name; //get
            l1.Name += "PlayList";
            l1.Name = l1.Name + "PlayList";

            // l1.Count = 20; לא נכון 
            int count = l1.Count;

            PlayList l2 = new PlayList();
            l2.Name = "TECHNO";
            l2.Id = 1000;

            PlayList l3 = new PlayList("AMBIENT");

            //--Initializar אתחול של אוביקט עם סוגריים לא געולות 
            PlayList l4 = new PlayList { Id=1001, Name = "LOAZIT" };


            Console.ReadKey();



        }
    }
}

namespace Airplane
{
    internal class Program
    {
        static ServerConnection connection = new ServerConnection("http://127.1.1.1:3000/api");
        static List<Airplanes> allPlanes = new List<Airplanes>();
        static async Task Main(string[] args)
        {
            allPlanes = await connection.getairplanes();
            string command = "logout";
            while (command != "exit")
            {
                Console.Clear();
                int number;
                if (command == "logout")
                {
                    number = logout();
                    command = await menuwrite(command, number);
                }
                else
                {
                    number = loggedinmenu();
                    command = await menuwrite(command, number);
                }
                Console.ReadKey();
            }
        }


        static async Task<string> menuwrite(string command, int number)
        {
            
            if (command == "logout")
            {
                switch (number)
                {
                    case 1:
                        await allplanes();
                        break;
                    case 2:
                        await filterplanes();
                        break;
                    case 3:
                        await searchplanes();
                        break;
                    case 4:
                        await grouplane();
                        break;
                    case 5:
                        if (await login())
                        {
                            return "login";
                        }
                        break;
                    case 6:
                        return "exit";
                    default:
                        break;
                }
            }else
            {
                switch (number)
                {
                    case 1:
                        await myplanes();
                        break;
                    case 2:
                        await postplane();
                        break;
                    case 3:
                        await Logout();
                        return "logout";
                    default:
                        break;
                }
            }
            return command;
        }

        private static async Task<bool> login()
        {
            Console.WriteLine("add meg a felhasználóneved");
            string username = Console.ReadLine().Trim();

            Console.WriteLine("add meg a jelszavad");
            string password = Console.ReadLine().Trim();

            return await connection.login(username, password);
        }


        private static async Task filterplanes()
        {

        }


        private static async Task Logout()
        {
            connection.logout();
        }

        static int getnumbers(int min, int max)
        {
            Console.WriteLine($"Adj meg egy számot {min} és {max} között");
            string input = Console.ReadLine().Trim();
            if (int.TryParse(input, out int number))
            {
                if (number >= min && number <= max)
                {
                    return number;
                }
                Console.WriteLine("A szám  a határokon kívülre esett");
            }
            else
            {
                Console.WriteLine("Számot adj meg!");
            }
            return getnumbers(min, max);
        }


        private static async Task postplane()
        {

        }

        private static async Task allplanes()
        {
            allPlanes.ForEach(plane => Console.WriteLine(plane.name));
        }



        private static async Task myplanes()
        {
            List<Airplanes> myPlane = await connection.getmyairplanes();
            myPlane.ForEach(plane => Console.WriteLine(plane.name));
        }

        static int loggedinmenu()
        {
            Console.WriteLine("1. Saját repülőgépek listázása /myplanes");
            Console.WriteLine("2. Új repülőgép felvétele /planes");
            Console.WriteLine("3. Kijelentkezés");

            return getnumbers(1, 3);
        }

        private static async Task grouplane()
        {
            int first = allPlanes.Where(plane => plane.seats < 100).ToList().Count();

            int second = allPlanes.Where(plane => plane.seats >= 100 && plane.seats <= 200).ToList().Count();
            int third = allPlanes.Where(plane => plane.seats > 202).ToList().Count();


            Console.WriteLine($"100 fő alatt: {first}");
            Console.WriteLine($"100–200 fő között: {second}");

            Console.WriteLine($"200 fő felett: {third}");
        }

        private static async Task searchplanes()
        {
            string input = Console.ReadLine().Trim();

            allPlanes.Where(plane => plane.name.Contains(input)).ToList().ForEach(plane => Console.WriteLine(plane));
        }

        static int logout()
        {
            Console.WriteLine("1. Repülőgépek listázása");
            Console.WriteLine("2. Szűrés megadott férőhelytől");
            Console.WriteLine("3. Név szerinti keresés részillesztéssel");
            Console.WriteLine("4. Repülőgépek csoportosítása férőhely alapján");
            Console.WriteLine("5. Bejelentkezés");
            Console.WriteLine("6. Kilépés");
            return getnumbers(1, 6);
        }

    }
}

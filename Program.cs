namespace Assignment10._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = {2,-1,3,-3,10,-200};

            var results = from x in numbers
                          where x > 0
                          orderby x ascending
                          select x;

            var y = results.ToArray();

            Console.WriteLine("[{0}]", string.Join(", ", y));



            List<Employee> employees = new List<Employee>()
            {
                new Employee(){Id=1,Address = " 431 Toad Road",Age =23, Name ="Ricardo", Salary = 10000},
                new Employee(){Id=2,Address = " 411 Toad Road",Age =21, Name ="Tim", Salary = 9000},
                new Employee(){Id=3,Address = " 401 Toad Road",Age =20, Name ="Jerry", Salary = 8000},
                new Employee(){Id=4,Address = " 131 Toad Road",Age =28, Name ="Frank", Salary = 6000},
                new Employee(){Id=5,Address = " 531 Toad Road",Age =39, Name ="Ali", Salary = 3500},
                new Employee(){Id=6,Address = " 490 Toad Road",Age =30, Name ="Josh", Salary = 1000},

            };


            var employeeresults = from x in employees
                                  where (x.Salary > 5000 && x.Age<30)
                                  select x;


            foreach (var employee in employeeresults)
            {
                Console.WriteLine($"{employee.Name} is {employee.Age} and makes {employee.Salary}");
            }

            string[] input = { "ROME", "LONDON", "NAIROBI","CALIFORNIA", "ZURICH", "NEW DELHI", "AMSTERDAM", "ABU DHABI", "PARIS" };



            var stringresults = from x in input
                                where x.StartsWith("A") && x.EndsWith("M")
                                select x;
            Console.WriteLine("\nThe cities that begin with 'A' and end with 'M':\n");
            foreach( var x in  stringresults )
            {
                Console.WriteLine($"{x}\n");
            }

            int[] descendings = { 55, 200, 740, 76, 230, 482 ,95 };


            var resultnums = from x in descendings
                             where x > 80
                             select x;

            foreach(var x in resultnums)
            {
                Console.WriteLine(x);
            }


        }
        

    }
}

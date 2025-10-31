using System.Text;

namespace RandomValuesGenerator;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello There");
        while (true)
        {
            Console.WriteLine("1 : Generate Random Number \n2 : Generate Random String");
            int choosen = int.Parse(Console.ReadLine());
            if (choosen == 1)
            {
                Console.WriteLine($"Your Random Number IS >>>>> {RandomNumbers()}");
                break;
            }
            else if (choosen == 2)
            {
                Console.WriteLine($"Your Random String IS >>>>> {RandomString()}");
                break;
            }
            else
            {
                Console.WriteLine("Please Select an Option !!");
            }
            Console.WriteLine("///////////////////////////////////////////");
        }
    }

     private static int RandomNumbers()
        {
            Random num = new Random();
            return num.Next(1000, 9999);

        }

       private static string Buffer = "QWERTYUIOPASDFGHJKLZXCVBNMqwertyuiopasdfghjklzxcvbnm1234567890!@#$%^&*()";
  

    private static string RandomString()
        {
           Random rnd = new Random();
        var value = new StringBuilder();
        for (int i = 0; i < 16; i++) {
          int  rnd_val = rnd.Next(0, Buffer.Length - 1);
            value.Append(Buffer[rnd_val]);
        }
        return value.ToString();


        }
    }
                  

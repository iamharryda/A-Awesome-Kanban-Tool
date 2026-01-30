using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.InteropServices.WindowsRuntime;

namespace ThreeTiers
{
    public class Car
    {
        private string register, colour;
        private int speed;

        public void SetCar(string reg, string col)
        {
            register = reg;
            colour = col;
        }

        public string GetRegister()
        {
            return register;
        }

        public int GetSpeed()
        {
            return speed;
        }

        public void ShowCar()
        {
            Console.WriteLine("Rekisteri:" + register + ", color: " + colour + " speed: " + speed);
        }

        public void Accelerate(int add)
        {
            speed += add;
            if (speed > 120)
                speed = 120;
            if (speed < 0)
                speed = 0;
        }

        public void BreakALittle()
        {
            Accelerate(-5);
        }

        public void BreakALot()
        {
            Accelerate(-10);
        }
    }


    public class CarSimulator
    {
        private List<Car> cars;
        private DataService dataService;
        public const int MAX_CARS = 30;

        public CarSimulator(int nrOfCars)
        {
            cars = new List<Car>();
            dataService = new FileService();
            for (int i = 0; i < nrOfCars; i++)
            {
                AddCar();
            }
        }

        public int CarsCount
        {
            get { return cars.Count; }
        }

        public void AddCar()
        {
            cars.Add(new Car());
        }

        public List<Car> GetCars()
        {
            return cars;
        }

        public Car GetCarById(int carId)
        {
            if (carId >= 0 && carId < cars.Count)
                return cars[carId];
            else return null;
        }

        public void AccelerateCar(int carId,int addSpeed)
        {
            GetCarById(carId).Accelerate(addSpeed);
        }

        public void BreakCar(Car c)
        {
            c.BreakALittle();
        }

        public void BreakCar(int carId)
        {
            GetCarById(carId).BreakALittle();
        }


        public int GetSpeed(Car c)
        {
            return c.GetSpeed();
        }

        public int GetSpeed(int carId)
        {
            return GetCarById(carId).GetSpeed();
        }

        public void SaveAllCars()
        {
            foreach (Car c in cars)
                dataService.SaveCar(c.GetRegister());
        }
    }


    public abstract class DataService
    {
        public abstract Boolean SaveCar(string car);
        public abstract string RestoreCar(string car);

        public abstract Boolean SavePerson(string person);
        public abstract string RestorePerson(string person);
    }

    public class FileService:DataService
    {
        private string path;
        private StreamWriter writer;
        private StreamReader reader;
        public FileService()
        {
            String path = @".\datafile.txt";
            FileStream myFileStream;
            myFileStream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            writer = new StreamWriter(myFileStream);
            reader = new StreamReader(myFileStream);
        }



        public override Boolean SaveCar(string car)
        {
            //implement here the class serialization & writing data in file
            return true;
        }

        public override string RestoreCar(string car)
        {
            //implement here the class deserialization & reading data from file
            return "";
        }

        public override bool SavePerson(string person)
        {
            throw new NotImplementedException();
        }

        public override string RestorePerson(string person)
        {
            throw new NotImplementedException();
        }
    }

    public class UserInterface
    {
        private CarSimulator myApp;
        private Car currentCar;
        private char currentCommand;

        public UserInterface()
        {
            int nrOfCars = 0;
            Console.WriteLine("Welcome to play with Car simulator!");
            Console.WriteLine("Let us initialize the game, please decide the number of the cars in the game:");
            while (!(nrOfCars>0))
            {
                try
                {
                    nrOfCars = Convert.ToInt32(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("Was not able to read in the given number of cars, please try again");
                }
            }
            
            myApp = new CarSimulator(nrOfCars);
        }

        public void BasicInstructions()
        {
            Console.WriteLine("You may give commands to the game as follows:");
            Console.WriteLine("Each valid command is a pair of car identifer and the command action in format");
            Console.WriteLine("C:\\>CarID command");
            Console.WriteLine("where the CarId is a car id number in between 1 and " + myApp.CarsCount);
            Console.WriteLine("and the command is one of the following:");
        }

        public void ShowCommands()
        {
            Console.WriteLine("***************************************************");
            Console.WriteLine("*      a - accelerate car                         *");
            Console.WriteLine("*      b - break car a little                     *");
            Console.WriteLine("*      c - break car a lot                        *");
            Console.WriteLine("*      q - check speed of the car                 *");
            Console.WriteLine("*      x - stop driving and end program           *");
            Console.WriteLine("*      s - save the current status of the game    *");
            Console.WriteLine("*                                                 *");
            Console.WriteLine("***************************************************");

        }

        public bool CheckCommand(char cm)
        {
            if ("abcqxs".Contains(cm))
                return true;
            return false;
        }

        public bool CheckCar(int carId)
        {
            if (carId >= 0 && carId < myApp.CarsCount)
                return true;
            return false;
        }


        public bool ReadCommand()
        {
            bool retVal = false;
            string[] command = Console.ReadLine().Split(' ');
            try
            {
                int currentCarId = Convert.ToInt32(command[0]);
                char currentCM = command[1][0];
                if (!CheckCommand(currentCM) || !CheckCar(currentCarId))
                    return false;

                currentCar = myApp.GetCarById(currentCarId);
                currentCommand = currentCM;
            }
            catch 
            {
                Console.WriteLine("Invalid car id or command given");
            }

            return retVal;
        }

        public void Run()
        {
            Console.WriteLine("Simulation started, now make the cars move!");

            BasicInstructions();
            ShowCommands();            

            Boolean exit = false;
            while (!exit)
            {
                ShowCommands();
                if (ReadCommand())
                {

                }
                try
                {
                    switch (Console.ReadLine()[0])
                    {
                        case 'a':
                            currentCar.Accelerate(5);
                            break;
                        case 'b':
                            currentCar.BreakALittle();
                            break;
                        case 'c':
                            currentCar.BreakALot();
                            break;
                        case 'q':
                            Console.WriteLine("Car speed is :" + currentCar.GetSpeed());
                            break;
                        case 'x':
                            exit = true;
                            break;
                        case 's':
                            myApp.SaveAllCars();
                            break;
                        default:
                            Console.WriteLine("Invalid command");
                            break;
                        }
                    }
                    catch (Exception ex)
                    {
                        //nothing to do
                    }
                }
            }
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
        }
    }
}

namespace InterfaceDemo
{
    class Program
    {
        public static void Main(string[] args)
        {
            List<IComputerController> controllers = new List<IComputerController>();

            Keyboard keyboard = new Keyboard();
            GameController gameController = new GameController();
            BatteryPoweredGameController battery = new BatteryPoweredGameController();
            BatteryPoweredKeyboard batteryKeyboard = new BatteryPoweredKeyboard();
            
            
            controllers.Add(keyboard);
            controllers.Add(gameController);
            controllers.Add(battery);

            foreach (IComputerController controller in controllers)
            {
                if (controller is GameController gc)
                {
                    
                }

                if (controller is IBatteryPowered powered)
                {
                    Console.WriteLine(powered.BatteryLevel);
                }
            }

            // using (GameController gc = new GameController())
            // {
            //     
            // }
            List<IBatteryPowered> powereds = new List<IBatteryPowered>();
            
            powereds.Add(battery);
            powereds.Add(batteryKeyboard);
        }
    }

    interface IComputerController : IDisposable
    {
        void Connect();
        void CurrentKeyPressed();
    }

    public class Keyboard : IComputerController
    {
        public string ConnectionType { get; set; }
        
        public void Connect()
        {
            
        }

        public void CurrentKeyPressed()
        {
            
        }

        public void Dispose()
        {
            // TODO release managed resources here
        }
    }

    interface IBatteryPowered
    {
        int BatteryLevel { get; set; }
    }
    
    public class BatteryPoweredKeyboard : Keyboard, IBatteryPowered
    {
        public int BatteryLevel { get; set; }
    }
    
    public class GameController : IComputerController, IDisposable
    {
        public void Connect()
        {
            
        }

        public void CurrentKeyPressed()
        {
            
        }


        public void Dispose()
        {
            // dow hatever shutdownt asks needed 
        }
    }

    public class BatteryPoweredGameController : GameController, IBatteryPowered
    {
        public int BatteryLevel { get; set; }

    }
}
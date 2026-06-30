using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Factory
{
    public abstract class MachinePart
    {
        private int Id;
        public MachinePart(int id)
        {
            Id = id;
        }
    }
    public class Motor : MachinePart 
    {
        private string MotorType = "";
        private int MotorSpeed = 0;
        public Motor(string motorType, int id, int motorSpeed):base(id)
        {
            MotorType = motorType;
            MotorSpeed = motorSpeed;
        }
    }
    public class Blade : MachinePart
    {
        private string BladeType = "";
        private int MotorSpeed = 0;
        public Blade(string bladeType, int id) : base(id)
        {
            BladeType = bladeType;
        }
    }
    public class Needle : MachinePart
    {
        private string NeedleType = "";
        private int NeedleSpeed = 0;
        public Needle(string needleType, int id, int needleSpeed) : base(id)
        {
            NeedleType = needleType;
            NeedleSpeed = needleSpeed;
        }
    }
    public class Thread : MachinePart
    {
        private string ThreadType = "";
        private string ThreadColor = "";
        private string ThreadMaterial = "";
        private string ThreadSize = "";

        public Thread(int id, string threadType, string threadColor, string threadMaterial, string threadSize) : base(id)
        {
            ThreadType = threadType;
            ThreadColor = threadColor;
            ThreadMaterial = threadMaterial;
            ThreadSize = threadSize;
        }
    }
    //conveyor belt, a machine part that is used to transport materials or products from one place to another
    public class ConveyorBelt : MachinePart
    {
        private string ConveyorType = "";
        private string ConveyorColor = "";
        private string ConveyorMaterial = "";
        private string ConveyorSize = "";

        public ConveyorBelt(int id, string conveyorType, string conveyorColor, string conveyorMaterial, string conveyorSize) : base(id)
        {
            ConveyorType = conveyorType;
            ConveyorColor = conveyorColor;
            ConveyorMaterial = conveyorMaterial;
            ConveyorSize = conveyorSize;
        }
    }
    //gear, a machine part that is used to transmit motion and force between two rotating shafts
    public class Gear : MachinePart
    {
        private string GearType = "";

        public Gear(int id, string gearType) : base(id)
        {
            GearType = gearType;
        }
    }
    //sensor, a machine part that is used to detect changes in the environment and send signals to the machine
    public class Sensor : MachinePart
    {
        private string SensorType = "";
        public bool IsActive = false;

        public Sensor(int id, string sensorType, bool isActive) : base(id)
        {
            SensorType = sensorType;
            IsActive = isActive;
        }
    }
    //power supply, a machine part that is used to provide electrical power to the machine
    public class PowerSupply : MachinePart
    {
        private string PowerSupplyType = "";
        public double Voltage { get; set; }

        public PowerSupply(int id, string powersupplyType, double voltage) : base(id)
        {
            PowerSupplyType = powersupplyType;
            Voltage = voltage;
        }
    }

}

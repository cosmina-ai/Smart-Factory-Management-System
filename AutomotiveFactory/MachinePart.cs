using System;
using System.Collections.Generic;
using System.Text;

namespace AutomotiveFactory
{
    public abstract class MachinePart
    {
        public MachinePart()
        {
        }
    }
    public class Motor : MachinePart 
    {
        private int MotorId = -1;
        private string Name;
        private int MotorSpeed = 0;
        public Motor(int motorId, string name, int motorSpeed)
        {
            MotorId = motorId;
            Name = name;
            MotorSpeed = motorSpeed;
        }
    }
}

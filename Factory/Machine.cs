using System;
using System.Collections.Generic;
using System.Text;

namespace Factory
{
    public abstract class Machine
    {
        private int Id = -1;
        private string Name;
        private MachineCondition Condition;
        private readonly MachineStatus Status;
        public MachinePart[] Parts;
        public Machine(int id, string name, MachineCondition condition)
        {
            
        }
    }
    public class SewingMachine : Machine
    {
        public SewingMachine(int id, string name, MachineCondition condition):base(id, name, condition)
        {
        }
    }
    public class EmbroideryMachine : Machine
    {
        public EmbroideryMachine(int id, string name, MachineCondition condition) : base(id, name, condition)
        {
        }
    }
    public class CuttingMachine : Machine
    {
        public CuttingMachine(int id, string name, MachineCondition condition) : base(id, name, condition)
        {
        }
    }
    public class PackagingMachine : Machine
    {
        public PackagingMachine(int id, string name, MachineCondition condition) : base(id, name, condition)
        {
        }
    }
    public class IroningMachine : Machine
    {
        public IroningMachine(int id, string name, MachineCondition condition) : base(id, name, condition)
        {
        }
    }
    public class PaintingMachine : Machine
    {
        public PaintingMachine(int id, string name, MachineCondition condition) : base(id, name, condition)
        {
        }
    }
    //welding machine, a machine that is used to join metal parts together by melting them and adding a filler material
    public class WeldingMachine : Machine
    {
        public WeldingMachine(int id, string name, MachineCondition condition) : base(id, name, condition)
        {
        }
    }
    //computer numerical control machine, a machine that is controlled by a computer program
    public class CNCMachine : Machine
    {
        public CNCMachine(int id, string name, MachineCondition condition) : base(id, name, condition)
        {
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace AutomotiveFactory
{
    public enum MachineStatus
    {
        Running,
        Stopped,
        Maintenance
    }
    public enum MachineCondition
    {
        Excellent,
        Good,
        Critical
    }
    public abstract class Machine
    {
        private readonly MachineStatus Status;
        public MachinePart[] Parts;
        public Machine()
        {
            Status = MachineStatus.Running;
        }
    }
}

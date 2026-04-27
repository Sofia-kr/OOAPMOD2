using System;
using System.Collections.Generic;
using System.Text;

namespace OOAPMOD2
{
    public class BrakeMemento
    {
        public string SideName { get; }
        public List<string> PartsOrder { get; }

        public BrakeMemento(string sideName, List<string> partsOrder)
        {
            SideName = sideName;
            PartsOrder = new List<string>(partsOrder);
        }
    }
}

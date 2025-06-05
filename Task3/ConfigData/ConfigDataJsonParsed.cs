using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3.ConfigData
{
    public class ConfigData
    {
        public required string Url { get; set; }
        public required string Browser { get; set; }
        public required int MainPageWaitTimeout { get; set; }
    }
}

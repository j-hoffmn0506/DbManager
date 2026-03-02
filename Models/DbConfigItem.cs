using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicDbManager.Models
{
    internal class DbConfigItem
    {
        public string Name { get; set; }
        public string ConnectionString { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}

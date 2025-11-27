using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolCore.Models
{
    public class LogEntry
    {
        public int Id { get; set; }

        //public string PropertyValue { get; set; }
        public string NewValue { get; set; }
        public string OldValue { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}

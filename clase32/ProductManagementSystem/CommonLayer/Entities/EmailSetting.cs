using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLayer.Entities
{
    public class EmailSetting
    {
        public string EmailTo { get; set; }
        public string ReceiverName { get; set; }
        public string subject { get; set; }
        public string Body { get; set; }
    }
}

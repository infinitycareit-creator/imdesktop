using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMIDesktopApp
{
    public class fingureprintModel
    {
        public int Id { get; set; } 
        public string BiomatricLogId { get; set; }
        public Nullable<int> Hand { get; set; }
        public Nullable<int> FingerType { get; set; }
        public Nullable<int> PositionOfFingerprint { get; set; }
        //public string FingerprintImage { get; set; }
        public byte[] FingerprintImage { get; set; }
        public string FingerprintImagePath { get; set; }
        public System.DateTime CreatedTime { get; set; }
        public Nullable<System.DateTime> UpdatedTime { get; set; }
        public Nullable<System.DateTime> DeletedTime { get; set; }
    }
}

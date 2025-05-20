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


    public class UserModel
    {
        public string BiomatricLogId { get; set; }
        public int Id { get; set; }
        public string fname { get; set; }
        public string mname { get; set; }
        public string lname { get; set; }
        public string mobile { get; set; }
        public string city { get; set; }
        public string UserImagePath { get; set; }
        public byte[] UserImage { get; set; }
        public string gender { get; set; }
        public System.DateTime CreatedTime { get; set; }
        public Nullable<System.DateTime> dob { get; set; }
    }
}

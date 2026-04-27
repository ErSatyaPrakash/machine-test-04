using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace machine_test_04.Models
{
    public class usermodel
    {
        public int id { get; set; }
        public string username { get; set; }
        public DateTime dob { get; set; }
        public long mobile { get; set; }
        public string gender { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public List<string> board { get; set; }= new List<string>();
        public List<string> marks { get; set; } = new List<string>();
        public List<string> obtained { get; set; } = new List<string>();
        public List<string> percent { get; set; }= new List<string>();
        public IEnumerable<HttpPostedFileBase> documents { get; set; } = new List<HttpPostedFileBase>();
    }

    public class ContactRequest
    {
        public string Mobile { get; set; }
        public string Email { get; set; }
    }

    public class VerifyRequest : ContactRequest
    {
        public string Otp { get; set; }
    }
}
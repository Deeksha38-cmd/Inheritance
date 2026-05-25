using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    class Branch
    {
        int bid;
        string branchname;
        string baddress;
        public Branch(int bid, string branchname,string baddress)
        {
            this.bid = bid;
            this.branchname = branchname;
            this.baddress = baddress;
        }
        public void branchDisplay()
        {
            Console.WriteLine("Branch id is " + bid);
            Console.WriteLine("Branch name is " + branchname);
            Console.WriteLine("Branch baddress is " + baddress);
        }
    }
    class Student:Branch
    {
        int sid;
        string sname;
        string scollege;
        public Student(int sid, string sname, string scollege) : base(111,"BBB","Ameerpet")
        {
            this.sid = sid;
            this.sname = sname;
            this.scollege = scollege;
        }
        public void Studentdisplay()
        {
            Console.WriteLine("Student id is " + sid);
            Console.WriteLine("Student name is " + sname);
            Console.WriteLine("Student college is " + scollege);
            base.branchDisplay();
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student obj = new Student(1,"JOHN","IIIT");
            obj.Studentdisplay();
        }
    }
}

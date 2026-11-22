using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmpCRUD.Models
{
    public class InsertEmp
    {
        public string EmpName { get; set; }
        public string EmpAddress { get; set; }
        public string EmpAge { get; set; }
        public Decimal EmpSalary { get; set; }

    }
}
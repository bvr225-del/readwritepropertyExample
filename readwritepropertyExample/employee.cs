using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace readwritepropertyExample
{
    internal class employee
    {
        int empid, eage,empsal;
        public int pempid
        {
            set
            {
                empid = value;
            }
            get
            {
                return empid;
            }
        }
        public int peage
        {
            set
            {
                eage = value;
            }
            get
            {
                return eage;
            }
        }

        public int Empsal
        {
            set
            {
                empsal = value;
            }
            get
            {
                return empsal;
            }

        }
    }
}
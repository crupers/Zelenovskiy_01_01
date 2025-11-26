using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zelenovskiy_01_02
{
    internal class Fitnes1
    {
        public string name { get; set; } 
        public int countBelok { get; set; }
        public int countYglevod { get; set; }

      public  Fitnes1(string name, int countBelok, int countYglevod   ) //констуктор класса
        {
            this.name = name;
            this.countBelok = countBelok;
            this.countYglevod = countYglevod;
        }

        public virtual int Q(string x, int y, int z) //метод для расчета q в главном классе
        {
            int Qp = countYglevod * 8 + countBelok * 5;
            return Qp;
        }

    }
}

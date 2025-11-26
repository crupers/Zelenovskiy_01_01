using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zelenovskiy_01_02
{
    public class Fitnes1
    {
        protected string name { get; set; }
        public int countBelok { get; set; }
        public int countYglevod { get; set; }

        public Fitnes1(string Name, int CountBelok, int CountYglevod) //конструктор класса
        {
            name = Name;
            countBelok = CountBelok;
            countYglevod = CountYglevod;
        }

        public virtual double Q() //метод для расчета q в базового классе
        {
           
            int Q = countYglevod * 8 + countBelok * 5;
            MessageBox.Show($"Качесвто обьекта базого класса : {Q}");
            return Q;
         
        }

    }
}

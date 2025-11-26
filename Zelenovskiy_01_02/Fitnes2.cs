using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zelenovskiy_01_02
{
    public class Fitnes2 : Fitnes1
    {
        public int P { get; set; } // количество жиров в продукте

        public Fitnes2(string Name, int CountBelok, int CountYglevod, int P)
            : base(Name, CountBelok, CountYglevod) 
        {
            this.P = P;
        }

        public override double Q () //переопределение метода качества
        {
            double Qp;
            double Q = countYglevod * 8 + countBelok * 5;
            if (P >= 0)
            {
                if(P >-1 && P < 21)
                {
                    
                    Qp = Q * 1.2 + P * 9;
                    MessageBox.Show($"Значение класса класса потомка : \t{Qp}");
                    return Qp;

                }
                else if (P > 20)
                {
                    Qp = Q * 1.5 + P * 10;
                    MessageBox.Show($"Значение класса класса потомка : \t{Qp}");
                    return Qp;
                }
               
            }
            else
            {
                return 0;
            }
            return 0;
        }
      
    }
}

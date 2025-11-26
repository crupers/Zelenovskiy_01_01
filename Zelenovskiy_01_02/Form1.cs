using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zelenovskiy_01_02
{
    public partial class Form1 : Form
    {
       List<Fitnes2> fit = new List<Fitnes2>();
        public Form1()
        {
            InitializeComponent();
        }
        public void DataGrid()
        {
        

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

            if(string.IsNullOrEmpty(textBox1.Text) && string.IsNullOrEmpty(textBox2.Text) && string.IsNullOrEmpty(textBox3.Text) && string.IsNullOrEmpty(textBox4.Text))
            {
                    int belk=Convert.ToInt32(textBox2.Text);
                    int ygl=Convert.ToInt32(textBox3.Text);
                    int P=Convert.ToInt32(textBox4.Text);
                    string info = $"{textBox1.Text} {belk} {ygl} {P}";

                    string data = info;
                    dataGridView1.Rows.Add(data);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"{ex}");
            }
        }
    }
}

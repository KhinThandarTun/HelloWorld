using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HelloWorld
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           MessageBox.Show("This is another message");
        }

        private void btnVariable_Click(object sender, EventArgs e)
        {
            string name = "John";

            MessageBox.Show("Hello, " + name + "!");
        }

        private void btnDataTypes_Click(object sender, EventArgs e)
        {
            bool isActive = true;

            MessageBox.Show("The value of isActive is: " + isActive);
        }
    }
}

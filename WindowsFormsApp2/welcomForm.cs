//hangman game harrington mbangu /02feb2024/welcomform designed to display welcom form
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class welcomForm : Form
    {
        public static welcomForm instance;//The line public static welcomForm instance; declares a public static variable named instance of type welcomForm.
        public welcomForm()
        {
            InitializeComponent();
            instance = this;//The line instance = this; is assigning the current instance of the class to the static variable instance.
        }

        private void Form3_Load(object sender, EventArgs e)
        {
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
         

        }

        private void button2_Click(object sender, EventArgs e)
        {
         
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

 

        private void button1_Click_1(object sender, EventArgs e)//open 1st form /start game
        {
            try
            {
                Form form1 = new MainForm();//This line creates a new instance of a form called MainForm and assigns it to the variable form1.
                form1.Show();//This line displays the MainForm on the screen.
                Form form3 = new welcomForm();// This line creates a new instance of a form called welcomForm and assigns it to the variable form3.
                form3.Hide();// This line hides the welcomForm from the screen.
            }
            catch 
            {
                MessageBox.Show("something went wrong");
            };
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void gradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

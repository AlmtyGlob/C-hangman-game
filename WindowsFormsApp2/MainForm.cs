//hangman game harrington mbangu /02feb2024/main designed to display mainform and where the game will be played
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
    public partial class MainForm : Form//Mainfrom
    {
        public MainForm()
        {
            InitializeComponent();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)//These lines of code are manipulating the visibility of certain labels in a Windows Forms application:
        {

            lblWinMessage.Visible = false;
            lblLostMessage.Visible = false;
            lblAnswer.Visible = true;

 
            


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void button20_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void gradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnJ_Click(object sender, EventArgs e)
        {
            btnJ.Visible = false;//This line hides the button btnJ when it’s clicked.
            string s = "j";//This line declares a string variable s and assigns it the value “j”
            string name = lblHA.Text;//This line declares a string variable name and assigns it the text of the label lblHA.
            string In = s;//This line declares a string variable In and assigns it the value of s, which is “j”.

            int innit = name.IndexOf(In);// This line declares an integer variable innit and assigns it the index of the first occurrence of In in name. If In is not found in name, IndexOf returns -1.
            string nn = lblAnswer.Text;// This line declares a string variable nn and assigns it the text of the label lblAnswer.

            if (innit > -1)//This line checks if In was found in name.
            {
                string replace = nn.Remove(innit, 1).Insert(innit, In);// This line removes the character at index innit from nn and inserts In at the same index. The result is assigned to the string variable replace.
                lblAnswer.Text = replace;// This line updates the text of the label lblAnswer with the value of replace

                int src = 10;// This line declares an integer variable src and assigns it the value 10.
                int cou = Convert.ToInt32(totScore.Text);// This line declares an integer variable cou and assigns it the integer value of the text of the label totScore
                int result = src + cou;//: This line declares an integer variable result and assigns it the sum of src and cou.
                totScore.Text = Convert.ToString(result);//This line updates the text of the label totScore with the string value of result
                if (lblAnswer.Text==lblHA.Text)//This line checks if the text of the label lblAnswer is equal to the text of the label lblHA. If they are equal, the label lblWinMessage is made visible.
                {
                    lblWinMessage.Visible=true;
                }
                ryt("j");
            }

            else //If In was not found in name, the following actions are performed:
            {
                int src = 1;//This line declares an integer variable src and assigns it the value 1.
                int cou = Convert.ToInt32(lblWrong.Text);//This line declares an integer variable cou and assigns it the integer value of the text of the label lblWrong
                int result = cou + src;// This line declares an integer variable result and assigns it the sum of cou and src
                lblWrong.Text = Convert.ToString(result);// This line updates the text of the label lblWrong with the string value of result



                if (cou >= 3)//This line checks if cou is greater than or equal to 3. If it is, the label lblLostMessage is made visible.
                {
                    lblLostMessage.Visible = true;
                }
                ryt("j");
            }
        }

        private void btnE_Click(object sender, EventArgs e)
        {
            btnE.Visible = false;
            string s = "e";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("e");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("e");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj

        private void btnS_Click(object sender, EventArgs e)
        {
            
            btnS.Visible = false;
            string s = "s";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text==lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
                ryt("s");
            }

            else
            {
                wrong("s");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }////same as btnj

        private void btnU_Click(object sender, EventArgs e)
        {
            btnU.Visible = false;
            string s = "u";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("u");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;                }
            }

            else
            {
                wrong("u");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }////same as btnj

        private void gradientPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnA_Click(object sender, EventArgs e)
        {
            btnA.Visible = false;
            string s = "a";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("a");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("a");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }////same as btnj

        private void btnB_Click(object sender, EventArgs e)
        {
            btnB.Visible = false;
            string s = "b";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("b");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("b");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }////same as btnj

        private void btnC_Click(object sender, EventArgs e)
        {
            btnC.Visible = false;
            string s = "c";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("c");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("c");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }////same as btnj

        private void btnD_Click(object sender, EventArgs e)
        {
            btnD.Visible = false;
            string s = "d";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("d");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("d");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }

        }////same as btnj

        private void btnF_Click(object sender, EventArgs e)
        {
            btnF.Visible = false;
            string s = "f";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("f");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("f");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj

        private void btnG_Click(object sender, EventArgs e)
        {
            btnG.Visible = false;
            string s = "g";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("g");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("g");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj

        private void btnH_Click(object sender, EventArgs e)
        {
            btnH.Visible = false;
            string s = "h";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("H");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("h");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj

        private void btnI_Click(object sender, EventArgs e)
        {
            btnI.Visible = false;
            string s = "i";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("i");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("i");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }

        }//same as btnj

        private void btnK_Click(object sender, EventArgs e)
        {
            btnK.Visible = false;
            string s = "k";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("k");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("k");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj

        private void btnL_Click(object sender, EventArgs e)
        {
            btnL.Visible = false;
            string s = "l";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("l");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("l");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj

        private void btnM_Click(object sender, EventArgs e)
        {
            btnM.Visible = false;
            string s = "m";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("m");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("m");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }

        }//same as btnj

        private void btn_Click(object sender, EventArgs e)
        {
            btn.Visible = false;
            string s = "n";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("n");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("n");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj

        private void btnO_Click(object sender, EventArgs e)
        {
            btnO.Visible = false;
            string s = "o";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("o");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("o");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }

        }//same as btnj

        private void btnP_Click(object sender, EventArgs e)
        {
            btnP.Visible = false;
            string s = "p";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("p");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("p");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj

        private void btnQ_Click(object sender, EventArgs e)
        {
            btnQ.Visible = false;
            string s = "q";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("q");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("q");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj

        private void btnR_Click(object sender, EventArgs e)
        {
            btnR.Visible = false;
            string s = "r";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("r");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("e");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj

        private void btnT_Click(object sender, EventArgs e)
        {
            btnT.Visible = false;
            string s = "t";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("t");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("t");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj

        private void btnV_Click(object sender, EventArgs e)
        {
            btnV.Visible = false;
            string s = "v";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("v");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("v");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj

        private void btnW_Click(object sender, EventArgs e)
        {
            btnW.Visible = false;
            string s = "w";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("w");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("w");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj

        private void btnX_Click(object sender, EventArgs e)
        {
            btnX.Visible = false;
            string s = "x";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("x");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("x");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj

        private void btnY_Click(object sender, EventArgs e)
        {
            btnY.Visible = false;
            string s = "y";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("y");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("y");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj

        private void btnZ_Click(object sender, EventArgs e)
        {
            btnZ.Visible = false;
            string s = "z";
            string name = lblHA.Text;
            string In = s;

            int innit = name.IndexOf(In);
            string nn = lblAnswer.Text;

            if (innit > -1)
            {
                ryt("z");
                string replace = nn.Remove(innit, 1).Insert(innit, In);
                lblAnswer.Text = replace;

                int src = 10;
                int cou = Convert.ToInt32(totScore.Text);
                int result = src + cou;
                totScore.Text = Convert.ToString(result);
                if (lblAnswer.Text == lblHA.Text)
                {
                    lblWinMessage.Visible = true;
                }
            }

            else
            {
                wrong("z");
                int src = 1;
                int cou = Convert.ToInt32(lblWrong.Text);
                int result = cou + src;
                lblWrong.Text = Convert.ToString(result);



                if (cou >= 3)
                {
                    lblLostMessage.Visible = true;
                }
            }
        }//same as btnj
        private void button1_Click_2(object sender, EventArgs e)//replay button
        {
            /*
             when the button btnJ is clicked, it checks if the letter “j” is in the text of the label lblHA
             If it is, it replaces the corresponding character in the text of the label lblAnswer with “j”,
             increments the score, and checks if the user has won. If “j” is not in the text of lblHA, it
             increments the count of wrong answers and checks if the user has lost. The button btnJ is
             hidden after it’s clicked.
             */

            btnStart.Visible = true;
            lblWinMessage.Visible = false;
            lblLostMessage.Visible = false;
            lblAnswer.Visible = true;
            btnA.Visible = true;
            btnB.Visible = true;
            btnC.Visible = true;
            btnD.Visible = true;
            btnE.Visible = true;
            btnF.Visible = true;
            btnG.Visible = true;
            btnH.Visible = true;
            btnI.Visible = true;
            btnJ.Visible = true;
            btnK.Visible = true;
            btnL.Visible = true;
            btnM.Visible = true;
            btn.Visible = true;
            btnO.Visible = true;
            btnP.Visible = true;
            btnQ.Visible = true;
            btnR.Visible = true;
            btnS.Visible = true;
            btnT.Visible = true;
            btnU.Visible = true;
            btnV.Visible = true;
            btnW.Visible = true;
            btnQ.Visible = true;
            btnY.Visible = true;
            btnZ.Visible = true;
            btnX.Visible = true;
            lblWrong.Text = "00";
            totScore.Text = "00";
            lblStart.Visible = true;
            lblAnswer.Visible = true;
            lbxHint.Visible = true;
            lblAnswer.Text = "push start";
        }

        private void button2_Click_1(object sender, EventArgs e)//Exit
        {
            Application.Exit();//a method used to stop running the current application
        }

        private void lblAnsJ_Click(object sender, EventArgs e)
        {

        }

        static void wrong(string e) 
        {
          
            List<string> wrong = new List<string>();// This line creates a new list of strings named wrong.
            wrong.Add(e);//This line adds the string e to the wrong list.
            String[] str = wrong.ToArray();//This line converts the wrong list to an array and assigns it to the str variable.
            wrong.Sort();

        }

        static void ryt(string e)
        {
            List<string> ryt = new List<string>();// This line creates a new list of strings named ryt.
            ryt.Add(e);//This line adds the string e to the ryt list.
            String[] str = ryt.ToArray();//This line converts the ryt list to an array and assigns it to the str variable.
            ryt.Sort();


        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            string name = arrray();//This line calls a method named arrray (assuming it’s defined somewhere else in your code) that returns a string. The returned string is assigned to the variable name.
            lblHA.Text = name;//This line sets the text of the label lblHA to the value of name
            string newname = name;//This line declares a string variable newname and assigns it the value of name.
            int length = name.Length;// This line declares an integer variable length and assigns it the length of name.
            string nn = "";//This line declares a string variable nn and initializes it to an empty string.
            for (int i = 1; i <= length; i++)// This loop runs length times, each time appending a “*” to nn. So, if name was “hello”, nn would become “*****”.
            {

                nn += "*";
            }

            lblAnswer.Text = nn;//This line sets the text of the label lblAnswer to the value of nn.
            lblAnswer.Visible = true;// This line makes the label lblAnswer visible.
            //These lines hide the group box gbxListOfWords, and the labels lblStart and btnStart.
            gbxListOfWords.Visible = false;
            lblStart.Visible = false;
            btnStart.Visible = false;
            //So, when this code is run, it gets a string from the arrray method, displays it in the lblHA label, creates a string of asterisks of the same length, displays it in the lblAnswer label, and hides the group box and two labels
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            lbxHint.Visible = true;
        }

        public string arrray()
        {
            Random random = new Random();//This line creates a new instance of the Random class, which can be used to generate random numbers

            string[] array = { "equip", "spend", "absolutize", "impound", "market", "sea", "personal", "minute", "gold", "policy" };
            //This line declares an array of strings named array and initializes it with ten words.
            int i = random.Next(0, 10);//This line generates a random integer between 0 and 9 (inclusive) and assigns it to the variable i

            return array[i];//his line returns the string at index i in the array
            //So, when this method is called, it returns a random word from the array. This could be used, to select a random word for a word guessing game
        }


        private void lblAnswer_Click(object sender, EventArgs e)
        {

        }


    }
}

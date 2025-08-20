using System.Drawing;
using System;
using System.Security.Policy;

namespace курсова
{
    public partial class Form1 : Form
    {
        public static bool QuickSortButton = false;
        public static bool HeapSortButton = false;
        public static bool SmoothSortButton = false;
        public static bool IntroSortButton = false;
        public static bool GenerateButton = false;


        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (QuickSortButton == false)
            {
                button1.BackColor = Color.ForestGreen;
                button1.ForeColor = Color.WhiteSmoke;
                QuickSortButton = true;
            }
            else
            {
                button1.BackColor = Color.WhiteSmoke;
                button1.ForeColor = Color.Black;
                QuickSortButton = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (HeapSortButton == false)
            {
                button2.BackColor = Color.ForestGreen;
                button2.ForeColor = Color.WhiteSmoke;
                HeapSortButton = true;
            }
            else
            {
                button2.BackColor = Color.WhiteSmoke;
                button2.ForeColor = Color.Black;
                HeapSortButton = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (SmoothSortButton == false)
            {
                button3.BackColor = Color.ForestGreen;
                button3.ForeColor = Color.WhiteSmoke;
                SmoothSortButton = true;
            }
            else
            {
                button3.BackColor = Color.WhiteSmoke;
                button3.ForeColor = Color.Black;
                SmoothSortButton = false;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (!IntroSortButton)
            {
                button4.BackColor = Color.ForestGreen;
                button4.ForeColor = Color.WhiteSmoke;
                IntroSortButton = true;
            }
            else
            {
                button4.BackColor = Color.WhiteSmoke;
                button4.ForeColor = Color.Black;
                IntroSortButton = false;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (QuickSortButton == false && HeapSortButton == false && SmoothSortButton == false && IntroSortButton == false)
            {
                label1.Text = "!Ви не вибрали метод сортування!";
                return;
            }
            else
            {
                label1.Text = "";
            }

            if (Program.size > 50000 || Program.size < 100)
            {
                label3.Text = "!число є поза заданого відрізку або зовсім не задано!";
            }
            else if (GenerateButton)
            {
                label3.Text = "";

                Program.SortMenager();

                if (QuickSortButton)
                {
                    label6.Text += $"{Program.results[0]} \n";
                }
                if (HeapSortButton)
                {
                    label6.Text += $"{Program.results[1]} \n";
                }
                if (SmoothSortButton)
                {
                    label6.Text += $"{Program.results[2]} \n";
                }
                if (IntroSortButton)
                {
                    label6.Text += $"{Program.results[3]} \n";
                }

                Program.Lines[5] = label6.Text;
                Program.FileManeger();
            }
            else if(!GenerateButton)
            {
                label3.Text = "!Ще не згенеровано масив!";
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            label6.Text = "";

            if(textBox1 != null)
            {
                Program.SetSize(Convert.ToInt32(textBox1.Text));
                if (Program.size < 100 || Program.size > 50000)
                {
                    GenerateButton = false;
                    label3.Text = "!число є поза заданого відрізку!";
                    label5.Visible = false;
                    label6.Text = "";
                }
                else
                {
                    GenerateButton = true;
                    Program.GenerateRandomArray(Program.size);
                    label5.Visible = true;
                }
            }
            else
            {
                GenerateButton = false;
                label3.Text = "!розмір не заданий!";
                label5.Visible = false;
                label6.Text = "";
            }
        }
    }
}

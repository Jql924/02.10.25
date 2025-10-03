using System;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace LabelClickExample
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Меняем текст при клике
            if (label1.Text == "Нажми меня")
                label1.Text = "Текст изменён!";
            else
                label1.Text = "Нажми меня";
        }
    }
}
    
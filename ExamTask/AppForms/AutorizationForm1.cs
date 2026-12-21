using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExamTask.AppForms
{
    public partial class AutorizationForm1 : Form
    {
        public AutorizationForm1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (LogintextBox1 != null)
                {
                    var user = Program.context.Users.First(p => p.Login == LogintextBox1.Text);
                    if (user != null)
                    {
                        MainForm mainForm = new MainForm(user);
                        this.Hide();
                        mainForm.ShowDialog();
                        this.Show();
                        
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            this.Hide();
            mainForm.ShowDialog();
            this.Show();
        }
    }
}

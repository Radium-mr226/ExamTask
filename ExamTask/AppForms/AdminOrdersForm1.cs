using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExamTask.Models;
using ExamTask.CustomUserControl;

namespace ExamTask.AppForms
{
    public partial class AdminOrdersForm1 : Form
    {
        Users user;
        public AdminOrdersForm1(Users us)
        {
            InitializeComponent();
            user = us;
            
            FillFields();
        }

        public void FillFields()
        {
            flowLayoutPanel1.Controls.Clear();
            var orders = Program.context.Orders.ToList();
            foreach (var item in orders)
            {
                OrdersUserControl ord = new OrdersUserControl(item, user);
                flowLayoutPanel1.Controls.Add(ord);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

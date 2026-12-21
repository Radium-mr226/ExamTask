using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExamTask.AppForms;
using ExamTask.Models;

namespace ExamTask.CustomUserControl
{
    public partial class OrdersUserControl : UserControl
    {
        Orders order;
        Users user;
        public OrdersUserControl(Orders ord, Users us)
        {
            InitializeComponent();
            order = ord;
            user = us;
        }

        private void OrdersUserControl_Load(object sender, EventArgs e)
        {
            if(user.RoleId == 2)
            {
                button2.Visible = false;
                button1.Text = "Посмотреть";

            }
            else
            {
                button2.Visible = true;
            }
            OrderIdlabel.Text = "Закакз номер : " + order.Id.ToString();
            UserLabel.Text = "Пользователь : " + order.Users.Login.ToString();
            Quantitylabel.Text = "Количество товаров : " + order.OrderItems.Count.ToString();
            Costlabel.Text = "Общая стоимость : " + order.OrderItems.Sum(p => p.Quantity * p.Products.Price).ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OrderForm1 orderForm1 = new OrderForm1(order, user);
            orderForm1.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Program.context.OrderItems.RemoveRange(order.OrderItems);
            Program.context.Orders.Remove(order);
            Program.context.SaveChanges();
            AdminOrdersForm1 adminOrdersForm1 = this.FindForm() as AdminOrdersForm1;
            adminOrdersForm1.FillFields();
        }
    }
}

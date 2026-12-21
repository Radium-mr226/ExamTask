using ExamTask.CustomClasses;
using ExamTask.CustomUserControl;
using ExamTask.Models;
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
    public partial class OrderForm1 : Form
    {
        Users user;
        Orders order;
        int type;
        public OrderForm1(Users us)
        {
            InitializeComponent();
            user = us;
            nameLabel.Text = user.LastName + " " + user.FirstName + " " + user.MiddleName;
            if (user.RoleId == 3 || user.RoleId == 2)
                comboBox1.Visible = false;
            type = 1;
            FillFields();
        }

        public OrderForm1(Orders ord, Users us)
        {
            InitializeComponent();
            order = ord;
            user = us;
            nameLabel.Text = user.LastName + " " + user.FirstName + " " + user.MiddleName;
            if (user.RoleId == 3 || user.RoleId == 2)
                comboBox1.Visible = false;

            type = 0;
            FillFieldsOrder();
        }

        private void FillFieldsOrder()
        {
            var orderItems = Program.context.OrderItems.Where(p => p.OrderId == order.Id).ToList();
            foreach (var it in orderItems)
            {
                var item = Program.context.Products.First(p => p.Id == it.ProductId);
                if (item != null)
                {
                    flowLayoutPanel1.Controls.Add(new ItemUserControl(item, it, user));
                }
            }
            var users = Program.context.Users
                .ToList()
                .Select(u => new
                {
                    u.Id,
                    FullName = u.LastName + " " + u.FirstName + " " + u.MiddleName
                })
                .OrderBy(u => u.FullName)
                .ToList();
            comboBox1.DisplayMember = "FullName";
            comboBox1.ValueMember = "Id";
            comboBox1.DataSource = users;
            comboBox1.SelectedValue = Program.context.Orders.First(p => p.Id == order.Id).UserId;
        }

        private void FillFields()
        {
            foreach (var it in OrderStorage.Items)
            {
                var item = Program.context.Products.First(p => p.Id == it.id_product);
                if (item != null)
                {
                    flowLayoutPanel1.Controls.Add(new ItemUserControl(item, it, user));
                }
            }
            var users = Program.context.Users
                .ToList()
                .Select(u => new
                {
                    u.Id,
                    FullName = u.LastName + " " + u.FirstName + " " + u.MiddleName
                })
                .OrderBy(u => u.FullName)
                .ToList();

            comboBox1.DisplayMember = "FullName";
            comboBox1.ValueMember = "Id";
            comboBox1.DataSource = users;
            comboBox1.SelectedValue = user.Id;

        }
        public void RefillFields()
        {
            flowLayoutPanel1.Controls.Clear();
            if (type == 0)
                FillFieldsOrder();
            else
                FillFields();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                ConfirmOrder(Convert.ToInt32(comboBox1.SelectedValue));
                OrderStorage.Items.Clear();
                MessageBox.Show("Заказ оформлен.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (this.Owner is MainForm mainForm)
                    mainForm.RefillList();
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void ConfirmOrder(int userId)
        {
            using (var transaction = Program.context.Database.BeginTransaction())
            {
                try
                {
                    Orders order = new Orders
                    {
                        OrderDate = DateTime.Today,
                        UserId = userId
                    };

                    Program.context.Orders.Add(order);
                    Program.context.SaveChanges();   

                    foreach (OrderItem item in OrderStorage.Items)
                    {
                        int productId = item.id_product;
                        int sizeId = item.id_size;

                        var stock = Program.context.StockItems
                            .First(s => s.ProductId == productId && s.SizeId == sizeId);

                        if (stock.AvailableQuantity < item.quantity)
                        {
                            throw new InvalidOperationException(
                                "Товара «" + item.product_name + "» в выбранном размере осталось меньше, чем в заказе. " +
                                "Уменьшите количество и подтвердите заказ ещё раз.");
                        }

                        stock.AvailableQuantity -= item.quantity;

                        Program.context.OrderItems.Add(new OrderItems
                        {
                            OrderId = order.Id,
                            ProductId = productId,
                            SizeId = sizeId,
                            Quantity = item.quantity,
                            UnitPrice = (int)Math.Round(item.price_per_one)
                        });
                    }

                    Program.context.SaveChanges();
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

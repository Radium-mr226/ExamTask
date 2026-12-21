using ExamTask.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExamTask.AppForms;
using ExamTask.CustomClasses;

namespace ExamTask.CustomUserControl
{
    public partial class ItemUserControl : UserControl
    {
        Products item;
        int type;
        OrderItem itemOrder;
        OrderItems orderItem;
        Users user;
        public ItemUserControl(Products it, Users us)
        {
            InitializeComponent();
            item = it;
            user = us;
            type = 1;
            FillFields();
            
        }

        public ItemUserControl(Products it, OrderItem ord, Users us)
        {
            InitializeComponent();
            item = it;
            type = 0;
            itemOrder = ord;
            user = us;
            FillFields();
            
        }
        public ItemUserControl(Products it, OrderItems ord, Users us)
        {
            InitializeComponent();
            item = it;
            type = 2;
            orderItem = ord;
            user = us;
            FillFieldsOrder();
            
        }

        private void FillFieldsOrder()
        {
            if (user.RoleId == 2 || user == null)
            {
                button1.Visible = false;
            }
            var stocks = Program.context.StockItems.Where(p => p.ProductId == item.Id).Sum(p => p.AvailableQuantity);
            Namelabel.Text = item.Purposes.Name.ToString() + " | " + item.Name.ToString();
            CategoryLabel.Text = item.Categories.Name.ToString();
            Costlabel.Text = calcPrice().ToString();
            Fabriclabel.Text = item.Manufacturers.Name.ToString();
            ShowItemImage(item.Image);
            if (stocks <= 3)
                this.BackColor = Color.Pink;

            
            else
            {
                button1.Text = "Удалить";
                Quantitylabel.Text = orderItem.Quantity.ToString();
            }
        }

        private void FillFields()
        {
            if (user == null)
            {
                button1.Visible = false;
            }
            var stocks = Program.context.StockItems.Where(p => p.ProductId == item.Id).Sum(p => p.AvailableQuantity);
            Namelabel.Text = item.Purposes.Name.ToString() + " | " + item.Name.ToString();
            CategoryLabel.Text = item.Categories.Name.ToString();
            Costlabel.Text = calcPrice().ToString();
            Fabriclabel.Text = item.Manufacturers.Name.ToString();
            ShowItemImage(item.Image);
            if (stocks <=3)
                this.BackColor = Color.Pink;

            if (type == 1)
            {
                button1.Text = "Подробнее";
                Quantitylabel.Text = stocks.ToString();

            }
            else
            {
                button1.Text = "Удалить";
                Quantitylabel.Text = itemOrder.quantity.ToString();
            }
        }
        private void ShowItemImage(string imageFileName)
        {
            string folder = Path.Combine(Application.StartupPath, "Images");
            string path = Path.Combine(folder, imageFileName ?? "");

            if (string.IsNullOrWhiteSpace(imageFileName) || !File.Exists(path))
            {
                path = Path.Combine(folder, "picture.png");
            }

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Image = Image.FromFile(path);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (type == 1)
            {
                ProductForm1 productForm = new ProductForm1(item);
                productForm.ShowDialog();
                MainForm mainForm = this.FindForm() as MainForm;
                mainForm.RefillList();
            }
            else
            {
                if (type == 2)
                {
                    Program.context.OrderItems.Remove(orderItem);
                    Program.context.SaveChanges();
                }
                else
                {
                    OrderStorage.Items.Remove(itemOrder);                   
                }
                
                
                OrderForm1 orderForm1 = this.FindForm() as OrderForm1;
                orderForm1.RefillFields();
            }
        }
        private decimal calcPrice()
        {
            DateTime firstDayThisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTime firstDayLastMonth = firstDayThisMonth.AddMonths(-1);

            var it = Program.context.OrderItems.Any(item =>
                item.ProductId == item.Id
                && item.Orders.OrderDate >= firstDayLastMonth
                && item.Orders.OrderDate < firstDayThisMonth);

            decimal price = item.Price;

            if (!it)
            {
                price = price * 0.75m;
            }
            return price;
        }

        
    }
}

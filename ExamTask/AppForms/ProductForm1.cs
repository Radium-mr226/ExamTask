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
using System.Web;
using System.Windows.Forms;
using ExamTask.CustomClasses;
using ExamTask.CustomUserControl;

namespace ExamTask.AppForms
{
    public partial class ProductForm1 : Form
    {
        Products item;
        public ProductForm1(Products it)
        {
            InitializeComponent();
            item = it;
            FillFields();
        }

        private void FillFields()
        {
            ShowItemImage(item.Image);
            Namelabel9.Text = item.Name;
            Fabriclabel10.Text = item.Manufacturers.Name;
            CategoryLabel.Text = item.Categories.Name;
            Pricelabel12.Text = calcPrice().ToString();
            Purposelabel13.Text = item.Purposes.Name;
            descriptionLabel14.Text = item.Description;
            string size = "";
            var siz = Program.context.StockItems.Where(p=> p.ProductId == item.Id).ToList();
            foreach (var it in siz)
            {
                size += it.Sizes.FrameSize.ToString() + ", ";
            }
            sizeslabel15.Text = size;
            int productId = item.Id;

            var sizes = Program.context.StockItems
                .Where(s => s.ProductId == productId && s.AvailableQuantity > 0)
                .Select(s => new { s.SizeId, s.Sizes.FrameSize, s.AvailableQuantity })
                .ToList()
                .Select(s => new
                {
                    s.SizeId,
                    Text = s.FrameSize + " — " + s.AvailableQuantity + " шт."
                })
                .ToList();

            SizescomboBox1.DisplayMember = "Text";
            SizescomboBox1.ValueMember = "SizeId";
            SizescomboBox1.DataSource = sizes;
            SizescomboBox1.SelectedIndex = 0;
            if (sizes.Count > 0)
            {
                SizescomboBox1.SelectedIndex = 0;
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

            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.Image = Image.FromFile(path);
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

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SizescomboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        
            // Пока список заполняется или ничего не выбрано, считать нечего
            if (SizescomboBox1.SelectedValue == null)
            {
                return;
            }

            int sizeId = Convert.ToInt32(SizescomboBox1.SelectedValue);
            int productId = item.Id;

            var stock = Program.context.StockItems
                .Where(s => s.ProductId == productId && s.SizeId == sizeId)
                .FirstOrDefault();

            if (stock == null)
            {
                return;
            }

            quantityNumericUpDown1.Minimum = 1;
            quantityNumericUpDown1.Maximum = stock.AvailableQuantity;
            quantityNumericUpDown1.Value = 1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int sizeId = Convert.ToInt32(SizescomboBox1.SelectedValue);
            int quantity = (int)quantityNumericUpDown1.Value;

            OrderItem existing = OrderStorage.Items
                .FirstOrDefault(o => o.id_product == item.Id && o.id_size == sizeId);

            if (existing != null)
            {
                existing.quantity += quantity;
            }
            else
            {
                OrderStorage.Items.Add(new OrderItem
                {
                    id_product = item.Id,
                    product_name = item.Name,
                    id_product_fabric = item.ManufacturerId,
                    id_size = sizeId,
                    quantity = quantity,
                    price_per_one = calcPrice()
                });
            }
            MessageBox.Show("Товар добавлен в заказ");
            this.Close();
        }
    }
}

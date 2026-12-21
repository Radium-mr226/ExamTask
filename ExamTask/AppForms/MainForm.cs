using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExamTask.CustomUserControl;
using ExamTask.Models;

namespace ExamTask.AppForms
{
    public partial class MainForm : Form
    {
        Users user;
        int role;
        public MainForm()
        {
            InitializeComponent();
            FillComboBoxes();
            user = null;
            button2.Visible = false;
            button3.Visible = false;
            SortcomboBox1.Visible = false;
            searchtextBox1.Visible = false;
            FillFields();
        }

        public MainForm(Users us)
        {
            InitializeComponent();
            FillComboBoxes();
            user = us;
            FillComboBoxes();
            if (user.RoleId == 1) role = 1;
            else if (user.RoleId == 2) role = 2;
            else
            {
                role = 3;
                button2.Visible = false;
            }
            nameLabel.Text = user.LastName + " " + user.FirstName + " " + user.MiddleName;
            FillFields();
        }

        private void FillComboBoxes()
        {
            var categories = Program.context.Categories.ToList();
            categories.Insert(0, new Categories { Name = "Выберите категорию" });

            CategorycomboBox1.DataSource = categories;
            CategorycomboBox1.DisplayMember = "Name";
            CategorycomboBox1.ValueMember = "Id";
            CategorycomboBox1.SelectedIndex = 0;
            SortcomboBox1.SelectedIndex = 0;

        }
        private void FillFields()
        {
            var items = Program.context.Products.ToList();
            foreach (var item in items)
            {
                flowLayoutPanel1.Controls.Add(new ItemUserControl(item, user));
            }
        }

        public void RefillList()
        {
            flowLayoutPanel1.Controls.Clear();
            FillFields();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void searchtextBox1_TextChanged(object sender, EventArgs e)
        {
            FilterList();
        }

        private void FilterList()
        {
            try
            {
                var Filter = Program.context.Products.ToList();
                flowLayoutPanel1.Controls.Clear();

                string text = searchtextBox1.Text.Trim().ToLower();
                if (searchtextBox1.Text != null)
                {
                    Filter = Program.context.Products.Where(p => p.Name.ToLower().Contains(searchtextBox1.Text) || p.Purposes.Name.ToLower().Contains(searchtextBox1.Text)).ToList();
                }

                if (CategorycomboBox1.SelectedIndex != 0)
                {
                    Filter = Filter.Where(p => p.CategoryId == (int)CategorycomboBox1.SelectedValue).ToList();
                }

                if (SortcomboBox1.SelectedIndex != 0)
                {
                    if (SortcomboBox1.SelectedIndex == 1)
                    {
                        Filter = Filter.OrderBy(p=>p.Price).ToList();
                    }
                    else
                    {
                        Filter = Filter.OrderByDescending(p=>p.Price).ToList();
                    }
                }

                foreach (var item in Filter)
                {
                    flowLayoutPanel1.Controls.Add(new ItemUserControl(item, user));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CategorycomboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterList();
        }

        private void SortcomboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterList();   
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OrderForm1 orderForm1 = new OrderForm1(user);
            orderForm1.ShowDialog(this);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AdminOrdersForm1 adminOrdersForm1 = new AdminOrdersForm1(user);
            adminOrdersForm1.ShowDialog();
        }
    }
}

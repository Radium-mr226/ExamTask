namespace ExamTask.CustomUserControl
{
    partial class ItemUserControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.Namelabel = new System.Windows.Forms.Label();
            this.CategoryLabel = new System.Windows.Forms.Label();
            this.Quantitylabel = new System.Windows.Forms.Label();
            this.Fabriclabel = new System.Windows.Forms.Label();
            this.Costlabel = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.Fabriclabel = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Namelabel
            // 
            this.Namelabel.AutoSize = true;
            this.Namelabel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Namelabel.Location = new System.Drawing.Point(307, 23);
            this.Namelabel.Name = "Namelabel";
            this.Namelabel.Size = new System.Drawing.Size(155, 28);
            this.Namelabel.TabIndex = 1;
            this.Namelabel.Text = "Наименование";
            // 
            // CategoryLabel
            // 
            this.CategoryLabel.AutoSize = true;
            this.CategoryLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CategoryLabel.Location = new System.Drawing.Point(307, 70);
            this.CategoryLabel.Name = "CategoryLabel";
            this.CategoryLabel.Size = new System.Drawing.Size(106, 28);
            this.CategoryLabel.TabIndex = 2;
            this.CategoryLabel.Text = "Категория";
            // 
            // Quantitylabel
            // 
            this.Quantitylabel.AutoSize = true;
            this.Quantitylabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Quantitylabel.Location = new System.Drawing.Point(307, 112);
            this.Quantitylabel.Name = "Quantitylabel";
            this.Quantitylabel.Size = new System.Drawing.Size(120, 28);
            this.Quantitylabel.TabIndex = 3;
            this.Quantitylabel.Text = "Количество";
            // 
            // Fabriclabel
            // 
            this.Fabriclabel.AutoSize = true;
            this.Fabriclabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Fabriclabel.Location = new System.Drawing.Point(307, 154);
            this.Fabriclabel.Name = "Fabriclabel";
            this.Fabriclabel.Size = new System.Drawing.Size(145, 28);
            this.Fabriclabel.TabIndex = 4;
            this.Fabriclabel.Text = "Производство";
            // 
            // Costlabel
            // 
            this.Costlabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Costlabel.Location = new System.Drawing.Point(987, 23);
            this.Costlabel.Name = "Costlabel";
            this.Costlabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Costlabel.Size = new System.Drawing.Size(131, 28);
            this.Costlabel.TabIndex = 5;
            this.Costlabel.Text = "Цена";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(106)))), ((int)(((byte)(44)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Default;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(908, 142);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(216, 42);
            this.button1.TabIndex = 6;
            this.button1.Text = "подробнее";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Fabriclabel
            // 
            this.Fabriclabel.AutoSize = true;
            this.Fabriclabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Fabriclabel.Location = new System.Drawing.Point(307, 154);
            this.Fabriclabel.Name = "Fabriclabel";
            this.Fabriclabel.Size = new System.Drawing.Size(145, 28);
            this.Fabriclabel.TabIndex = 4;
            this.Fabriclabel.Text = "Производство";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(23, 23);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(255, 159);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // ItemUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Costlabel);
            this.Controls.Add(this.Fabriclabel);
            this.Controls.Add(this.Quantitylabel);
            this.Controls.Add(this.CategoryLabel);
            this.Controls.Add(this.Namelabel);
            this.Controls.Add(this.pictureBox1);
            this.Name = "ItemUserControl";
            this.Padding = new System.Windows.Forms.Padding(20);
            this.Size = new System.Drawing.Size(1147, 207);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label Namelabel;
        private System.Windows.Forms.Label CategoryLabel;
        private System.Windows.Forms.Label Quantitylabel;
        private System.Windows.Forms.Label Fabriclabel;
        private System.Windows.Forms.Label Costlabel;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label Fabriclabel;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

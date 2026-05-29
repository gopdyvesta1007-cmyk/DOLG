namespace FlowerShop
{
    partial class ProductsTable
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.titleLabel = new System.Windows.Forms.Label();
            this.pRODUCTSDataGridView = new System.Windows.Forms.DataGridView();
            this.sortLabel = new System.Windows.Forms.Label();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.groupBox = new System.Windows.Forms.GroupBox();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.nameLabel = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.critLabel = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pRODUCTSDataGridView)).BeginInit();
            this.groupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
            this.titleLabel.Location = new System.Drawing.Point(0, 5);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(820, 35);
            this.titleLabel.Text = "Цветы (Табличный вид)";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pRODUCTSDataGridView
            // 
            this.pRODUCTSDataGridView.AllowUserToAddRows = false;
            this.pRODUCTSDataGridView.Location = new System.Drawing.Point(15, 50);
            this.pRODUCTSDataGridView.Name = "pRODUCTSDataGridView";
            this.pRODUCTSDataGridView.ReadOnly = true;
            this.pRODUCTSDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.pRODUCTSDataGridView.Size = new System.Drawing.Size(560, 380);
            this.pRODUCTSDataGridView.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.pRODUCTSDataGridView_DataBindingComplete);
            // 
            // sortLabel
            // 
            this.sortLabel.AutoSize = true;
            this.sortLabel.Location = new System.Drawing.Point(595, 50);
            this.sortLabel.Name = "sortLabel";
            this.sortLabel.Text = "Поле для сортировки";
            // 
            // listBox1
            // 
            this.listBox1.Location = new System.Drawing.Point(595, 70);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(200, 95);
            this.listBox1.Items.AddRange(new object[] { "Наименование", "Цена", "Оценка", "Описание", "Товарная группа" });
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // groupBox
            // 
            this.groupBox.Controls.Add(this.radioButton1);
            this.groupBox.Controls.Add(this.radioButton2);
            this.groupBox.Location = new System.Drawing.Point(595, 170);
            this.groupBox.Name = "groupBox";
            this.groupBox.Size = new System.Drawing.Size(200, 80);
            this.groupBox.Text = "Сортировка";
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Location = new System.Drawing.Point(10, 20);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "По возрастанию";
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(10, 45);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Text = "По убыванию";
            // 
            // button1 (Сортировать)
            // 
            this.button1.Enabled = false;
            this.button1.Location = new System.Drawing.Point(595, 255);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(200, 28);
            this.button1.Text = "Сортировать";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new System.Drawing.Point(595, 290);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Text = "Наименование";
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Location = new System.Drawing.Point(595, 310);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(200, 21);
            // 
            // button2 (Фильтровать)
            // 
            this.button2.Location = new System.Drawing.Point(595, 338);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(95, 28);
            this.button2.Text = "Фильтровать";
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3 (Показать все)
            // 
            this.button3.Location = new System.Drawing.Point(700, 338);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(95, 28);
            this.button3.Text = "Показать все";
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // critLabel
            // 
            this.critLabel.AutoSize = true;
            this.critLabel.Location = new System.Drawing.Point(595, 375);
            this.critLabel.Name = "critLabel";
            this.critLabel.Text = "Критерий";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(595, 395);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(200, 20);
            // 
            // button4 (Найти)
            // 
            this.button4.Location = new System.Drawing.Point(595, 420);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(95, 28);
            this.button4.Text = "Найти";
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5 (Закрыть)
            // 
            this.button5.Location = new System.Drawing.Point(700, 420);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(95, 28);
            this.button5.Text = "Закрыть";
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // ProductsTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 460);
            this.Controls.Add(this.pRODUCTSDataGridView);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.sortLabel);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.groupBox);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.critLabel);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductsTable";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Цветы (Табличный вид)";
            this.Load += new System.EventHandler(this.ProductsTable_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pRODUCTSDataGridView)).EndInit();
            this.groupBox.ResumeLayout(false);
            this.groupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.DataGridView pRODUCTSDataGridView;
        private System.Windows.Forms.Label sortLabel;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.GroupBox groupBox;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label critLabel;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
    }
}
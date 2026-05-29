namespace FlowerShop
{
    partial class Products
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
            this.nameLabel = new System.Windows.Forms.Label();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.priceLabel = new System.Windows.Forms.Label();
            this.ratingLabel = new System.Windows.Forms.Label();
            this.catalogLabel = new System.Windows.Forms.Label();
            this.nameBox = new System.Windows.Forms.TextBox();
            this.descriptionBox = new System.Windows.Forms.TextBox();
            this.priceBox = new System.Windows.Forms.MaskedTextBox();
            this.ratingBox = new System.Windows.Forms.MaskedTextBox();
            this.catalogCombo = new System.Windows.Forms.ComboBox();
            this.firstButton = new System.Windows.Forms.Button();
            this.prevButton = new System.Windows.Forms.Button();
            this.nextButton = new System.Windows.Forms.Button();
            this.lastButton = new System.Windows.Forms.Button();
            this.addButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.tableViewButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
            this.titleLabel.Location = new System.Drawing.Point(0, 10);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(440, 35);
            this.titleLabel.Text = "Цветы (Товары)";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new System.Drawing.Point(20, 63);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Text = "Наименование";
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Location = new System.Drawing.Point(20, 93);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Text = "Описание";
            // 
            // priceLabel
            // 
            this.priceLabel.AutoSize = true;
            this.priceLabel.Location = new System.Drawing.Point(20, 123);
            this.priceLabel.Name = "priceLabel";
            this.priceLabel.Text = "Цена";
            // 
            // ratingLabel
            // 
            this.ratingLabel.AutoSize = true;
            this.ratingLabel.Location = new System.Drawing.Point(20, 153);
            this.ratingLabel.Name = "ratingLabel";
            this.ratingLabel.Text = "Оценка";
            // 
            // catalogLabel
            // 
            this.catalogLabel.AutoSize = true;
            this.catalogLabel.Location = new System.Drawing.Point(20, 183);
            this.catalogLabel.Name = "catalogLabel";
            this.catalogLabel.Text = "Группа цветов";
            // 
            // nameBox
            // 
            this.nameBox.Location = new System.Drawing.Point(160, 60);
            this.nameBox.Name = "nameBox";
            this.nameBox.Size = new System.Drawing.Size(240, 20);
            // 
            // descriptionBox
            // 
            this.descriptionBox.Location = new System.Drawing.Point(160, 90);
            this.descriptionBox.Name = "descriptionBox";
            this.descriptionBox.Size = new System.Drawing.Size(240, 20);
            // 
            // priceBox
            // 
            this.priceBox.Location = new System.Drawing.Point(160, 120);
            this.priceBox.Mask = "99990.00";
            this.priceBox.Name = "priceBox";
            this.priceBox.Size = new System.Drawing.Size(240, 20);
            // 
            // ratingBox
            // 
            this.ratingBox.Location = new System.Drawing.Point(160, 150);
            this.ratingBox.Mask = "0.0";
            this.ratingBox.Name = "ratingBox";
            this.ratingBox.Size = new System.Drawing.Size(240, 20);
            // 
            // catalogCombo
            // 
            this.catalogCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.catalogCombo.Location = new System.Drawing.Point(160, 180);
            this.catalogCombo.Name = "catalogCombo";
            this.catalogCombo.Size = new System.Drawing.Size(240, 21);
            // 
            // firstButton
            // 
            this.firstButton.Location = new System.Drawing.Point(20, 220);
            this.firstButton.Name = "firstButton";
            this.firstButton.Size = new System.Drawing.Size(90, 28);
            this.firstButton.Text = "Первая";
            this.firstButton.Click += new System.EventHandler(this.firstButton_Click);
            // 
            // prevButton
            // 
            this.prevButton.Location = new System.Drawing.Point(120, 220);
            this.prevButton.Name = "prevButton";
            this.prevButton.Size = new System.Drawing.Size(90, 28);
            this.prevButton.Text = "Предыдущая";
            this.prevButton.Click += new System.EventHandler(this.prevButton_Click);
            // 
            // nextButton
            // 
            this.nextButton.Location = new System.Drawing.Point(220, 220);
            this.nextButton.Name = "nextButton";
            this.nextButton.Size = new System.Drawing.Size(90, 28);
            this.nextButton.Text = "Следующая";
            this.nextButton.Click += new System.EventHandler(this.nextButton_Click);
            // 
            // lastButton
            // 
            this.lastButton.Location = new System.Drawing.Point(320, 220);
            this.lastButton.Name = "lastButton";
            this.lastButton.Size = new System.Drawing.Size(90, 28);
            this.lastButton.Text = "Последняя";
            this.lastButton.Click += new System.EventHandler(this.lastButton_Click);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(20, 255);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(90, 28);
            this.addButton.Text = "Добавить";
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(120, 255);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(90, 28);
            this.deleteButton.Text = "Удалить";
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(220, 255);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(90, 28);
            this.saveButton.Text = "Сохранить";
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // tableViewButton
            // 
            this.tableViewButton.Location = new System.Drawing.Point(20, 300);
            this.tableViewButton.Name = "tableViewButton";
            this.tableViewButton.Size = new System.Drawing.Size(400, 35);
            this.tableViewButton.Text = "Табличный вид";
            this.tableViewButton.Click += new System.EventHandler(this.tableViewButton_Click);
            // 
            // Products
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(440, 360);
            this.Controls.Add(this.nameBox);
            this.Controls.Add(this.descriptionBox);
            this.Controls.Add(this.priceBox);
            this.Controls.Add(this.ratingBox);
            this.Controls.Add(this.catalogCombo);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.priceLabel);
            this.Controls.Add(this.ratingLabel);
            this.Controls.Add(this.catalogLabel);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.firstButton);
            this.Controls.Add(this.prevButton);
            this.Controls.Add(this.nextButton);
            this.Controls.Add(this.lastButton);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.deleteButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.tableViewButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Products";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Цветы (Товары)";
            this.Load += new System.EventHandler(this.Products_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Label priceLabel;
        private System.Windows.Forms.Label ratingLabel;
        private System.Windows.Forms.Label catalogLabel;
        private System.Windows.Forms.TextBox nameBox;
        private System.Windows.Forms.TextBox descriptionBox;
        private System.Windows.Forms.MaskedTextBox priceBox;
        private System.Windows.Forms.MaskedTextBox ratingBox;
        private System.Windows.Forms.ComboBox catalogCombo;
        private System.Windows.Forms.Button firstButton;
        private System.Windows.Forms.Button prevButton;
        private System.Windows.Forms.Button nextButton;
        private System.Windows.Forms.Button lastButton;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button tableViewButton;
    }
}
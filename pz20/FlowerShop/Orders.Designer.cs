namespace FlowerShop
{
    partial class Orders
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
            this.components = new System.ComponentModel.Container();
            this.titleLabel = new System.Windows.Forms.Label();
            this.ordersBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.productNameLabel = new System.Windows.Forms.Label();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.priceLabel = new System.Windows.Forms.Label();
            this.numberLabel = new System.Windows.Forms.Label();
            this.orderTimeLabel = new System.Windows.Forms.Label();
            this.userSurnameLabel = new System.Windows.Forms.Label();
            this.userNameLabel = new System.Windows.Forms.Label();
            this.phoneLabel = new System.Windows.Forms.Label();
            this.employeeLabel = new System.Windows.Forms.Label();
            this.postLabel = new System.Windows.Forms.Label();
            this.orderSumLabel = new System.Windows.Forms.Label();
            this.productNameBox = new System.Windows.Forms.TextBox();
            this.descriptionBox = new System.Windows.Forms.TextBox();
            this.priceBox = new System.Windows.Forms.TextBox();
            this.numberBox = new System.Windows.Forms.TextBox();
            this.orderTimeBox = new System.Windows.Forms.TextBox();
            this.userSurnameBox = new System.Windows.Forms.TextBox();
            this.userNameBox = new System.Windows.Forms.TextBox();
            this.phoneBox = new System.Windows.Forms.TextBox();
            this.employeeBox = new System.Windows.Forms.TextBox();
            this.postBox = new System.Windows.Forms.TextBox();
            this.orderSumBox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.ordersBindingNavigator)).BeginInit();
            this.ordersBindingNavigator.SuspendLayout();
            this.SuspendLayout();
            // 
            // ordersBindingNavigator
            // 
            this.ordersBindingNavigator.Dock = System.Windows.Forms.DockStyle.Top;
            this.ordersBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.ordersBindingNavigator.Name = "ordersBindingNavigator";
            this.ordersBindingNavigator.Size = new System.Drawing.Size(440, 25);
            this.ordersBindingNavigator.AddStandardItems();
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
            this.titleLabel.Location = new System.Drawing.Point(0, 28);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(440, 30);
            this.titleLabel.Text = "Заказы";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Labels
            // 
            this.productNameLabel.AutoSize = true; this.productNameLabel.Location = new System.Drawing.Point(20, 68);  this.productNameLabel.Text = "Наименование цветка";
            this.descriptionLabel.AutoSize = true; this.descriptionLabel.Location = new System.Drawing.Point(20, 96);  this.descriptionLabel.Text = "Описание";
            this.priceLabel.AutoSize = true;       this.priceLabel.Location = new System.Drawing.Point(20, 124);       this.priceLabel.Text = "Цена";
            this.numberLabel.AutoSize = true;      this.numberLabel.Location = new System.Drawing.Point(20, 152);      this.numberLabel.Text = "Количество";
            this.orderTimeLabel.AutoSize = true;   this.orderTimeLabel.Location = new System.Drawing.Point(20, 180);   this.orderTimeLabel.Text = "Дата заказа";
            this.userSurnameLabel.AutoSize = true; this.userSurnameLabel.Location = new System.Drawing.Point(20, 208); this.userSurnameLabel.Text = "Фамилия клиента";
            this.userNameLabel.AutoSize = true;    this.userNameLabel.Location = new System.Drawing.Point(20, 236);    this.userNameLabel.Text = "Имя клиента";
            this.phoneLabel.AutoSize = true;       this.phoneLabel.Location = new System.Drawing.Point(20, 264);       this.phoneLabel.Text = "Телефон";
            this.employeeLabel.AutoSize = true;    this.employeeLabel.Location = new System.Drawing.Point(20, 292);    this.employeeLabel.Text = "Сотрудник";
            this.postLabel.AutoSize = true;        this.postLabel.Location = new System.Drawing.Point(20, 320);        this.postLabel.Text = "Должность";
            this.orderSumLabel.AutoSize = true;    this.orderSumLabel.Location = new System.Drawing.Point(20, 348);    this.orderSumLabel.Text = "Сумма заказа";
            // 
            // TextBoxes
            // 
            this.productNameBox.Location = new System.Drawing.Point(180, 65);  this.productNameBox.Size = new System.Drawing.Size(240, 20); this.productNameBox.ReadOnly = true;
            this.descriptionBox.Location = new System.Drawing.Point(180, 93);  this.descriptionBox.Size = new System.Drawing.Size(240, 20); this.descriptionBox.ReadOnly = true;
            this.priceBox.Location = new System.Drawing.Point(180, 121);       this.priceBox.Size = new System.Drawing.Size(240, 20);       this.priceBox.ReadOnly = true;
            this.numberBox.Location = new System.Drawing.Point(180, 149);      this.numberBox.Size = new System.Drawing.Size(240, 20);      this.numberBox.ReadOnly = true;
            this.orderTimeBox.Location = new System.Drawing.Point(180, 177);   this.orderTimeBox.Size = new System.Drawing.Size(240, 20);   this.orderTimeBox.ReadOnly = true;
            this.userSurnameBox.Location = new System.Drawing.Point(180, 205); this.userSurnameBox.Size = new System.Drawing.Size(240, 20); this.userSurnameBox.ReadOnly = true;
            this.userNameBox.Location = new System.Drawing.Point(180, 233);    this.userNameBox.Size = new System.Drawing.Size(240, 20);    this.userNameBox.ReadOnly = true;
            this.phoneBox.Location = new System.Drawing.Point(180, 261);       this.phoneBox.Size = new System.Drawing.Size(240, 20);       this.phoneBox.ReadOnly = true;
            this.employeeBox.Location = new System.Drawing.Point(180, 289);    this.employeeBox.Size = new System.Drawing.Size(240, 20);    this.employeeBox.ReadOnly = true;
            this.postBox.Location = new System.Drawing.Point(180, 317);        this.postBox.Size = new System.Drawing.Size(240, 20);        this.postBox.ReadOnly = true;
            this.orderSumBox.Location = new System.Drawing.Point(180, 345);    this.orderSumBox.Size = new System.Drawing.Size(240, 20);    this.orderSumBox.ReadOnly = true;
            // 
            // Orders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(440, 385);
            this.Controls.Add(this.productNameBox);
            this.Controls.Add(this.descriptionBox);
            this.Controls.Add(this.priceBox);
            this.Controls.Add(this.numberBox);
            this.Controls.Add(this.orderTimeBox);
            this.Controls.Add(this.userSurnameBox);
            this.Controls.Add(this.userNameBox);
            this.Controls.Add(this.phoneBox);
            this.Controls.Add(this.employeeBox);
            this.Controls.Add(this.postBox);
            this.Controls.Add(this.orderSumBox);
            this.Controls.Add(this.productNameLabel);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.priceLabel);
            this.Controls.Add(this.numberLabel);
            this.Controls.Add(this.orderTimeLabel);
            this.Controls.Add(this.userSurnameLabel);
            this.Controls.Add(this.userNameLabel);
            this.Controls.Add(this.phoneLabel);
            this.Controls.Add(this.employeeLabel);
            this.Controls.Add(this.postLabel);
            this.Controls.Add(this.orderSumLabel);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.ordersBindingNavigator);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Orders";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Заказы";
            this.Load += new System.EventHandler(this.Orders_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ordersBindingNavigator)).EndInit();
            this.ordersBindingNavigator.ResumeLayout(false);
            this.ordersBindingNavigator.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.BindingNavigator ordersBindingNavigator;
        private System.Windows.Forms.Label productNameLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Label priceLabel;
        private System.Windows.Forms.Label numberLabel;
        private System.Windows.Forms.Label orderTimeLabel;
        private System.Windows.Forms.Label userSurnameLabel;
        private System.Windows.Forms.Label userNameLabel;
        private System.Windows.Forms.Label phoneLabel;
        private System.Windows.Forms.Label employeeLabel;
        private System.Windows.Forms.Label postLabel;
        private System.Windows.Forms.Label orderSumLabel;
        private System.Windows.Forms.TextBox productNameBox;
        private System.Windows.Forms.TextBox descriptionBox;
        private System.Windows.Forms.TextBox priceBox;
        private System.Windows.Forms.TextBox numberBox;
        private System.Windows.Forms.TextBox orderTimeBox;
        private System.Windows.Forms.TextBox userSurnameBox;
        private System.Windows.Forms.TextBox userNameBox;
        private System.Windows.Forms.TextBox phoneBox;
        private System.Windows.Forms.TextBox employeeBox;
        private System.Windows.Forms.TextBox postBox;
        private System.Windows.Forms.TextBox orderSumBox;
    }
}
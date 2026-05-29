namespace FlowerShop
{
    partial class Catalogs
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
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameBox = new System.Windows.Forms.TextBox();
            this.catalogsBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.saveButton = new System.Windows.Forms.ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)(this.catalogsBindingNavigator)).BeginInit();
            this.catalogsBindingNavigator.SuspendLayout();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
            this.titleLabel.Location = new System.Drawing.Point(0, 30);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(420, 35);
            this.titleLabel.Text = "Группы цветов";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new System.Drawing.Point(20, 88);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(120, 13);
            this.nameLabel.Text = "Наименование группы";
            // 
            // nameBox
            // 
            this.nameBox.Location = new System.Drawing.Point(170, 85);
            this.nameBox.Name = "nameBox";
            this.nameBox.Size = new System.Drawing.Size(220, 20);
            // 
            // catalogsBindingNavigator
            // 
            this.catalogsBindingNavigator.Dock = System.Windows.Forms.DockStyle.Top;
            this.catalogsBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.catalogsBindingNavigator.Name = "catalogsBindingNavigator";
            this.catalogsBindingNavigator.Size = new System.Drawing.Size(420, 25);
            this.catalogsBindingNavigator.AddStandardItems();
            this.catalogsBindingNavigator.Items.Add(this.saveButton);
            // 
            // saveButton
            // 
            this.saveButton.Text = "Сохранить";
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // Catalogs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 160);
            this.Controls.Add(this.nameBox);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.catalogsBindingNavigator);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Catalogs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Группы цветов";
            this.Load += new System.EventHandler(this.Catalogs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.catalogsBindingNavigator)).EndInit();
            this.catalogsBindingNavigator.ResumeLayout(false);
            this.catalogsBindingNavigator.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameBox;
        private System.Windows.Forms.BindingNavigator catalogsBindingNavigator;
        private System.Windows.Forms.ToolStripButton saveButton;
    }
}
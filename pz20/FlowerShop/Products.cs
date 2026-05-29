using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FlowerShop
{
    public partial class Products : Form
    {
        private SqlDataAdapter adapter;
        private DataTable table;
        private BindingSource pRODUCTSBindingSource = new BindingSource();
        private DataTable catalogTable;
        private ProductsTable productstable;

        public Products()
        {
            InitializeComponent();
        }

        private void Products_Load(object sender, EventArgs e)
        {
            adapter = DataAccess.GetAdapter(
                "SELECT ID_PRODUCT, NAME, DESCRIPTION, PRICE, RATING, ID_CATALOG FROM PRODUCTS",
                out table);
            pRODUCTSBindingSource.DataSource = table;

            catalogTable = DataAccess.GetDataTable("SELECT ID_CATALOG, NAME FROM CATALOGS");
            catalogCombo.DataSource = catalogTable;
            catalogCombo.DisplayMember = "NAME";
            catalogCombo.ValueMember = "ID_CATALOG";

            nameBox.DataBindings.Add("Text", pRODUCTSBindingSource, "NAME");
            descriptionBox.DataBindings.Add("Text", pRODUCTSBindingSource, "DESCRIPTION");
            priceBox.DataBindings.Add("Text", pRODUCTSBindingSource, "PRICE");
            ratingBox.DataBindings.Add("Text", pRODUCTSBindingSource, "RATING");
            catalogCombo.DataBindings.Add("SelectedValue", pRODUCTSBindingSource, "ID_CATALOG");
        }

        private void firstButton_Click(object sender, EventArgs e) { pRODUCTSBindingSource.MoveFirst(); }
        private void prevButton_Click(object sender, EventArgs e) { pRODUCTSBindingSource.MovePrevious(); }
        private void nextButton_Click(object sender, EventArgs e) { pRODUCTSBindingSource.MoveNext(); }
        private void lastButton_Click(object sender, EventArgs e) { pRODUCTSBindingSource.MoveLast(); }
        private void addButton_Click(object sender, EventArgs e) { pRODUCTSBindingSource.AddNew(); }
        private void deleteButton_Click(object sender, EventArgs e) { pRODUCTSBindingSource.RemoveCurrent(); }
        private void saveButton_Click(object sender, EventArgs e) { SaveData(); }

        private void tableViewButton_Click(object sender, EventArgs e)
        {
            productstable = new ProductsTable();
            productstable.Visible = true;
        }

        private void SaveData()
        {
            try
            {
                this.Validate();
                this.pRODUCTSBindingSource.EndEdit();
                adapter.Update(table);
                MessageBox.Show("Данные сохранены.", "Сохранение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
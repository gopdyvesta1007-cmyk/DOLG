using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FlowerShop
{
    public partial class Catalogs : Form
    {
        private SqlDataAdapter adapter;
        private DataTable table;
        private BindingSource bindingSource = new BindingSource();

        public Catalogs()
        {
            InitializeComponent();
        }

        private void Catalogs_Load(object sender, EventArgs e)
        {
            adapter = DataAccess.GetAdapter(
                "SELECT ID_CATALOG, NAME FROM CATALOGS", out table);
            bindingSource.DataSource = table;
            catalogsBindingNavigator.BindingSource = bindingSource;
            nameBox.DataBindings.Add("Text", bindingSource, "NAME");
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        private void SaveData()
        {
            try
            {
                this.Validate();
                bindingSource.EndEdit();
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
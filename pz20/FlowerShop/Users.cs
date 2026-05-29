using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FlowerShop
{
    public partial class Users : Form
    {
        private SqlDataAdapter adapter;
        private DataTable table;
        private BindingSource bindingSource = new BindingSource();

        public Users()
        {
            InitializeComponent();
        }

        private void Users_Load(object sender, EventArgs e)
        {
            adapter = DataAccess.GetAdapter(
                "SELECT ID_USER, SURNAME, NAME, PATRONYMIC, PHONE, EMAIL, URL, STATUS FROM USERS",
                out table);
            bindingSource.DataSource = table;
            usersBindingNavigator.BindingSource = bindingSource;

            surnameBox.DataBindings.Add("Text", bindingSource, "SURNAME");
            nameBox.DataBindings.Add("Text", bindingSource, "NAME");
            patronymicBox.DataBindings.Add("Text", bindingSource, "PATRONYMIC");
            phoneBox.DataBindings.Add("Text", bindingSource, "PHONE");
            emailBox.DataBindings.Add("Text", bindingSource, "EMAIL");
            urlBox.DataBindings.Add("Text", bindingSource, "URL");
            statusBox.DataBindings.Add("Text", bindingSource, "STATUS");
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
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FlowerShop
{
    public partial class ProductsTable : Form
    {
        private DataTable table;
        private BindingSource pRODUCTSBindingSource = new BindingSource();

        public ProductsTable()
        {
            InitializeComponent();
        }

        private void ProductsTable_Load(object sender, EventArgs e)
        {
            table = DataAccess.GetDataTable(
                "SELECT ID_PRODUCT, NAME, DESCRIPTION, PRICE, RATING, ID_CATALOG FROM PRODUCTS");
            pRODUCTSBindingSource.DataSource = table;
            pRODUCTSDataGridView.DataSource = pRODUCTSBindingSource;

            comboBox1.DataSource = table.Copy();
            comboBox1.DisplayMember = "NAME";
        }

        private void pRODUCTSDataGridView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (pRODUCTSDataGridView.Columns.Contains("ID_PRODUCT"))
                pRODUCTSDataGridView.Columns["ID_PRODUCT"].Visible = false;
            if (pRODUCTSDataGridView.Columns.Contains("ID_CATALOG"))
                pRODUCTSDataGridView.Columns["ID_CATALOG"].Visible = false;
            SetHeader("NAME", "Наименование");
            SetHeader("DESCRIPTION", "Описание");
            SetHeader("PRICE", "Цена");
            SetHeader("RATING", "Оценка");
        }

        private void SetHeader(string col, string header)
        {
            if (pRODUCTSDataGridView.Columns.Contains(col))
                pRODUCTSDataGridView.Columns[col].HeaderText = header;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            button1.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string column;
            switch (listBox1.SelectedIndex)
            {
                case 0: column = "NAME"; break;
                case 1: column = "PRICE"; break;
                case 2: column = "RATING"; break;
                case 3: column = "DESCRIPTION"; break;
                case 4: column = "ID_CATALOG"; break;
                default: return;
            }

            DataView view = table.DefaultView;
            view.Sort = radioButton1.Checked ? column + " ASC" : column + " DESC";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pRODUCTSBindingSource.Filter = "NAME='" + comboBox1.Text + "'";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pRODUCTSBindingSource.Filter = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < pRODUCTSDataGridView.ColumnCount; i++)
            {
                for (int j = 0; j < pRODUCTSDataGridView.RowCount; j++)
                {
                    pRODUCTSDataGridView[i, j].Style.BackColor = Color.White;
                    pRODUCTSDataGridView[i, j].Style.ForeColor = Color.Black;
                }
            }
            for (int i = 0; i < pRODUCTSDataGridView.ColumnCount; i++)
            {
                for (int j = 0; j < pRODUCTSDataGridView.RowCount; j++)
                {
                    if (pRODUCTSDataGridView[i, j].Value != null &&
                        pRODUCTSDataGridView[i, j].Value.ToString().IndexOf(
                            textBox1.Text, StringComparison.OrdinalIgnoreCase) != -1 &&
                        textBox1.Text.Length > 0)
                    {
                        pRODUCTSDataGridView[i, j].Style.BackColor = Color.AliceBlue;
                        pRODUCTSDataGridView[i, j].Style.ForeColor = Color.Blue;
                    }
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
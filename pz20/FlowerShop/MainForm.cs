using System;
using System.Windows.Forms;

namespace FlowerShop
{
    public partial class MainForm : Form
    {
        private Users users;
        private Catalogs catalogs;
        private Products products;
        private Orders orders;

        public MainForm()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            users = new Users();
            users.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            catalogs = new Catalogs();
            catalogs.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            products = new Products();
            products.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            orders = new Orders();
            orders.Visible = true;
        }
    }
}
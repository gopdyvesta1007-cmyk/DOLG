using System;
using System.Data;
using System.Windows.Forms;

namespace FlowerShop
{
    public partial class Orders : Form
    {
        private DataTable table;
        private BindingSource viewORDERBindingSource = new BindingSource();

        public Orders()
        {
            InitializeComponent();
        }

        private void Orders_Load(object sender, EventArgs e)
        {
            table = DataAccess.GetDataTable("SELECT * FROM ViewORDER");
            viewORDERBindingSource.DataSource = table;
            ordersBindingNavigator.BindingSource = viewORDERBindingSource;

            productNameBox.DataBindings.Add("Text", viewORDERBindingSource, "PRODUCTSNAME");
            descriptionBox.DataBindings.Add("Text", viewORDERBindingSource, "DESCRIPTION");
            priceBox.DataBindings.Add("Text", viewORDERBindingSource, "PRICE");
            numberBox.DataBindings.Add("Text", viewORDERBindingSource, "NUMBER");
            orderTimeBox.DataBindings.Add("Text", viewORDERBindingSource, "ORDERTIME");
            userSurnameBox.DataBindings.Add("Text", viewORDERBindingSource, "USERSURNAME");
            userNameBox.DataBindings.Add("Text", viewORDERBindingSource, "USERNAME");
            phoneBox.DataBindings.Add("Text", viewORDERBindingSource, "PHONE");
            employeeBox.DataBindings.Add("Text", viewORDERBindingSource, "EMPLOYEESURNAME");
            postBox.DataBindings.Add("Text", viewORDERBindingSource, "POST");
            orderSumBox.DataBindings.Add("Text", viewORDERBindingSource, "ORDERSUM");
        }
    }
}
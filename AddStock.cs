using Digital_Shop_Software.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Digital_Shop_Software
{
    public partial class AddStock : Form
    {
        public static AddStock addStock = null!;
        public AddStock()
        {
            InitializeComponent();
            addStock = this;
        }
        private void AddStock_Load(object sender, EventArgs e)
        {
            SupplierService supplierService = Program.ServiceProvider.GetRequiredService<SupplierService>();

            List<string> supplierNames = supplierService.GetSupplierNames();
               
            foreach (string supplierName in supplierNames)
            {
                sup_name.Items.Add(supplierName);
            }

            // On order bool combobox
            onOrder.Items.Add(0);
            onOrder.Items.Add(1);

            // Setting a default value for both comboboxes
            if (sup_name.Items.Count > 0)
            {
                sup_name.SelectedIndex = 0;
            }

            onOrder.SelectedIndex = 0;
        }

        private void addValues_Click(object sender, EventArgs e)
        {
            Products products = new Products();
            products.CheckAddStock();
            // Checking if there are no error with user input and adding the product in stock 
            if (products.error == 0)
            {
                products.AddProducts();
                MessageBox.Show("You've succesfully added a product into the stock!");
                this.Close();
            }
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

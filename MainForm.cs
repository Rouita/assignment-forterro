using ProductInventory.Infrastructure.Logging;
using ProductInventory.Interface;
using ProductInventory.Repositories;
using ProductInventory.Service;
using System.Xml.Linq;

namespace ProductInventory
{
    public partial class MainForm : Form
    {
        private readonly IProductService _productService;

        private TextBox txtName = new();
        private TextBox txtCategory = new();
        private TextBox txtPrice = new();
        private TextBox txtQuantity = new();
        private TextBox txtSearch = new();
        private Button btnAdd = new();
        private Button btnSearch = new();
        private Button btnShowAll = new();
        private ListView lvProducts = new();

        public MainForm()
        {
            InitializeComponent();
            BuildUI();

            IProductRepository repository = new InMemoryProductRepository();
            IAppLogger logger = new AppLogger();           
            _productService = new ProductService(repository, logger);  

            SetupListView();
            SeedData();
        }

        private void BuildUI()
        {
            this.Text = "Product Inventory Manager";
            this.Size = new Size(780, 520);
            this.StartPosition = FormStartPosition.CenterScreen;

            AddLabel("Product Name:", 20, 20);
            txtName = AddTextBox(20, 45);

            AddLabel("Category:", 20, 85);
            txtCategory = AddTextBox(20, 110);

            AddLabel("Price:", 20, 150);
            txtPrice = AddTextBox(20, 175);

            AddLabel("Quantity:", 20, 215);
            txtQuantity = AddTextBox(20, 240);

            btnAdd.Text = "Add Product";
            btnAdd.Size = new Size(160, 35);
            btnAdd.Location = new Point(20, 290);
            btnAdd.BackColor = Color.SteelBlue;
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Click += btnAdd_Click;
            this.Controls.Add(btnAdd);


            AddLabel("Search by name:", 20, 365);
            txtSearch = AddTextBox(20, 390);
            txtSearch.Width = 150;

            btnSearch.Text = "Search";
            btnSearch.Size = new Size(80, 30);
            btnSearch.Location = new Point(195, 390);
            btnSearch.Click += btnSearch_Click;
            this.Controls.Add(btnSearch);

            btnShowAll.Text = "Show All";
            btnShowAll.Size = new Size(80, 30);
            btnShowAll.Location = new Point(285, 390);
            btnShowAll.Click += btnShowAll_Click;
            this.Controls.Add(btnShowAll);

            lvProducts.Location = new Point(210, 20);
            lvProducts.Size = new Size(540, 350);
            lvProducts.View = View.Details;
            lvProducts.FullRowSelect = true;
            lvProducts.GridLines = true;
            this.Controls.Add(lvProducts);
        }

        private void AddLabel(string text, int x, int y)
        {
            var lbl = new Label { Text = text, Location = new Point(x, y), AutoSize = true };
            this.Controls.Add(lbl);
        }

        private TextBox AddTextBox(int x, int y)
        {
            var tb = new TextBox { Location = new Point(x, y), Size = new Size(160, 25) };
            this.Controls.Add(tb);
            return tb;
        }

        private void SetupListView()
        {
            lvProducts.Columns.Add("Name", 150);
            lvProducts.Columns.Add("Category", 120);
            lvProducts.Columns.Add("Price", 90);
            lvProducts.Columns.Add("Quantity", 90);
        }

        private void SeedData()
        {
            _productService.AddProduct("Laptop", "Electronics", 999.99m, 10);
            _productService.AddProduct("Mouse", "Electronics", 29.99m, 50);
            _productService.AddProduct("Desk Chair", "Furniture", 249.99m, 15);
            RefreshList(_productService.GetAllProducts());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();
                string category = txtCategory.Text.Trim();

                if (!decimal.TryParse(txtPrice.Text, out decimal price))
                    throw new FormatException("Price must be a valid number.");

                if (!int.TryParse(txtQuantity.Text, out int quantity))
                    throw new FormatException("Quantity must be a valid integer.");

                _productService.AddProduct(name, category, price, quantity);
                RefreshList(_productService.GetAllProducts());
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var results = _productService.SearchProducts(txtSearch.Text.Trim());
            RefreshList(results);
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            RefreshList(_productService.GetAllProducts());
        }

        private void RefreshList(IEnumerable<Models.Product> products)
        {
            lvProducts.Items.Clear();
            foreach (var p in products)
            {
                var item = new ListViewItem(p.Name);
                item.SubItems.Add(p.Category);
                item.SubItems.Add(p.Price.ToString("C"));
                item.SubItems.Add(p.Quantity.ToString());
                lvProducts.Items.Add(item);
            }
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtCategory.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtName.Focus();
        }
    }
}

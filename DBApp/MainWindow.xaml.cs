using Microsoft.Data.SqlClient;
using System.Data;
using System.Net.Http.Headers;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DBApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {   
        

        Calculators calculators = new Calculators();
        private string
       connStr = "Server=tcp:onlinedbserver.database.windows.net,1433;Initial Catalog=onlinedb;Persist Security Info=False;User ID=naks702;Password=Nakedim@dac702;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
        public MainWindow()
        {
            InitializeComponent();
            loadDb_Click();

        }

        private void connection_click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection (connStr))
            {
                try
                {
          
                    connection.Open();
                    string query = "select * from dbo.ProductList";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);


                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                   ProductGrid.ItemsSource = dt.DefaultView;

                    MessageBox.Show("data to your dbazure successful");

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection error" +ex.Message);
                }

            }
        }

        //delete,
     

        
        //safe data from inputs

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtBoxProductName.Text) ||
                string.IsNullOrWhiteSpace(TxtBoxProductPrice.Text) ||
                string.IsNullOrWhiteSpace(TxtBoxProductManu.Text)

                )
                MessageBox.Show("Enter Data Price,Name and Manu");
            {

            }
            using (SqlConnection conn = new SqlConnection(connStr))
            {


                string insertquery = "INSERT INTO dbo.ProductList (productName, productPrice, productManu) VALUES(@productName,@productPrice,@productManu);";
                using (SqlCommand cmd = new SqlCommand(insertquery, conn))
                {
                    cmd.Parameters.AddWithValue("@productName", TxtBoxProductName.Text.Trim().Substring(0).ToUpper());
              
                    cmd.Parameters.AddWithValue("@productPrice", TxtBoxProductPrice.Text.Trim()).Value =decimal.Parse(TxtBoxProductPrice.Text);

                    cmd.Parameters.AddWithValue("@productManu", TxtBoxProductManu.Text.Trim());

                    try
                    {
                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Data saved in the DB");
                            TxtBoxProductName.Clear();
                            TxtBoxProductPrice.Clear();
                            TxtBoxProductManu.Clear();
                        }
                        refreshData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Data not saved in the DB" + ex);
                    }

                }

            }

        }
        //delete button events

        private void productGrid_select(object sender, SelectionChangedEventArgs e)
        {
            if (ProductGrid.SelectedItem == null) return;
            
            DataRowView currentRow = (DataRowView)ProductGrid.SelectedItem;
            string name = currentRow["productName"].ToString();
            string price = currentRow["productPrice"].ToString();
            string Manufacturer = currentRow["productManu"].ToString();

            TxtBoxProductManu.Text = Manufacturer;
            TxtBoxProductPrice.Text = price;
            TxtBoxProductName.Text = name;


        }
        private void deleteDB_Click(object sender, EventArgs e)
        {
            if (ProductGrid.SelectedItems == null)
            {
                MessageBox.Show("Select item to delete");
                return;
            }

            MessageBoxResult res = MessageBox.Show("are you sure you want to delete","Confirm Delete",
                MessageBoxButton.YesNo,MessageBoxImage.Warning );
            if (res != MessageBoxResult.Yes) return;

            DataRowView currentRow = (DataRowView)ProductGrid.SelectedItem;
            string productName = currentRow["productName"].ToString();

            string deleteQuery = "DELETE FROM dbo.ProductList WHERE productName = @productName";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
              using(SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@productName", productName);
                    try
                    {
                        conn.Open();
                        int rowAffected = cmd.ExecuteNonQuery();
                        if (rowAffected >0)
                        {
                            MessageBox.Show("item deleted successfully");
                            refreshData();
                        }
                    }
                    catch (Exception fe)
                    {
                        MessageBox.Show("Error deleting item" + fe.Message);
                    }
                }
                    
            }
            
        }

        private void loadDb_Click()
        {
            connection_click(this, null);
            
        }
        private void refreshData()
        {
            string query = "SELECT * From ProductList";
            using(SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, connStr);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                ProductGrid.ItemsSource = dt.DefaultView;
            }
        }
    
        public void LogOut_click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult confirm = MessageBox.Show("Are you sure you want to log out?", "Confirm Log Out", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm == MessageBoxResult.Yes)
            {
                Calculators loginScreen = new Calculators();
                loginScreen.Show();
                this.Close();
            }
        }
    }
}
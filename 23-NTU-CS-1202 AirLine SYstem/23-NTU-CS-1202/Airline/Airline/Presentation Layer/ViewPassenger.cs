using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Airline.Presentation_Layer
{
    public partial class ViewPassenger : Form
    {
        public ViewPassenger()
        {
            InitializeComponent();
        }

        SqlConnection Con = new SqlConnection(@"Data Source=NOUMAN\SQLEXPRESS;Initial Catalog=AirlineDb;Integrated Security=True;TrustServerCertificate=True");

        // Method to populate DataGridView with passenger data
        private void Populate()
        {
            try
            {
                // Open connection
                Con.Open();

                string query = "SELECT * FROM PassengerTbl";

                // Data adapter to fetch data
                SqlDataAdapter adapter = new SqlDataAdapter(query, Con);

                // SqlCommandBuilder to automatically generate SQL commands
                SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                // DataSet to hold the fetched data
                DataSet ds = new DataSet();

                // Fill DataSet with data from adapter
                adapter.Fill(ds);

                // Bind data to DataGridView
                PassengerGDV.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
            
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Con.Close();
            }
        }

   
        private void ViewPassenger_Load(object sender, EventArgs e)
        {
            // Populate DataGridView when form loads
            Populate();
        }

        
        private void btnDeleteRecordPassenger_Click(object sender, EventArgs e)
        {
            // Check if Passenger ID textbox is empty
            if (PidTb.Text == "")
            {
                MessageBox.Show("Enter The Passenger to Delete");
            }
            else
            {
                try
                {
                    Con.Open();

                    string query = "DELETE FROM PassengerTbl WHERE Passid=" + PidTb.Text + ";";

                    SqlCommand cmd = new SqlCommand(query, Con);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Passenger Deleted Successfully");

                    Con.Close();

                    // Refresh DataGridView to reflect changes
                    Populate();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void btnBackRecordPassenger_Click(object sender, EventArgs e)
        {
            AddPassenger addPass = new AddPassenger();

            addPass.Show();

            this.Hide();
        }

        private void lblcross1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtRecordPassengerNumber_TextChanged(object sender, EventArgs e)
        {
        }

        private void gdvRecordPassengers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void PassengerGDV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            PidTb.Text = PassengerGDV.SelectedRows[0].Cells[0].Value.ToString();
            PnameTb.Text = PassengerGDV.SelectedRows[0].Cells[1].Value.ToString();
            PpassTb.Text = PassengerGDV.SelectedRows[0].Cells[2].Value.ToString();
            PaddTb.Text = PassengerGDV.SelectedRows[0].Cells[3].Value.ToString();
            natcb.SelectedItem = PassengerGDV.SelectedRows[0].Cells[4].Value.ToString();
            gendcb.SelectedItem = PassengerGDV.SelectedRows[0].Cells[5].Value.ToString();


        }

        private void btnResetRecordPassenger_Click(object sender, EventArgs e)
        {
            // Reset TextBox
            PidTb.Text = "";
            PnameTb.Text = "";
            PpassTb.Text = "";
            PaddTb.Text = "";

            // Reset ComboBoxes
            gendcb.SelectedIndex = -1; // Set to default selection (assuming -1 is no selection)
            natcb.SelectedIndex = -1;

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

       private void btnRecordPassenger_Click(object sender, EventArgs e)
       {


            if (PidTb.Text == "" || PnameTb.Text == "" || PpassTb.Text == "" || PaddTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();

                    string query = "UPDATE PassengerTbl SET PassName=@PassName, Passport=@Passport, PassAd=@PassAd, PassNat=@PassNat, PassGend=@PassGend, PassPhone=@PassPhone WHERE PassId=@PassId";

                    SqlCommand cmd = new SqlCommand(query, Con);

                    cmd.Parameters.AddWithValue("@PassName", PnameTb.Text);
                    cmd.Parameters.AddWithValue("@Passport", PpassTb.Text);
                    cmd.Parameters.AddWithValue("@PassAd", PaddTb.Text);
                    cmd.Parameters.AddWithValue("@PassNat", natcb.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@PassGend", gendcb.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@PassPhone", PphoneTb.Text); // Assuming PphoneTb is your phone textbox
                    cmd.Parameters.AddWithValue("@PassId", PidTb.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Passenger Updated Successfully");

                    Con.Close();

           
                    Populate();
                }
                catch (Exception Ex)
                {
                    // Show error message if exception occurs during update operation
                    MessageBox.Show(Ex.Message);
                }
                finally
                {
                    // Ensure connection is closed in case of exception
                    if (Con.State == ConnectionState.Open)
                        Con.Close();
                }
            }
       }
    }
}
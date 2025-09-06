using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace Airline.Presentation_Layer
{
    public partial class viewFlight : Form
    {
        public viewFlight()
        {
            InitializeComponent();
            this.Shown += new EventHandler(this.viewFlight_Shown);

        }
        SqlConnection Con = new SqlConnection(@"Data Source=NOUMAN\SQLEXPRESS;Initial Catalog=AirlineDb;Integrated Security=True;TrustServerCertificate=True");

        private void Populate()
        {
            try
            {
                // Open connection
                Con.Open();

                string query = "SELECT * FROM FlightTbl";

                // Data adapter to fetch data
                SqlDataAdapter adapter = new SqlDataAdapter(query, Con);

                // SqlCommandBuilder to automatically generate SQL commands
                SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                // DataSet to hold the fetched data
                DataSet ds = new DataSet();

                // Fill DataSet with data from adapter
                adapter.Fill(ds);

                // Bind data to DataGridView
               FlightGDV.DataSource = ds.Tables[0];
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

        private void btnViewFlightReset_Click(object sender, EventArgs e)
        {
            FCode.Text = "";
            Fseatnum.Text = "";
            FSrcCb.SelectedIndex = -1;
            FDstCb.SelectedIndex = -1;
            FDate.Value = DateTime.Now; // Set to default date or any initial date

            // If you want to clear the date entirely, you can set it to MinValue
            // dateflight.Value = DateTime.MinValue;

        }

        private void lblcross1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void viewFlight_Load(object sender, EventArgs e)
        {
            Populate();
            

        }
        private void viewFlight_Shown(object sender, EventArgs e)
        {
            // Set focus to the FcodeTb textbox when the form is shown
            FCode.Focus();
        }

        private void btnViewFlightBack_Click(object sender, EventArgs e)
        {
            FlightTbl Addfl = new FlightTbl();
            Addfl.Show();
            this.Hide();
        }

        private void FlightGDV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            FCode.Text = FlightGDV.SelectedRows[0].Cells[0].Value.ToString();
            FSrcCb.SelectedItem = FlightGDV.SelectedRows[0].Cells[1].Value.ToString();
            FDstCb.SelectedItem = FlightGDV.SelectedRows[0].Cells[2].Value.ToString();
            Fseatnum.Text = FlightGDV.SelectedRows[0].Cells[4].Value.ToString();






            
        }

        private void FCode_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnViewFlightDelete_Click(object sender, EventArgs e)
        {
            // Check if Flight Code textbox is empty
            if (FCode.Text == "")
            {
                MessageBox.Show("Enter The Flight Code to Delete");
            }
            else
            {
                try
                {
                    Con.Open();

                    string query = "DELETE FROM FlightTbl WHERE FCode = @FCode";

                    SqlCommand cmd = new SqlCommand(query, Con);

                    // Add the parameter and its value
                    cmd.Parameters.AddWithValue("@FCode", FCode.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Flight Deleted Successfully");

                   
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

        private void btnUpdate2_Click(object sender, EventArgs e)
        {
            if (FCode.Text == "" || Fseatnum.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();

                    string query = "UPDATE FlightTbl SET Fsrc=@Fsrc, FDest=@FDest, FDate=@FDate, FSeatNum=@FSeatNum WHERE Fcode=@FCode";

                    SqlCommand cmd = new SqlCommand(query, Con);

                    cmd.Parameters.AddWithValue("@Fsrc", FSrcCb.SelectedItem?.ToString());
                    cmd.Parameters.AddWithValue("@FDest", FDstCb.SelectedItem?.ToString());
                    cmd.Parameters.AddWithValue("@FDate", FDate.Value);
                    cmd.Parameters.AddWithValue("@FSeatNum", Fseatnum.Text);
                    cmd.Parameters.AddWithValue("@FCode", FCode.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Flight Updated Successfully");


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

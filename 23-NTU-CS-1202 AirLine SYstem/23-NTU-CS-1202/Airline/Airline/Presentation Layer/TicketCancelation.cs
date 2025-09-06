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
using System.Security.Cryptography;
namespace Airline.Presentation_Layer
{
    public partial class TicketCancelation : Form
    {
        public TicketCancelation()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=NOUMAN\SQLEXPRESS;Initial Catalog=AirlineDb;Integrated Security=True;TrustServerCertificate=True");
        private void fillTickerId()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("SELECT Tid FROM TicketTbl", Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Columns.Add("Tid", typeof(int));
            dt.Load(rdr);
            TidCb.DisplayMember = "Tid";
            TidCb.ValueMember = "Tid";
            TidCb.DataSource = dt;
            Con.Close();
        }

        private void fetchfcode()
        {

            Con.Open();

            // Corrected SQL query syntax
            string query = "SELECT * FROM TicketTbl WHERE Tid=" + TidCb.SelectedValue.ToString() + "";

            SqlCommand cmd = new SqlCommand(query, Con);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);


            foreach (DataRow dr in dt.Rows)
            {
                FcodeTb.Text = dr["Fcode"].ToString();


            }
            Con.Close();


        }

        private void Populate()
        {
            try
            {
                // Open connection
                Con.Open();

                string query = "SELECT * FROM CancelTbl";

                // Data adapter to fetch data
                SqlDataAdapter adapter = new SqlDataAdapter(query, Con);

                // SqlCommandBuilder to automatically generate SQL commands
                SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                // DataSet to hold the fetched data
                DataSet ds = new DataSet();

                // Fill DataSet with data from adapter
                adapter.Fill(ds);

                // Bind data to DataGridView
                CancelGDV.DataSource = ds.Tables[0];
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
    
        private void lblcross1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void TicketCancelation_Load(object sender, EventArgs e)
        {
            fillTickerId(); 
            Populate();
        }

        private void TidCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            fetchfcode();
        }

        private void FcodeTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBackTicketCancelation_Click(object sender, EventArgs e)
        {
           
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void deleteTicket()
        {
            try
            {
                Con.Open();

                string query = "DELETE FROM TicketTbl WHERE Tid = @Tid";

                SqlCommand cmd = new SqlCommand(query, Con);

                // Add the parameter and its value
                cmd.Parameters.AddWithValue("@Tid", TidCb.SelectedValue);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Flight Deleted Successfully");

                Con.Close();

                // After deleting, refresh the ComboBox with updated data
                fillTickerId();

                // Refresh DataGridView to reflect changes
                Populate();
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
            finally
            {
                Con.Close();
            }
        }



        private void Cancel_Click(object sender, EventArgs e)
        {
            if (CanId.Text == "" || FcodeTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    string query = "INSERT INTO CancelTbl (CancId, TicId, FlCode, CancDate) VALUES (@CancId, @Tid, @FlCode, @CancDate)";
                    SqlCommand cmd = new SqlCommand(query, Con);

                    cmd.Parameters.AddWithValue("@CancId", CanId.Text);
                    cmd.Parameters.AddWithValue("@Tid", TidCb.SelectedValue);
                    cmd.Parameters.AddWithValue("@FlCode", FcodeTb.Text);
                    cmd.Parameters.AddWithValue("@CancDate", CancDate.Value.Date);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Ticket Cancelled Successfully");
                    Con.Close();
                    Populate();
                    deleteTicket();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
                finally
                {
                    Con.Close();
                }
            }
        }


        private void gdvTicketCancelation_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnResetTicketCancelation_Click(object sender, EventArgs e)
        {
            CanId.Text = "";
            FcodeTb.Text = "";
        }
    }
}

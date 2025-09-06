using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Airline.Presentation_Layer
{
    public partial class TicketBooking : Form
    {
        public TicketBooking()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=NOUMAN\SQLEXPRESS;Initial Catalog=AirlineDb;Integrated Security=True;TrustServerCertificate=True");
        private void Populate()
        {
            try
            {
                // Open connection
                Con.Open();

                string query = "SELECT * FROM TicketTbl";

                // Data adapter to fetch data
                SqlDataAdapter adapter = new SqlDataAdapter(query, Con);

                // SqlCommandBuilder to automatically generate SQL commands
                SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                // DataSet to hold the fetched data
                DataSet ds = new DataSet();

                // Fill DataSet with data from adapter
                adapter.Fill(ds);

                // Bind data to DataGridView
                TicketGDV.DataSource = ds.Tables[0];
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
        private void fillPassenger()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("SELECT PassId FROM PassengerTbl", Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            
            DataTable dt = new DataTable();
            dt.Columns.Add("PassId", typeof(int));  
            dt.Load(rdr);
            PidCb.DisplayMember = "PassId";
            PidCb.ValueMember = "PassId";
            PidCb.DataSource = dt;
            Con.Close();
        }

        private void fillFlightCode()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("SELECT Fcode FROM FlightTbl", Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Columns.Add("Fcode", typeof(string));
            dt.Load(rdr);
            FCodeCb.DisplayMember = "Fcode";
            FCodeCb.ValueMember = "Fcode";
            FCodeCb.DataSource = dt;
            Con.Close();
        }

        private void fetchpassenger()
        {
           
                Con.Open();

                // Corrected SQL query syntax
                string query = "SELECT * FROM PassengerTbl WHERE Passid=" + PidCb.SelectedValue.ToString() + "";

                SqlCommand cmd = new SqlCommand(query, Con);              

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);


                foreach (DataRow dr in dt.Rows)
                {
                    PNameTb.Text = dr["PassName"].ToString();
                    PPassTb.Text = dr["Passport"].ToString();
                    PNatTb.Text = dr["PassNat"].ToString();
                }
                Con.Close();

          
        }


        private void TicketBooking_Load(object sender, EventArgs e)
        {
            fillPassenger();
            fillFlightCode();
            Populate();
        }

        private void lblcross1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void PidCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            fetchpassenger();
        }

        private void PPassTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void PNatTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRecordTucketBooking_Click(object sender, EventArgs e)
        {
            if (Tid.Text == "" || PNameTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    string query = "INSERT INTO TicketTbl (Tid, FCode, Pid, PName, PPass, PNation, Amt) VALUES (@Tid, @FCode, @Pid, @PName, @PPass, @PNation, @Amt)";
                    SqlCommand cmd = new SqlCommand(query, Con);

                    cmd.Parameters.AddWithValue("@Tid", Tid.Text);
                    cmd.Parameters.AddWithValue("@FCode", FCodeCb.SelectedValue);
                    cmd.Parameters.AddWithValue("@Pid", PidCb.SelectedValue);
                    cmd.Parameters.AddWithValue("@PName", PNameTb.Text);
                    cmd.Parameters.AddWithValue("@PPass", PPassTb.Text);
                    cmd.Parameters.AddWithValue("@PNation", PNatTb.Text);

                    cmd.Parameters.AddWithValue("@Amt", PAmtTb.Text); 

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Ticket Booked Successfully");
                    Con.Close();
                    Populate();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
               
            }
        }

        private void btnResetTicketBooking_Click(object sender, EventArgs e)
        {
           
            // Reset TextBox
            Tid.Text = "";
            PNameTb.Text = "";
            PPassTb.Text = "";
            PNatTb.Text = "";
            PAmtTb.Text = "";

            // Reset ComboBoxes
            FCodeCb.SelectedIndex = -1; // Set to default selection (assuming -1 is no selection)
            PidCb.SelectedIndex = -1;

        }

        private void btnBackTicketBooking_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }
    }
}

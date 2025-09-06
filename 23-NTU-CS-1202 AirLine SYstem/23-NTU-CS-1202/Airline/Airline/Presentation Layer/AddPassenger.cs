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
    public partial class AddPassenger : Form
    {
        public AddPassenger()
        {
            InitializeComponent();
        }

        SqlConnection Con = new SqlConnection(@"Data Source=NOUMAN\SQLEXPRESS;Initial Catalog=AirlineDb;Integrated Security=True;TrustServerCertificate=True");

        private void AddPassenger_Load(object sender, EventArgs e)
        {

        }

        private void lblcross1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRecordPassenger_Click(object sender, EventArgs e)
        {
            if (PassId.Text == "" || PassAd.Text == "" || PassName.Text == "" || PassportTb.Text == "" || PhoneTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    string query = "INSERT INTO PassengerTbl (PassId, PassName, Passport, PassAd, PassNat, PassGend, PassPhone) VALUES (@PassId, @PassName, @Passport, @PassAd, @PassNat, @PassGend, @PassPhone)";
                    SqlCommand cmd = new SqlCommand(query, Con);

                    cmd.Parameters.AddWithValue("@PassId", PassId.Text);
                    cmd.Parameters.AddWithValue("@PassName", PassName.Text);
                    cmd.Parameters.AddWithValue("@Passport", PassportTb.Text);
                    cmd.Parameters.AddWithValue("@PassAd", PassAd.Text);
                    cmd.Parameters.AddWithValue("@PassNat", NationalityCb.SelectedItem?.ToString());
                    cmd.Parameters.AddWithValue("@PassGend", GenderCb.SelectedItem?.ToString());
                    cmd.Parameters.AddWithValue("@PassPhone", PhoneTb.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Passenger Recorded Successfully");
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

        private void btnRecordNewiInViewPaasenger_Click(object sender, EventArgs e)
        {
            ViewPassenger viewpass = new ViewPassenger();
            viewpass.Show();
            this.Hide();
        }

        private void btnRecordPaasengerack_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void btnRecorPassengerReset_Click(object sender, EventArgs e)
        {
            // Reset TextBox
            PassId.Text = "";
            PassName.Text = "";
            PassportTb.Text = "";
            PassAd.Text = "";
            PhoneTb.Text = "";

            // Reset ComboBoxes
            GenderCb.SelectedIndex = -1; // Set to default selection (assuming -1 is no selection)
            NationalityCb.SelectedIndex = -1;
        }
    }
}

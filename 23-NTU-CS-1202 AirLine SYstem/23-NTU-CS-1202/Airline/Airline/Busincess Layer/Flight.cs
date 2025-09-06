using Airline.Presentation_Layer;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Airline.Business_Layer
{
    public class Flight
    {
        private SqlConnection Con;

        public Flight()
        {
            Con = new SqlConnection(@"Data Source=NOUMAN\SQLEXPRESS;Initial Catalog=AirlineDb;Integrated Security=True;TrustServerCertificate=True");
        }

        public void OpenConnection()
        {
            if (Con.State == System.Data.ConnectionState.Closed)
                Con.Open();
        }

        public void CloseConnection()
        {
            if (Con.State == System.Data.ConnectionState.Open)
                Con.Close();
        }

        public void Reset(TextBox fcode, TextBox fSeatNum, ComboBox fsrc, ComboBox fDest, DateTimePicker fDate)
        {
            fcode.Text = "";
            fSeatNum.Text = "";
            fsrc.SelectedIndex = -1;
            fDest.SelectedIndex = -1;
            fDate.Value = DateTime.Now; // Set to default date or any initial date
        }

        public void Record(string fcode, string fsrc, string fDest, string fDate, string fSeatNum)
        {
            if (string.IsNullOrEmpty(fcode) || string.IsNullOrEmpty(fsrc) || string.IsNullOrEmpty(fDate) || string.IsNullOrEmpty(fDest) || string.IsNullOrEmpty(fSeatNum))
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    OpenConnection();
                    string query = "INSERT INTO FlightTbl (Fcode, Fsrc, FDest, FDate, FSeatNum) VALUES (@Fcode, @Fsrc, @FDest, @FDate, @FSeatNum)";

                    SqlCommand cmd = new SqlCommand(query, Con);

                    cmd.Parameters.AddWithValue("@Fcode", fcode);
                    cmd.Parameters.AddWithValue("@Fsrc", fsrc);
                    cmd.Parameters.AddWithValue("@FDest", fDest);
                    cmd.Parameters.AddWithValue("@FDate", fDate);
                    cmd.Parameters.AddWithValue("@FSeatNum", fSeatNum);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Flight Recorded Successfully");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    CloseConnection();
                }
            }
        }

        public void ViewFlight()
        {
            viewFlight viewfl = new viewFlight();
            viewfl.Show();
        }
    }
}

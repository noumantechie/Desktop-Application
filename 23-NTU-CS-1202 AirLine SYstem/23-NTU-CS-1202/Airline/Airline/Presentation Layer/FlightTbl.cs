using System;
using System.Windows.Forms;
using Airline.Business_Layer;

namespace Airline.Presentation_Layer
{
    public partial class FlightTbl : Form
    {
        private Flight flight;

        public FlightTbl()
        {
            InitializeComponent();
            flight = new Flight();
            this.Shown += new EventHandler(this.FlightTbl_Shown);
        }

        private void FlightTbl_Load(object sender, EventArgs e)
        {
        }

        private void FlightTbl_Shown(object sender, EventArgs e)
        {
            Fcode.Focus();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void cmbDestination_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void btnRecordNewlogin_Click(object sender, EventArgs e)
        {
            flight.Record(Fcode.Text, Fsrc.SelectedItem?.ToString(), FDest.SelectedItem?.ToString(), FDate.Value.ToString(), FSeatNum.Text);
        }

        private void FcodeTb_TextChanged(object sender, EventArgs e)
        {
        }

        private void Fsrc_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void btnRecordNewReset2_Click(object sender, EventArgs e)
        {
            flight.Reset(Fcode, FSeatNum, Fsrc, FDest, FDate);
        }

        private void btnRecordNewiInViewFlight_Click(object sender, EventArgs e)
        {
            flight.ViewFlight();
            this.Hide();
        }

        private void btnRecordNewBack_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }
    }
}

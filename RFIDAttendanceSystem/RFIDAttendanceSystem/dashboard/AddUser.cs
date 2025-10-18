using RFIDAttendanceSystem.database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RFIDAttendanceSystem.dashboard
{
    public partial class AddUser : Form
    {
        private static databaseconnector connector = new databaseconnector();
        public string connectionString = connector.GetConnection();
        public AddUser()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        public void SaveRecord()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("SaveRecords ", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@user_id", tbUserID.Text);
                    command.Parameters.AddWithValue("@first_name", tbFirstName.Text);
                    command.Parameters.AddWithValue("@middle_name", tbMiddleName.Text);
                    command.Parameters.AddWithValue("@last_name", tbLastName.Text);

                    connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Successfully inserted records!");
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            SaveRecord();
            tbUserID.Clear();
            tbFirstName.Clear();
            tbMiddleName.Clear();
            tbLastName.Clear();
        }
    }
}

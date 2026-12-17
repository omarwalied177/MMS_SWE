using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
namespace MMS_SWE
{
    public partial class Form1 : Form
    {
        // The connection string comes from the environment so no credentials sit in
        // the source. Set MMS_ORACLE_CONNECTION before starting the app, for example
        //   Data Source=orcl;User Id=mms;Password=<your password>;
        string ordb
        {
            get
            {
                string value = Environment.GetEnvironmentVariable("MMS_ORACLE_CONNECTION");
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new InvalidOperationException(
                        "Set the MMS_ORACLE_CONNECTION environment variable to your Oracle connection string before using this form.");
                }
                return value;
            }
        }
        OracleConnection conn;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                conn = new OracleConnection(ordb);
                conn.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cannot connect to Oracle");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "INSERT INTO Readers VALUES (:id, :fname, :lname, :email, :phone)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.Add("id", OracleDbType.Int32).Value = int.Parse(textBox6.Text);
            cmd.Parameters.Add("fname", OracleDbType.Varchar2).Value = textBox2.Text;
            cmd.Parameters.Add("lname", OracleDbType.Varchar2).Value = textBox4.Text;
            cmd.Parameters.Add("email", OracleDbType.Varchar2).Value = textBox3.Text;
            cmd.Parameters.Add("phone", OracleDbType.Varchar2).Value = textBox5.Text;
            // cmd.Parameters.Add("is_active", OracleDbType.Int32).Value =
                // comboBox1.SelectedItem.ToString() == "Active" ? 1 : 0;

            try
            {
                int r = cmd.ExecuteNonQuery();
                conn.Close();

                if (r > 0)
                {
                    textBox6.Clear();
                    textBox5.Clear();
                    textBox4.Clear();
                    textBox3.Clear();
                    textBox2.Clear();

                    MessageBox.Show("Reader added successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "SP_GetReaderByID";
            cmd.CommandType = CommandType.StoredProcedure;
            // Input parameter
            cmd.Parameters.Add("p_Reader_ID", OracleDbType.Int32).Value = int.Parse(textBox1.Text);

            // Output parameters
            cmd.Parameters.Add("p_First_Name", OracleDbType.Varchar2, 50).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("p_Last_Name", OracleDbType.Varchar2, 50).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("p_Email", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("p_Phone", OracleDbType.Varchar2, 20).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("p_is_active", OracleDbType.Int32).Direction = ParameterDirection.Output;
            cmd.ExecuteNonQuery();
            conn.Close();

            FName.Text = cmd.Parameters["p_First_Name"].Value.ToString();
            LName.Text = cmd.Parameters["p_Last_Name"].Value.ToString();
            Email.Text = cmd.Parameters["p_Email"].Value.ToString();
            Phone.Text = cmd.Parameters["p_Phone"].Value.ToString();
            Status.Text = cmd.Parameters["p_is_active"].Value.ToString() == "1" ? "Active" : "Inactive";

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}

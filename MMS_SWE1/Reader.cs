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

namespace MMS_SWE1
{
    public partial class Reader : Form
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
        public Reader()
        {
            InitializeComponent();
            ApplyModernStyle();
        }

        private void Insert_btn_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(ordb))
                {
                    conn.Open();

                    // Validation
                    if (string.IsNullOrWhiteSpace(textBox2.Text) ||
                        string.IsNullOrWhiteSpace(textBox4.Text) ||
                        string.IsNullOrWhiteSpace(textBox3.Text) ||
                        string.IsNullOrWhiteSpace(textBox5.Text))
                    {
                        MessageBox.Show("Fill all required fields");
                        return;
                    }

                    // Get next ID
                    OracleCommand cmd1 = new OracleCommand("select NVL(max(reader_id),0) from readers", conn);
                    int newReaderId = Convert.ToInt32(cmd1.ExecuteScalar()) + 1;

                    // Insert
                    OracleCommand cmd = new OracleCommand(@"
                INSERT INTO READERS
                (READER_ID, FIRST_NAME, LAST_NAME, EMAIL, PASSWORD_HASH, IS_ACTIVE)
                VALUES
                (:id, :fn, :ln, :mail, :pass, :active)", conn);

                    cmd.Parameters.Add("id", newReaderId);
                    cmd.Parameters.Add("fn", textBox2.Text);
                    cmd.Parameters.Add("ln", textBox4.Text);
                    cmd.Parameters.Add("mail", textBox3.Text);
                    cmd.Parameters.Add("pass", textBox5.Text);
                    cmd.Parameters.Add("active", comboBox1.SelectedIndex == 0 ? 1 : 0);

                    int r = cmd.ExecuteNonQuery();

                    if (r > 0)
                        MessageBox.Show("New Reader added successfully");
                }
            }
            catch (OracleException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ApplyModernStyle()
        {
            // Form
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);

            // ===== Titles =====
            label1.Font = new Font("Segoe UI", 11, FontStyle.Bold); // Reader Lookup
            label1.ForeColor = Color.FromArgb(40, 40, 40);

            label12.Font = new Font("Segoe UI", 11, FontStyle.Bold); // Insert New Reader
            label12.ForeColor = Color.FromArgb(40, 40, 40);

            // ===== Input Labels =====
            nameL.ForeColor = Color.Gray; // Name
            emailL.ForeColor = Color.Gray; // Email
            StatusL.ForeColor = Color.Gray; // Status

            // ===== Output Labels (6 ~ 9) =====
            Label[] outputs = { out1, out2, out3};

            foreach (var lbl in outputs)
            {
                lbl.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                lbl.ForeColor = Color.FromArgb(20, 20, 20);
                lbl.BackColor = Color.White;
                lbl.AutoSize = false;
                lbl.Width = 180;
                lbl.Height = 28;
                lbl.TextAlign = ContentAlignment.MiddleLeft;
                lbl.BorderStyle = BorderStyle.FixedSingle;
                // بدل NULL
                if (lbl.Text == "NULL")
                    lbl.Text = "-";
            }


            // ===== TextBoxes =====
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;

            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.FixedSingle;

            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.FixedSingle;

            // ===== ComboBox =====
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.BackColor = Color.White;

            // ===== Buttons =====
            StyleButton(button1, Color.FromArgb(0, 120, 215));   // Get Reader
            StyleButton(Insert_btn, Color.FromArgb(16, 124, 65));   // Add Reader
        }

        private void StyleButton(Button btn, Color bg)
        {
            btn.BackColor = bg;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            btn.MouseEnter += (s, e) =>
                btn.BackColor = ControlPaint.Light(bg);

            btn.MouseLeave += (s, e) =>
                btn.BackColor = bg;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(ordb))
                {
                    conn.Open();

                    OracleCommand cmd = new OracleCommand("SP_GetReaderByID", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // IN
                    cmd.Parameters.Add("p_Reader_ID", OracleDbType.Int32)
                                  .Value = int.Parse(textBox1.Text);

                    // OUT
                    cmd.Parameters.Add("p_First_Name", OracleDbType.Varchar2, 80).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_Last_Name", OracleDbType.Varchar2, 80).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_Email", OracleDbType.Varchar2, 150).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_Phone", OracleDbType.Varchar2, 20).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_Is_Active", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_Registered", OracleDbType.Date).Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();

                    // check if exists
                    Oracle.DataAccess.Types.OracleDecimal val =
                        (Oracle.DataAccess.Types.OracleDecimal)cmd.Parameters["p_Is_Active"].Value;

                    int active = val.ToInt32();

                    if (active == -1)
                    {
                        MessageBox.Show("Reader not found");
                        return;
                    }

                    out1.Text =
                        cmd.Parameters["p_First_Name"].Value.ToString() + " " +
                        cmd.Parameters["p_Last_Name"].Value.ToString();

                    out2.Text = cmd.Parameters["p_Email"].Value.ToString();

                    out3.Text = (active == 1) ? "Active" : "Inactive";
                    out3.ForeColor = (active == 1) ? Color.Green : Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
  

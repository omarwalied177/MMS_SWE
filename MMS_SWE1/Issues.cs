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
    public partial class Issues : Form
    {
        OracleConnection conn;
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
        public Issues()
        {
            InitializeComponent();
            ApplyModernStyle();
        }

        private void getIssue_btn_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(ordb))
                {
                    conn.Open();

                    OracleCommand cmd = new OracleCommand("SP_GetIssueByID", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // IN
                    cmd.Parameters.Add("p_Issue_ID", OracleDbType.Int32).Value = int.Parse(textBox1.Text);

                    // OUT
                    cmd.Parameters.Add("p_Title", OracleDbType.Varchar2, 200).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_Magazine_ID", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_Edition_Num", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_Status", OracleDbType.Varchar2, 50).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_Release_Date", OracleDbType.Date).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_Article_Count", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();

                    // عرض البيانات
                    title.Text = cmd.Parameters["p_Title"].Value?.ToString();
                    edition.Text = cmd.Parameters["p_Edition_Num"].Value?.ToString();
                    status.Text = cmd.Parameters["p_Status"].Value?.ToString();
                    artcount.Text = cmd.Parameters["p_Article_Count"].Value?.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ApplyModernStyle()
        {
            // Form
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);

            // ===== Title (Issue Details) =====
            label2.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(40, 40, 40);

            // ===== Input TextBox =====
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 10);

            // ===== Button =====
            StyleButton(getIssue_btn, Color.FromArgb(0, 120, 215)); // Get Issue Details

            // ===== Static Labels (titles) =====
            titleL.ForeColor = Color.Gray; // Issue Title
            EditionL.ForeColor = Color.Gray; // Edition No.
            StatusL.ForeColor = Color.Gray; // Status
            ArticlesL.ForeColor = Color.Gray; // Articles Count

            // ===== Output Labels =====
            Label[] outputs = { title, edition, status, artcount};

            foreach (var lbl in outputs)
            {
                lbl.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                lbl.ForeColor = Color.FromArgb(25, 25, 25);
                lbl.BackColor = Color.White;
                lbl.AutoSize = false;
                lbl.Width = 180;
                lbl.Height = 30;
                lbl.TextAlign = ContentAlignment.MiddleLeft;
                lbl.BorderStyle = BorderStyle.FixedSingle;

                // بدل NULL
                if (lbl.Text == "NULL")
                    lbl.Text = "-";
            }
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
    }
    }


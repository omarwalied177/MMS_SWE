using System;
using MMS_SWE;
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
    public partial class Articles : Form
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
        public Articles()
        {
            InitializeComponent();
            SetupUI();
        }
        private void loadArt_btn_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(ordb))
                {
                    conn.Open();

                    OracleCommand cmd = new OracleCommand("SP_GetArticlesByIssue", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // IN
                    cmd.Parameters.Add("p_Issue_ID", OracleDbType.Int32)
                                  .Value = int.Parse(textBox1.Text);

                    // OUT (RefCursor)
                    cmd.Parameters.Add("p_Cursor", OracleDbType.RefCursor, ParameterDirection.Output);

                    OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;

                    StyleGrid();
                    FormatColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void StyleGrid()
        {
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.BackgroundColor = Color.White;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowHeadersVisible = false;
        }
        private void SetupUI()
        {
            // Form
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Label
            label1.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(50, 50, 50);

            // TextBox
            textBox1.Font = new Font("Segoe UI", 10);
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;

            // Button
            loadArt_btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            loadArt_btn.BackColor = Color.FromArgb(0, 120, 215);
            loadArt_btn.ForeColor = Color.White;
            loadArt_btn.FlatStyle = FlatStyle.Flat;
            loadArt_btn.FlatAppearance.BorderSize = 0;
        }
        private void FormatColumns()
        {
            if (dataGridView1.Columns.Count == 0) return;

            dataGridView1.Columns[0].HeaderText = "ID";
            dataGridView1.Columns[1].HeaderText = "Title";
            dataGridView1.Columns[2].HeaderText = "Category";
            dataGridView1.Columns[3].HeaderText = "Reads";
            dataGridView1.Columns[4].HeaderText = "Status";
            dataGridView1.Columns[5].HeaderText = "Created";
        }
    }
}

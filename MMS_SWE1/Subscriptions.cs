using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace MMS_SWE1
{
    public partial class Subscriptions : Form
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

        public Subscriptions()
        {
            InitializeComponent();
            ApplyModernStyle();
            StyleGrid();
        }

        // =========================
        // Load Subscriptions
        // =========================
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(ordb))
                {
                    conn.Open();

                    OracleCommand cmd = new OracleCommand("SP_GetSubscriptionsByMagazine", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("p_Magazine_ID", OracleDbType.Int32)
                                  .Value = int.Parse(textBox1.Text);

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

        // =========================
        // Modern Style
        // =========================
        private void ApplyModernStyle()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);

            label2.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(40, 40, 40);

            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;

            StyleButton(button1, Color.FromArgb(0, 120, 215));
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

        // =========================
        // Grid Style
        // =========================
        private void StyleGrid()
        {
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.BackgroundColor = Color.White;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowHeadersVisible = false;

            // Highlight rows حسب الحالة
            dataGridView1.CellFormatting += (s, e) =>
            {
                if (dataGridView1.Columns[e.ColumnIndex].Name.ToUpper() == "STATUS")
                {
                    string val = e.Value?.ToString();

                    if (val == "Active")
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);

                    else if (val == "Expired")
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);

                    else if (val == "Cancelled")
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
                }
            };
        }

        // =========================
        // Rename Columns
        // =========================
        private void FormatColumns()
        {
            if (dataGridView1.Columns.Count == 0) return;

            dataGridView1.Columns[0].HeaderText = "ID";
            dataGridView1.Columns[1].HeaderText = "Reader";
            dataGridView1.Columns[2].HeaderText = "Email";
            dataGridView1.Columns[3].HeaderText = "Plan";
            dataGridView1.Columns[4].HeaderText = "Start Date";
            dataGridView1.Columns[5].HeaderText = "End Date";
            dataGridView1.Columns[6].HeaderText = "Status";
            dataGridView1.Columns[7].HeaderText = "Payment";
            dataGridView1.Columns[8].HeaderText = "Paid";
        }
    }
}
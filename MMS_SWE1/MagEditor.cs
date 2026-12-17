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
    public partial class MagEditor : Form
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
        OracleDataAdapter adapter;
        OracleCommandBuilder builder;
        DataSet ds;
            public MagEditor()
        {
            InitializeComponent();
            ApplyModernStyle();

        }

        private void MagEditor_Load(object sender, EventArgs e)
        {
            try
            {
                string select = "SELECT ARTICLE_ID, TITLE, CATEGORY, READ_COUNT, STATUS FROM ARTICLES";

                adapter = new OracleDataAdapter(select, ordb);
                ds = new DataSet();
                adapter.Fill(ds);

                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dataGridView1.CellValueChanged -= dataGridView1_CellValueChanged;
                dataGridView1.CellValueChanged += dataGridView1_CellValueChanged;

                dataGridView1.CellValueChanged += (s, ev) =>
                {
                    UpdateModifiedCount();
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            LoadCategoriesAndMagazines();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string category = comboBox1.Text;
                string magazine = comboBox2.Text;

                string query = @"
        SELECT A.ARTICLE_ID, A.TITLE, A.CATEGORY, A.READ_COUNT, A.STATUS
        FROM ARTICLES A
        JOIN ISSUES I ON A.ISSUE_ID = I.ISSUE_ID
        JOIN MAGAZINES M ON I.MAGAZINE_ID = M.MAGAZINE_ID
        WHERE 1=1";

                using (OracleConnection conn = new OracleConnection(ordb))
                {
                    conn.Open();

                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;

                    if (!string.IsNullOrEmpty(category))
                    {
                        query += " AND M.CATEGORY = :cat";
                        cmd.Parameters.Add("cat", category);
                    }

                    if (!string.IsNullOrEmpty(magazine))
                    {
                        query += " AND M.TITLE = :mag";
                        cmd.Parameters.Add("mag", magazine);
                    }

                    cmd.CommandText = query;

                    OracleDataAdapter searchAdapter = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    searchAdapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

                builder = new OracleCommandBuilder(adapter);

                DataTable changes = ds.Tables[0].GetChanges(DataRowState.Modified);
                int modifiedCount = changes != null ? changes.Rows.Count : 0;

                adapter.Update(ds.Tables[0]);

                label7.Text = "Modified Rows: " + modifiedCount;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
        }
        private void UpdateModifiedCount()
        {
            DataTable changes = ds.Tables[0].GetChanges(DataRowState.Modified);

            int count = changes != null ? changes.Rows.Count : 0;

            label7.Text = "Modified Rows: " + count;
        }
        private void ApplyModernStyle()
        {
            // Form
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);

            // ===== Titles =====
            label1.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(40, 40, 40);

            label2.ForeColor = Color.Gray; // Category
            label3.ForeColor = Color.Gray; // Magazine

            // ===== ComboBoxes =====
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.BackColor = Color.White;

            comboBox2.FlatStyle = FlatStyle.Flat;
            comboBox2.BackColor = Color.White;

            // ===== Buttons =====
            StyleButton(button1, Color.FromArgb(0, 120, 215));   // Search
            StyleButton(button2, Color.FromArgb(16, 124, 65));   // Save
            StyleButton(button3, Color.FromArgb(200, 60, 60));   // Discard

            // ===== DataGridView =====
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.EnableHeadersVisualStyles = false;

            // Header style
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Rows style
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

            dataGridView1.RowTemplate.Height = 30;
            dataGridView1.GridColor = Color.LightGray;

            // ===== label7 (Status) =====
            label7.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(0, 120, 215);
            label7.Text = "No changes";

            // ===== Hint label =====
            label5.ForeColor = Color.Gray;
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
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
            dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 250, 200);
        }
        private void LoadCategoriesAndMagazines()
        {
            comboBox1.Items.Clear();
            comboBox2.Items.Clear();

            using (OracleConnection conn = new OracleConnection(ordb))
            {
                conn.Open();

                OracleCommand cmd = new OracleCommand("SP_GetCategoriesAndMagazines", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor, ParameterDirection.Output);

                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    comboBox1.Items.Add(dr[0].ToString()); // Category
                    comboBox2.Items.Add(dr[1].ToString()); // Magazine
                }
            }
        }
    }
}

using System;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;

namespace MMS_SWE1
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // Fill ComboBox (مثال)
            comboBox1.Items.Add(1);
            comboBox1.Items.Add(2);
            comboBox1.Items.Add(3);

            comboBox1.SelectedIndex = 0;

            // hide toolbar (modern look)
            crystalReportViewer1.ShowCloseButton = false;
            crystalReportViewer1.ShowLogo = false;
            crystalReportViewer1.ShowGroupTreeButton = false;
            crystalReportViewer1.ShowParameterPanelButton = false;
        }

        // ===== Authors Report =====
        private void btnAuthors_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedItem == null)
                {
                    MessageBox.Show("Choose Magazine First");
                    return;
                }

                int magID = int.Parse(comboBox1.SelectedItem.ToString());

                CrystalReport1 rpt = new CrystalReport1();
                rpt.SetParameterValue("MagazineID", magID);

                crystalReportViewer1.ReportSource = rpt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ===== Articles Report =====
        private void btnArticles_Click(object sender, EventArgs e)
        {
            CrystalReport2 rpt = new CrystalReport2();
            crystalReportViewer1.ReportSource = rpt;
        }

    }
}
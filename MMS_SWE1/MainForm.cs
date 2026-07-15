using MMS_SWE1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MMS_SWE
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            BuildDashboard();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
        void BuildDashboard()
        {
            panel3.Controls.Clear();

            TableLayoutPanel mainLayout = new TableLayoutPanel();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.RowCount = 2;
            mainLayout.ColumnCount = 1;

            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130)); 
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            panel3.Controls.Add(mainLayout);

            TableLayoutPanel cards = new TableLayoutPanel();
            cards.Dock = DockStyle.Fill;
            cards.ColumnCount = 4;

            for (int i = 0; i < 4; i++)
                cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            string[] titles = { "Total Articles", "Active Readers", "Subscriptions", "Open Issues" };
            string[] values = { "1,284", "3,402", "921", "47" };
            string[] notes = { "+12 this month", "+89 this month", "-5 this month", "across 8 magazines" };

            for (int i = 0; i < 4; i++)
            {
                Panel card = new Panel();
                card.Dock = DockStyle.Fill;
                card.Margin = new Padding(10);
                card.BackColor = Color.White;

                Label t = new Label();
                t.Text = titles[i];
                t.Font = new Font("Segoe UI", 10);
                t.ForeColor = Color.Gray;
                t.Location = new Point(10, 10);

                Label v = new Label();
                v.Text = values[i];
                v.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                v.Location = new Point(10, 35);

                Label n = new Label();
                n.Text = notes[i];
                n.Font = new Font("Segoe UI", 9);
                n.Location = new Point(10, 75);

                if (i == 2)
                    n.ForeColor = Color.Orange;
                else if (i == 3)
                    n.ForeColor = Color.Black;
                else
                    n.ForeColor = Color.Green;

                card.Controls.Add(t);
                card.Controls.Add(v);
                card.Controls.Add(n);

                cards.Controls.Add(card, i, 0);
            }

            mainLayout.Controls.Add(cards, 0, 0);

            TableLayoutPanel bottom = new TableLayoutPanel();
            bottom.Dock = DockStyle.Fill;
            bottom.ColumnCount = 2;

            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            mainLayout.Controls.Add(bottom, 0, 1);

            Panel left = new Panel();
            left.Dock = DockStyle.Fill;
            left.Padding = new Padding(20);

            Label qTitle = new Label();
            qTitle.Text = "Quick Actions";
            qTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            qTitle.Location = new Point(0, 0);

            left.Controls.Add(qTitle);

            string[] actions =
            {
        "Connected Mode — Basic Operations",
        "Connected Mode — Advanced Queries",
        "Disconnected Mode",
        "Reports"
    };

            Color[] colors =
            {
        Color.FromArgb(230,241,251),
        Color.FromArgb(225,245,238),
        Color.FromArgb(250,238,218),
        Color.FromArgb(251,234,240)
    };

            int y = 40;

            for (int i = 0; i < actions.Length; i++)
            {
                Button btn = new Button();
                btn.Text = actions[i];
                btn.Size = new Size(350, 45);
                btn.Location = new Point(0, y);
                btn.BackColor = colors[i];
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new Font("Segoe UI", 10);
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Cursor = Cursors.Hand;

                left.Controls.Add(btn);
                y += 55;
            }

            bottom.Controls.Add(left, 0, 0);

            Panel right = new Panel();
            right.Dock = DockStyle.Fill;
            right.Padding = new Padding(20);

            Label rTitle = new Label();
            rTitle.Text = "Recent Activity";
            rTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            rTitle.Location = new Point(0, 0);

            right.Controls.Add(rTitle);

            string[] activities =
            {
        "Reader #1042 subscribed",
        "Article \"AI Ethics\" added",
        "Issue #7 published",
        "Revenue report generated"
    };

            string[] times =
            {
        "2m ago",
        "18m ago",
        "1h ago",
        "3h ago"
    };

            int yy = 40;

            for (int i = 0; i < activities.Length; i++)
            {
                Label act = new Label();
                act.Text = activities[i];
                act.Font = new Font("Segoe UI", 10);
                act.Location = new Point(0, yy);
                act.AutoSize = true;

                Label time = new Label();
                time.Text = times[i];
                time.Font = new Font("Segoe UI", 9);
                time.ForeColor = Color.Gray;
                time.Location = new Point(250, yy);

                right.Controls.Add(act);
                right.Controls.Add(time);

                yy += 35;
            }

            bottom.Controls.Add(right, 1, 0);
        }

        private void reader_btn_Click(object sender, EventArgs e)
        {
            Reader readerForm = new Reader();
            readerForm.Show();
        }

        private void articles_btn_Click(object sender, EventArgs e)
        {
            Articles articleForm = new Articles();
            articleForm.Show();
        }

        private void Issue_btn_Click(object sender, EventArgs e)
        {
            Issues issueForm = new Issues();
            issueForm.Show();
        }

        private void sub_btn_Click(object sender, EventArgs e)
        {
            Subscriptions subForm = new Subscriptions();
            subForm.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            MagEditor mgedit = new MagEditor();
            mgedit.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form4 f = new Form4();
            f.Show();
        }
    }
}

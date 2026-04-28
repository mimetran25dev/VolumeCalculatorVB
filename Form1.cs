using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VolumeCalculatorApp
{
    public class Form1 : Form
    {
        TextBox txtBaseArea;
        TextBox txtTopArea;
        TextBox txtHeight;
        TextBox txtTwist;

        Label lblResult;
        Button btnCalculate;

        public Form1()
        {
            this.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    this.ClientRectangle,
                    Color.LightSkyBlue,
                    Color.White,
                    90F))
                {
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
                }
            };
        }
            protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            Pen pen = new Pen(Color.DarkBlue, 2);

            // Top face (smaller rectangle)
            Point[] top =
            {
        new Point(380, 120),
        new Point(480, 140),
        new Point(460, 200),
        new Point(360, 180)
    };

            // Bottom face (bigger, shifted = twist effect)
            Point[] bottom =
            {
        new Point(350, 250),
        new Point(500, 270),
        new Point(470, 360),
        new Point(320, 340)
    };

            // Connect top and bottom
            for (int i = 0; i < 4; i++)
            {
                g.DrawLine(pen, top[i], bottom[i]);
            }

            g.DrawPolygon(pen, top);
            g.DrawPolygon(pen, bottom);
        
        SetupUI();
        }

        private void SetupUI()
        {
            // FORM STYLE
            this.Text = "AI Volume Calculator";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // TITLE
            Label title = new Label();
            title.Text = "Twisted Prismatoid Volume Calculator";
            title.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            title.AutoSize = true;
            title.Location = new Point(90, 20);
            this.Controls.Add(title);

            int leftLabel = 80;
            int leftInput = 280;
            int top = 80;
            int gap = 55;

            // INPUTS
            txtBaseArea = CreateField("Base Area (cm²):", leftLabel, leftInput, top); top += gap;
            txtTopArea = CreateField("Top Area (cm²):", leftLabel, leftInput, top); top += gap;
            txtHeight = CreateField("Height (cm):", leftLabel, leftInput, top); top += gap;
            txtTwist = CreateField("Twist Factor (0–1):", leftLabel, leftInput, top); top += gap + 10;

            // BUTTON
            btnCalculate = new Button();
            btnCalculate.Text = "CALCULATE";
            btnCalculate.Size = new Size(180, 45);
            btnCalculate.Location = new Point(200, top);
            btnCalculate.BackColor = Color.DodgerBlue;
            btnCalculate.ForeColor = Color.White;
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCalculate.Click += BtnCalculate_Click;

            this.Controls.Add(btnCalculate);

            top += 70;

            // RESULT
            lblResult = new Label();
            lblResult.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblResult.ForeColor = Color.Green;
            lblResult.AutoSize = true;
            lblResult.Location = new Point(180, top);

            this.Controls.Add(lblResult);
        }

        private TextBox CreateField(string labelText, int lx, int tx, int y)
        {
            Label lbl = new Label();
            lbl.Text = labelText;
            lbl.Location = new Point(lx, y);
            lbl.Font = new Font("Segoe UI", 10);
            lbl.AutoSize = true;
            this.Controls.Add(lbl);

            TextBox txt = new TextBox();
            txt.Location = new Point(tx, y - 3);
            txt.Width = 180;
            txt.Font = new Font("Segoe UI", 10);
            this.Controls.Add(txt);

            return txt;
        }

        private void BtnCalculate_Click(object? sender, EventArgs e)
        {
            if (!double.TryParse(txtBaseArea.Text, out double baseArea) ||
                !double.TryParse(txtTopArea.Text, out double topArea) ||
                !double.TryParse(txtHeight.Text, out double height) ||
                !double.TryParse(txtTwist.Text, out double twist))
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }

            double avg = (baseArea + topArea) / 2;
            double volume = avg * height * (1 + twist);

            lblResult.Text = $"Estimated Volume: {Math.Round(volume, 2)} cm³";
        }
    }
}

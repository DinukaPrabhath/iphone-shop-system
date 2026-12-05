using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace IPhoneShopSystem
{
    // One place for the look of the whole app. Call Theme.Apply(this) at the end of a form's constructor.
    internal static class Theme
    {
        public static readonly Color Background = Color.FromArgb(241, 243, 249);
        public static readonly Color Card       = Color.White;
        public static readonly Color CardInner  = Color.FromArgb(246, 247, 252);
        public static readonly Color Primary    = Color.FromArgb(79, 70, 229);
        public static readonly Color PrimaryHi  = Color.FromArgb(99, 102, 241);
        public static readonly Color PrimaryDark = Color.FromArgb(55, 48, 163);
        public static readonly Color Danger     = Color.FromArgb(220, 38, 38);
        public static readonly Color DangerHi   = Color.FromArgb(239, 68, 68);
        public static readonly Color Success    = Color.FromArgb(22, 163, 74);
        public static readonly Color SuccessHi  = Color.FromArgb(34, 197, 94);
        public static readonly Color TextDark   = Color.FromArgb(17, 24, 39);
        public static readonly Color TextMuted  = Color.FromArgb(107, 114, 128);
        public static readonly Color Border     = Color.FromArgb(209, 213, 219);
        public static readonly Color RowAlt     = Color.FromArgb(247, 248, 253);
        public static readonly Color RowSelect  = Color.FromArgb(224, 231, 255);

        public static void Apply(Form form)
        {
            form.BackColor = Background;
            Walk(form, false);
        }

        private static void Walk(Control parent, bool insideCard)
        {
            foreach (Control c in parent.Controls)
            {
                bool childInside = insideCard;

                if (c is Guna2CustomGradientPanel panel)
                {
                    if (IsGrey(panel.FillColor))
                    {
                        Color fill = insideCard ? CardInner : Card;
                        panel.FillColor = panel.FillColor2 = panel.FillColor3 = panel.FillColor4 = fill;
                        if (!insideCard)
                        {
                            panel.BorderRadius = Math.Max(panel.BorderRadius, 16);
                            panel.ShadowDecoration.Enabled = true;
                            panel.ShadowDecoration.Depth = 6;
                            panel.ShadowDecoration.Color = Color.FromArgb(60, 79, 70, 229);
                        }
                        childInside = true;
                    }
                }
                else if (c is Panel plain && IsGrey(plain.BackColor))
                {
                    plain.BackColor = Background;
                }
                else if (c is Guna2GradientButton gb)
                {
                    StyleButton(gb);
                }
                else if (c is Guna2Button b)
                {
                    StyleButton(b);
                }
                else if (c is Guna2TextBox tb)
                {
                    tb.BorderRadius = 8;
                    tb.BorderColor = Border;
                    tb.FocusedState.BorderColor = Primary;
                    tb.HoverState.BorderColor = PrimaryHi;
                    tb.ForeColor = TextDark;
                }
                else if (c is Guna2ComboBox cb)
                {
                    cb.BorderRadius = 8;
                    cb.BorderColor = Border;
                    cb.FocusedState.BorderColor = Primary;
                    StyleRowLabel(cb);
                }
                else if (c is TextBoxBase plainBox && !plainBox.Multiline)
                {
                    StyleInlineBox(plainBox);
                }
                else if (c is Guna2GroupBox group)
                {
                    group.BorderRadius = 10;
                    group.FillColor = Card;
                    group.BorderColor = Border;
                    group.CustomBorderColor = Primary;
                    group.ForeColor = Color.White;
                    group.Font = new Font("Segoe UI Semibold", 10F);
                    foreach (Control inner in group.Controls)
                    {
                        if (inner is Label gl)
                        {
                            gl.ForeColor = TextMuted;
                            gl.BackColor = Card;
                            gl.Font = new Font("Segoe UI Semibold", 10F);
                        }
                    }
                }
                else if (c is DataGridView grid)
                {
                    StyleGrid(grid);
                }
                else if (c is Chart chart)
                {
                    StyleChart(chart);
                }
                else if (c is Label big && big.AutoSize && big.Font.Size >= 20 && big.Name.StartsWith("lbl"))
                {
                    KeepInsideParent(big);
                }

                if (c.HasChildren) Walk(c, childInside);
            }
        }

        // old design: a rounded white pill (Guna2TextBox) with a label and a plain TextBox drawn on top of it
        private static void StyleInlineBox(TextBoxBase box)
        {
            box.BorderStyle = BorderStyle.None;
            box.BackColor = Card;
            box.ForeColor = TextDark;
            box.Font = new Font("Segoe UI", 10.5F);
            if (box.Parent == null) return;
            foreach (Control sibling in box.Parent.Controls)
            {
                if (sibling is Guna2TextBox pill && pill.Bounds.Contains(box.Bounds))
                {
                    pill.FillColor = Card;
                    box.Top = pill.Top + (pill.Height - box.Height) / 2;
                    foreach (Control l in box.Parent.Controls)
                    {
                        if (l is Label lbl && pill.Bounds.Contains(lbl.Bounds))
                        {
                            lbl.BackColor = Card;
                            lbl.ForeColor = TextMuted;
                            lbl.Font = new Font("Segoe UI Semibold", 10F);
                            lbl.Top = pill.Top + (pill.Height - lbl.Height) / 2;
                        }
                    }
                    break;
                }
            }
        }

        // label that sits to the left of a combo box in the same row
        private static void StyleRowLabel(Control box)
        {
            if (box.Parent == null) return;
            foreach (Control l in box.Parent.Controls)
            {
                if (l is Label lbl && lbl.Right <= box.Left + 4 && Math.Abs((lbl.Top + lbl.Height / 2) - (box.Top + box.Height / 2)) < 16)
                {
                    lbl.BackColor = Card;
                    lbl.ForeColor = TextMuted;
                    lbl.Font = new Font("Segoe UI Semibold", 10F);
                    lbl.Top = box.Top + (box.Height - lbl.Height) / 2;
                }
            }
        }

        private static bool IsGrey(Color c)
        {
            if (c.A == 0) return false;
            return Math.Abs(c.R - c.G) <= 10 && Math.Abs(c.G - c.B) <= 10 && c.R >= 90 && c.R <= 250;
        }

        private static void Recolor(Color current, out Color main, out Color hi)
        {
            if (current.R > 140 && current.G < 90 && current.B < 90 || (current.R > 90 && current.G < 30 && current.B < 30))
            { main = Danger; hi = DangerHi; }
            else if (current.G > 120 && current.R < 100 && current.B < 100)
            { main = Success; hi = SuccessHi; }
            else
            { main = Primary; hi = PrimaryHi; }
        }

        private static void StyleButton(Guna2GradientButton b)
        {
            Recolor(b.FillColor, out Color main, out Color hi);
            b.FillColor = main;
            b.FillColor2 = hi;
            b.BorderRadius = 10;
            b.ForeColor = Color.White;
            b.Animated = true;
            b.HoverState.FillColor = hi;
            b.HoverState.FillColor2 = main;
            b.Cursor = Cursors.Hand;
        }

        private static void StyleButton(Guna2Button b)
        {
            Recolor(b.FillColor, out Color main, out Color hi);
            b.FillColor = main;
            b.BorderRadius = 10;
            b.ForeColor = Color.White;
            b.Animated = true;
            b.HoverState.FillColor = hi;
            b.Cursor = Cursors.Hand;
        }

        public static void StyleGrid(DataGridView g)
        {
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Card;
            g.GridColor = Color.FromArgb(229, 231, 235);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.RowHeadersVisible = false;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 42;
            g.RowTemplate.Height = 36;
            g.AllowUserToResizeRows = false;
            g.RowsDefaultCellStyle = new DataGridViewCellStyle();
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var head = g.ColumnHeadersDefaultCellStyle;
            head.BackColor = Primary;
            head.ForeColor = Color.White;
            head.SelectionBackColor = Primary;
            head.SelectionForeColor = Color.White;
            head.Font = new Font("Segoe UI Semibold", 10F);
            head.Padding = new Padding(8, 0, 0, 0);

            var cell = g.DefaultCellStyle;
            cell.BackColor = Card;
            cell.ForeColor = TextDark;
            cell.SelectionBackColor = RowSelect;
            cell.SelectionForeColor = TextDark;
            cell.Font = new Font("Segoe UI", 10F);
            cell.Padding = new Padding(8, 0, 0, 0);

            g.AlternatingRowsDefaultCellStyle.BackColor = RowAlt;
            g.AlternatingRowsDefaultCellStyle.ForeColor = TextDark;
            g.AlternatingRowsDefaultCellStyle.SelectionBackColor = RowSelect;
            g.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextDark;

            if (g is Guna2DataGridView gg)
            {
                gg.ThemeStyle.HeaderStyle.BackColor = Primary;
                gg.ThemeStyle.HeaderStyle.ForeColor = Color.White;
                gg.ThemeStyle.HeaderStyle.Font = head.Font;
                gg.ThemeStyle.HeaderStyle.Height = 42;
                gg.ThemeStyle.RowsStyle.BackColor = Card;
                gg.ThemeStyle.RowsStyle.ForeColor = TextDark;
                gg.ThemeStyle.RowsStyle.SelectionBackColor = RowSelect;
                gg.ThemeStyle.RowsStyle.SelectionForeColor = TextDark;
                gg.ThemeStyle.RowsStyle.Font = cell.Font;
                gg.ThemeStyle.RowsStyle.Height = 36;
                gg.ThemeStyle.AlternatingRowsStyle.BackColor = RowAlt;
                gg.ThemeStyle.AlternatingRowsStyle.ForeColor = TextDark;
                gg.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = RowSelect;
                gg.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = TextDark;
                gg.ThemeStyle.GridColor = Color.FromArgb(229, 231, 235);
                gg.ThemeStyle.BackColor = Card;
            }
        }

        private static readonly Color[] Palette =
        {
            Color.FromArgb(79, 70, 229), Color.FromArgb(14, 165, 233), Color.FromArgb(16, 185, 129),
            Color.FromArgb(245, 158, 11), Color.FromArgb(239, 68, 68), Color.FromArgb(168, 85, 247)
        };

        public static void StyleChart(Chart chart)
        {
            chart.BackColor = Color.Transparent;
            chart.Palette = ChartColorPalette.None;
            chart.PaletteCustomColors = Palette;
            chart.Font = new Font("Segoe UI", 9F);
            foreach (ChartArea area in chart.ChartAreas)
            {
                area.BackColor = Color.Transparent;
                area.Area3DStyle.Enable3D = false;
                foreach (Axis ax in new[] { area.AxisX, area.AxisY })
                {
                    ax.MajorGrid.LineColor = Color.FromArgb(229, 231, 235);
                    ax.LineColor = Color.FromArgb(209, 213, 219);
                    ax.LabelStyle.ForeColor = TextMuted;
                }
                area.AxisX.MajorGrid.Enabled = false;
            }
            foreach (Legend l in chart.Legends) { l.BackColor = Color.Transparent; l.ForeColor = TextDark; }
            foreach (Series sr in chart.Series)
            {
                if (sr.ChartType == SeriesChartType.Line)
                {
                    sr.Color = Primary;
                    sr.BorderWidth = 3;
                    sr.MarkerStyle = MarkerStyle.Circle;
                    sr.MarkerSize = 8;
                    sr.MarkerColor = Primary;
                }
                else if (sr.ChartType == SeriesChartType.Doughnut)
                {
                    sr["DoughnutRadius"] = "55";
                    sr.BorderColor = Color.White;
                    sr.BorderWidth = 2;
                    sr.LabelForeColor = Color.White;
                    sr.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            }
        }

        private static void KeepInsideParent(Label label)
        {
            Font original = label.Font;
            label.TextChanged += (s, e) =>
            {
                if (label.Parent == null) return;
                label.Font = original;
                ShrinkToFit(label, Math.Max(40, label.Parent.Width - label.Left - 8));
            };
        }

        // keeps a big number inside its card by lowering the font size when the text is too wide
        public static void ShrinkToFit(Label label, int maxWidth)
        {
            float size = label.Font.Size;
            Font baseFont = label.Font;
            Font f = baseFont;
            while (size > 10 && TextRenderer.MeasureText(label.Text, f).Width > maxWidth)
            {
                size -= 1;
                f = new Font(baseFont.FontFamily, size, baseFont.Style);
            }
            label.Font = f;
        }
    }
}

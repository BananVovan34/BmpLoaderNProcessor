using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BmpLoaderNProcessor
{
    public partial class HistogramForm : Form
    {
        public HistogramForm(int[] histogram)
        {
            Text = "Гистограмма";

            Width = 400;
            Height = 600;

            var grid = new DataGridView();

            grid.Dock = DockStyle.Fill;

            grid.ReadOnly = true;

            grid.AllowUserToAddRows = false;

            grid.RowHeadersVisible = false;

            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            grid.Columns.Add("Brightness", "Яркость (k)");

            grid.Columns.Add("Count", "H[k]");

            for (int i = 0; i < 256; i++)
            {
                grid.Rows.Add(i, histogram[i]);
            }

            Controls.Add(grid);
        }
    }
}

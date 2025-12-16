using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ShapeMaker
{
    public partial class ResizerCir : Form
    {
        private Circle target;

        public ResizerCir(Circle circle)
        {
            InitializeComponent();
            this.target = circle;
        }

        private void submitForCircle_Click(object sender, EventArgs e)
        {
            int newRadius;

            if (int.TryParse(RadiusCir.Text, out newRadius) && newRadius > 0)
            {
                target.Radius = newRadius;

                Form1.resizeOrMove = null;
                this.DialogResult = DialogResult.OK;
                
            }
            MessageBox.Show("The Area is: " + this.target.CalculateArea().ToString("F2"), "Circle Area");
            this.Close();
        }
    }
}

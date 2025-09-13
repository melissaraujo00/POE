using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MouseEventUI.Forms
{
    public partial class MouseEventsForm : Form
    {
        public MouseEventsForm()
        {
            InitializeComponent();
        }

        private void testingButton_MouseHover(object sender, EventArgs e)
        {
            messageLabel.Text = "Evento mouse hover activado";
            testingButton.BackColor = Color.AliceBlue;
        }

        private void testingButton_MouseLeave(object sender, EventArgs e)
        {
            messageLabel.Text = "Evento mouse hover activado";
            testingButton.BackColor = Color.Beige;
        }
    }
}

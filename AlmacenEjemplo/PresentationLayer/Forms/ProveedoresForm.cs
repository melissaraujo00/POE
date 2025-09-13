using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayer.Services;

namespace PresentationLayer.Forms
{
    public partial class ProveedoresForm : Form
    {
        public ProveedoresService _proveedoresService;
        bool isEditing = false;
        public ProveedoresForm()
        {
            InitializeComponent();

            _proveedoresService = new ProveedoresService();
        }
    }
}

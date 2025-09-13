using System.Windows.Forms;

namespace Parcial2._0
{
    public partial class TardemarkForm : Form
    {
        private TardemarkService _tardemarkService;
        bool isEditing = false;

        public TardemarkForm()
        {
            InitializeComponent();
            _tardemarkService = new TrademarkService();
        }

    }

}


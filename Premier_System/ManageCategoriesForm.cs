using System.Windows.Forms;

namespace Premier_System
{
    public partial class ManageCategoriesForm : Form
    {
        public ManageCategoriesForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            AutoScroll = true;
        }
    }
}

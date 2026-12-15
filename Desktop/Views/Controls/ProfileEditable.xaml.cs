using DependencyPropertyGenerator;
using Desktop.Models;
using System.Windows.Controls;

namespace Desktop.Views.Controls
{
    [DependencyProperty<ProfileDefinition>("ProfileDefinition")]

    public partial class ProfileEditable : UserControl
    {
        public ProfileEditable()
        {
            InitializeComponent();
        }
    }
}

using Desktop.Models;
using DependencyPropertyGenerator;
using System.Windows.Controls;

namespace Desktop.Views.Controls
{
    [DependencyProperty<ProfileDefinition>("ProfileDefinition")]
    public partial class ProfileLayout : UserControl
    {
        public ProfileLayout()
        {
            InitializeComponent();
        }
    }
}

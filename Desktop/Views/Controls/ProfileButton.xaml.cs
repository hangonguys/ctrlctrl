using DependencyPropertyGenerator;
using Desktop.Models;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Controls;

namespace Desktop.Views.Controls
{
    [DependencyProperty<ButtonDefinition>("ButtonDefinition")]
    public partial class ProfileButton : UserControl
    {
        public ProfileButton()
        {
            InitializeComponent();
        }
    }
}

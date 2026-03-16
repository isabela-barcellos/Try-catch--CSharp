using System.Drawing;
using System.Linq.Expressions;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Aula04
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int a = int.Parse(EntradaA.Text);
                int b = int.Parse(EntradaB.Text);

                int conta = a / b;

                
                Resultado.Text = conta.ToString();
            }
            catch (FormatException)
            {
                Resultado.Text = "Erro: Digite números";
            }
            catch (DivideByZeroException)
            {
                Resultado.Text = "Erro: Divisão por 0";
            }
        }
    }
}
using DrogariaPDV.Models;
using System.Windows;
using System.Windows.Input;

namespace DrogariaPDV
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F2)
            {
                var janela = new BuscarProdutoWindow();
                janela.ShowDialog();
            }
            if (e.Key == Key.F5)
            {
                var janela = new CadastrarProdutoWindow();
                janela.ShowDialog();
            }
        }

    }
}

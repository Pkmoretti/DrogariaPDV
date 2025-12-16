using DrogariaPDV.Data;
using Microsoft.Data.Sqlite;
using System.Globalization;
using System.Windows;
using System.Windows.Input;

namespace DrogariaPDV
{
    public partial class CadastrarProdutoWindow : Window
    {
        public CadastrarProdutoWindow()
        {
            InitializeComponent();
            EanTextBox.Focus();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                Close();
                return;
            }

            if (e.Key == Key.F5)
            {
                SalvarProduto();
                e.Handled = true;
            }
        }

        private void SalvarProduto()
        {
            if (string.IsNullOrWhiteSpace(EanTextBox.Text) ||
                string.IsNullOrWhiteSpace(DescricaoTextBox.Text) ||
                string.IsNullOrWhiteSpace(PmcTextBox.Text))
            {
                MessageBox.Show("Preencha todos os campos.");
                return;
            }

            if (!decimal.TryParse(PmcTextBox.Text.Replace(",", "."),
                                  NumberStyles.Any,
                                  CultureInfo.InvariantCulture,
                                  out var pmc))
            {
                MessageBox.Show("PMC inválido.");
                return;
            }

            using var conn = Database.GetConnection();
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Produtos (EAN, Descricao, PMC)
                VALUES (@ean, @descricao, @pmc);
            ";

            cmd.Parameters.AddWithValue("@ean", EanTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@descricao", DescricaoTextBox.Text.Trim());
            cmd.Parameters.AddWithValue("@pmc", pmc);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Produto cadastrado com sucesso!");
            Close();
        }
    }
}

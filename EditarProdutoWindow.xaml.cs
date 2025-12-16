using DrogariaPDV.Data;
using DrogariaPDV.Models;
using System.Windows;

namespace DrogariaPDV
{
    public partial class EditarProdutoWindow : Window
    {
        private Produto _produtoOriginal;

        public EditarProdutoWindow(Produto produto)
        {
            InitializeComponent();

            _produtoOriginal = produto;

            EANTextBox.Text = produto.EAN;
            DescricaoTextBox.Text = produto.Descricao;
            PMCTextBox.Text = produto.PMC.ToString();
            PrecoFabricaTextBox.Text = produto.PrecoFabrica.ToString();

        }

        private void Salvar_Click(object sender, RoutedEventArgs e)
        {
            // Atualiza o objeto em memória
            _produtoOriginal.EAN = EANTextBox.Text.Trim();
            _produtoOriginal.Descricao = DescricaoTextBox.Text.Trim();
            _produtoOriginal.PMC = decimal.Parse(PMCTextBox.Text);
            _produtoOriginal.PrecoFabrica = decimal.Parse(PrecoFabricaTextBox.Text);

            // 🔽 AQUI entra o UPDATE 🔽
            using var conn = Database.GetConnection();
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE Produtos
                SET 
                    EAN = @EAN,
                    Descricao = @Descricao,
                    PMC = @PMC,
                    PrecoFabrica = @PrecoFabrica   
                WHERE Id = @Id
            ";

            cmd.Parameters.AddWithValue("@EAN", _produtoOriginal.EAN);
            cmd.Parameters.AddWithValue("@Descricao", _produtoOriginal.Descricao);
            cmd.Parameters.AddWithValue("@PMC", _produtoOriginal.PMC);
            cmd.Parameters.AddWithValue("@PrecoFabrica", _produtoOriginal.PrecoFabrica);
            cmd.Parameters.AddWithValue("@Id", _produtoOriginal.Id);

            cmd.ExecuteNonQuery();

            DialogResult = true;
            Close();
        }
    }
}

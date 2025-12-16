using DrogariaPDV.Data;
using DrogariaPDV.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Linq;


namespace DrogariaPDV
{
    public partial class BuscarProdutoWindow : Window
    {
        public BuscarProdutoWindow()
        {
            InitializeComponent();

            _todosProdutos = CarregarProdutos();
            ProdutosGrid.ItemsSource = _todosProdutos;
            ProdutosGrid.Focus();
        }

        private List<Produto> CarregarProdutos()
        {
            var produtos = new List<Produto>();

            using var conn = Database.GetConnection();
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT 
                    EAN,
                    Descricao,
                    PMC
                FROM Produtos;
            ";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                produtos.Add(new Produto
                {
                    EAN = reader.GetString(0),
                    Descricao = reader.GetString(1),
                    PMC = reader.GetDecimal(2)
                });
            }

            return produtos;
        }

        private List<Produto> _todosProdutos = new();
        private string _filtroAtual = "";

        private void Window_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            _filtroAtual += e.Text;
            AplicarFiltro();
            e.Handled = true;
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Back)
            {
                if (_filtroAtual.Length > 0)
                {
                    _filtroAtual = _filtroAtual[..^1];
                    AplicarFiltro();
                }
                e.Handled = true;
                return;
            }

            if (e.Key == Key.Escape)
            {
                _filtroAtual = "";
                ProdutosGrid.ItemsSource = _todosProdutos;
                FiltroTextBlock.Text = "Digite para buscar por EAN ou descrição";
                e.Handled = true;
                return;
            }

            if (e.Key == Key.Enter)
            {
                if (ProdutosGrid.Items.Count > 0)
                    ProdutosGrid.SelectedIndex = 0;

                DialogResult = true;
                Close();
                e.Handled = true;
            }
            if (e.Key == Key.F6 && ProdutosGrid.SelectedItem != null)
            {
                var produtoSelecionado = (Produto)ProdutosGrid.SelectedItem;

                var janelaEdicao = new EditarProdutoWindow(produtoSelecionado);
                janelaEdicao.ShowDialog();

                // Reaplica o filtro após editar
                AplicarFiltro();

                e.Handled = true;
                return;
            }
        }
        private void AplicarFiltro()
        {
            if (string.IsNullOrWhiteSpace(_filtroAtual))
            {
                ProdutosGrid.ItemsSource = _todosProdutos;
                FiltroTextBlock.Text = "Digite para buscar por EAN ou descrição";
                return;
            }

            var texto = _filtroAtual.ToLowerInvariant();

            var filtrados = _todosProdutos
                .Where(p =>
                    (!string.IsNullOrEmpty(p.Descricao) &&
                     p.Descricao.ToLowerInvariant().Contains(texto)) ||
                    (!string.IsNullOrEmpty(p.EAN) &&
                     p.EAN.Contains(texto)))
                .OrderBy(p =>
                {
                    var desc = p.Descricao?.ToLowerInvariant() ?? "";

                    // Prioridade:
                    // 0 = começa com
                    // 1 = contém
                    // 2 = resto
                    if (desc.StartsWith(texto))
                        return 0;

                    if (desc.Contains(texto))
                        return 1;

                    return 2;
                })
                .ThenBy(p => p.Descricao)
                .ToList();

            ProdutosGrid.ItemsSource = filtrados;
            FiltroTextBlock.Text = $"Buscando por: {_filtroAtual.ToUpper()}";
        }


    }
}

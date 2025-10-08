using Cafeteria.BLL;
using Cafeteria.ML.Genero;
using Cafeteria.ML.Produto;
using Cafeteria.ML.Pedido;
using System;
using System.Collections.Generic;

namespace Cafeteria.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Tela inicial com slogan e apresentação
            Console.Clear();
            Console.WriteLine("=========================================================");
            Console.WriteLine("                CAFETERIA DOCE AROMA");
            Console.WriteLine("=========================================================");
            Console.WriteLine();
            Console.WriteLine(" Café feito com alma e aroma de aconchego.");
            Console.WriteLine();
            Console.WriteLine("Pensando em oferecer praticidade e eficiência, desenvolvemos um sistema completo");
            Console.WriteLine("para o gerenciamento da cafeteria. Por meio deste programa, é possível realizar o controle");
            Console.WriteLine("de gêneros de produtos, cadastrar e gerenciar pedidos, além de manter tudo bem organizado.");
            Console.WriteLine("Tudo de forma simples, intuitiva e pensada para tornar o dia a dia da sua cafeteria");
            Console.WriteLine("ainda mais acolhedor e produtivo.");
            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para acessar o sistema...");
            Console.ReadKey();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=========================================================");
                Console.WriteLine("                 SISTEMA DA CAFETERIA");
                Console.WriteLine("=========================================================");
                Console.WriteLine("Bem-vindo(a)! Aqui você pode gerenciar seus gêneros, produtos e pedidos.");
                Console.WriteLine("Sinta o aroma do café e aproveite para organizar tudo com tranquilidade.");
                Console.WriteLine();
                Console.WriteLine("1 - Gerenciar Gêneros de Produtos");
                Console.WriteLine("2 - Gerenciar Produtos");
                Console.WriteLine("3 - Gerenciar Pedidos");
                Console.WriteLine("0 - Sair do Sistema");
                Console.WriteLine();
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": MenuGenero(); break;
                    case "2": MenuProduto(); break;
                    case "3": MenuPedido(); break;
                    case "0":
                        Console.WriteLine();
                        Console.WriteLine("Encerrando o sistema...");
                        Console.WriteLine("Obrigado por utilizar o sistema da Cafeteria Doce Aroma!");
                        Console.WriteLine("Esperamos que seu dia tenha o sabor de um bom café!");
                        return;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente e escolha uma opção do menu.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // ================= MENU DE GÊNEROS =================
        static void MenuGenero()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=========================================================");
                Console.WriteLine("                 GERENCIAR GÊNEROS");
                Console.WriteLine("=========================================================");
                Console.WriteLine("Aqui você pode cadastrar, visualizar e remover os gêneros dos produtos.");
                Console.WriteLine("Cada gênero ajuda a organizar melhor o cardápio da sua cafeteria!");
                Console.WriteLine();
                Console.WriteLine("1 - Listar Gêneros");
                Console.WriteLine("2 - Criar Novo Gênero");
                Console.WriteLine("3 - Deletar Gênero Existente");
                Console.WriteLine("0 - Voltar ao Menu Principal");
                Console.WriteLine();
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": ListarGeneros(); break;
                    case "2": CriarGenero(); break;
                    case "3": DeletarGenero(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Opção inválida. Pressione qualquer tecla para tentar novamente.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ListarGeneros()
        {
            Console.Clear();
            Console.WriteLine("=== LISTA DE GÊNEROS CADASTRADOS ===");
            var generos = GeneroBLL.ListarGeneros();

            if (generos.Count == 0)
                Console.WriteLine("Nenhum gênero cadastrado ainda. Que tal criar um novo?");
            else
            {
                Console.WriteLine("ID   | Nome                          | Descrição");
                Console.WriteLine("-------------------------------------------------------");

                foreach (var g in generos)
                {
                    string descricao = g.Descricao.Length > 40 ? g.Descricao.Substring(0, 40) + "..." : g.Descricao;
                    Console.WriteLine($"{g.Id,-4} | {g.Nome,-30} | {descricao}");
                }
            }

            Console.WriteLine("\nPressione qualquer tecla para voltar.");
            Console.ReadKey();
        }

        static void CriarGenero()
        {
            Console.Clear();
            Console.WriteLine("=== CADASTRO DE NOVO GÊNERO ===");
            Console.Write("Nome: ");
            string nome = Console.ReadLine();
            Console.Write("Descrição: ");
            string descricao = Console.ReadLine();

            try
            {
                GeneroBLL.CriarGenero(nome, descricao);
                Console.WriteLine("Gênero criado com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao criar gênero: " + ex.Message);
            }
            Console.ReadKey();
        }

        static void DeletarGenero()
        {
            Console.Clear();
            Console.Write("Digite o ID do gênero que deseja deletar: ");

            if (int.TryParse(Console.ReadLine(), out int id))
            {
                try
                {
                    GeneroBLL.DeletarGenero(id);
                    Console.WriteLine("Gênero removido com sucesso!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erro ao deletar gênero: " + ex.Message);
                }
            }
            else
            {
                Console.WriteLine("ID inválido. Tente novamente.");
            }
            Console.ReadKey();
        }

        // ================= MENU DE PRODUTOS =================
        static void MenuProduto()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=========================================================");
                Console.WriteLine("                 GERENCIAR PRODUTOS");
                Console.WriteLine("=========================================================");
                Console.WriteLine("Aqui você pode cadastrar novos produtos, listá-los ou removê-los do sistema.");
                Console.WriteLine("Atenção: produtos vinculados a pedidos em andamento não poderão ser excluídos.");
                Console.WriteLine();
                Console.WriteLine("1 - Listar Produtos");
                Console.WriteLine("2 - Criar Novo Produto");
                Console.WriteLine("3 - Deletar Produto");
                Console.WriteLine("0 - Voltar ao Menu Principal");
                Console.WriteLine();
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": ListarProdutos(); break;
                    case "2": CriarProduto(); break;
                    case "3": DeletarProduto(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Opção inválida.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ListarProdutos()
        {
            Console.Clear();
            Console.WriteLine("=== LISTA DE PRODUTOS CADASTRADOS ===");
            var produtos = ProdutoBLL.ListarProdutos();

            if (produtos.Count == 0)
            {
                Console.WriteLine("Nenhum produto cadastrado.");
            }
            else
            {
                Console.WriteLine("ID   | Nome                          | Preço     | Gênero");
                Console.WriteLine("---------------------------------------------------------------");

                foreach (var p in produtos)
                {
                    string nomeGenero = p.NomeGenero.Length > 35 ? p.NomeGenero.Substring(0, 35) + "..." : p.NomeGenero;
                    Console.WriteLine($"{p.Id,-4} | {p.Nome,-30} | R${p.Preco,8:F2} | {nomeGenero}");
                }
            }

            Console.ReadKey();
        }

        static void CriarProduto()
        {
            Console.Clear();
            Console.WriteLine("=== CADASTRO DE NOVO PRODUTO ===");
            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Preço: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal preco))
            {
                Console.WriteLine("Preço inválido.");
                return;
            }

            Console.Write("Tipo (1-Bebida, 2-Comida): ");
            if (!int.TryParse(Console.ReadLine(), out int tipo))
            {
                Console.WriteLine("Tipo inválido.");
                return;
            }

            Console.Write("Descrição: ");
            string descricao = Console.ReadLine();

            Console.Write("ID do Gênero: ");
            if (!int.TryParse(Console.ReadLine(), out int generoId))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            Console.Write("Tem Glúten (s/n): ");
            bool temGluten = Console.ReadLine().Trim().ToLower() == "s";

            Console.Write("Tipo de bebida (se aplicável): ");
            string tipoBebida = Console.ReadLine();

            try
            {
                ProdutoBLL.CriarProduto(nome, preco, tipo, descricao, generoId, temGluten, tipoBebida, DateTime.Now);
                Console.WriteLine("Produto criado com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao criar produto: " + ex.Message);
            }
            Console.ReadKey();
        }

        static void DeletarProduto()
        {
            Console.Clear();
            Console.WriteLine("=== REMOÇÃO DE PRODUTO ===");
            Console.WriteLine("Lembre-se: produtos vinculados a pedidos em andamento não poderão ser excluídos.\n");

            var produtos = ProdutoBLL.ListarProdutos();
            if (produtos.Count == 0)
            {
                Console.WriteLine("Nenhum produto cadastrado.");
                Console.ReadKey();
                return;
            }

            foreach (var p in produtos)
                Console.WriteLine($"ID: {p.Id} | Nome: {p.Nome} | Preço: R${p.Preco:F2}");

            Console.Write("\nDigite o ID do produto que deseja deletar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                Console.ReadKey();
                return;
            }

            try
            {
                var produto = ProdutoBLL.GetProdutoById(id);
                if (produto == null)
                {
                    Console.WriteLine("Produto não encontrado.");
                }
                else
                {
                    ProdutoBLL.DeletarProduto(id);
                    Console.WriteLine($"Produto '{produto.Nome}' removido com sucesso!");
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("constraint") || ex.Message.Contains("foreign"))
                {
                    Console.WriteLine("Não foi possível deletar o produto pois ele está vinculado a um pedido em andamento.");
                    Console.WriteLine("Remova primeiro o pedido que contém este produto para prosseguir com a exclusão.");
                }
                else
                {
                    Console.WriteLine("Erro ao deletar produto: " + ex.Message);
                }
            }

            Console.ReadKey();
        }

        // ================= MENU DE PEDIDOS =================
        static void MenuPedido()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=========================================================");
                Console.WriteLine("                  GERENCIAR PEDIDOS");
                Console.WriteLine("=========================================================");
                Console.WriteLine("Aqui você pode registrar, visualizar ou excluir pedidos.");
                Console.WriteLine("Porque cada pedido conta uma história — e toda história merece ser bem servida.");
                Console.WriteLine();
                Console.WriteLine("1 - Listar Pedidos");
                Console.WriteLine("2 - Criar Novo Pedido");
                Console.WriteLine("3 - Excluir Pedido");
                Console.WriteLine("0 - Voltar ao Menu Principal");
                Console.WriteLine();
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": ListarPedidos(); break;
                    case "2": CriarPedido(); break;
                    case "3": ExcluirPedido(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Opção inválida.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ListarPedidos()
        {
            Console.Clear();
            Console.WriteLine("=== LISTA DE PEDIDOS ===");
            var pedidos = PedidoBLL.ListarPedidos();

            if (pedidos.Count == 0)
            {
                Console.WriteLine("Nenhum pedido registrado ainda.");
            }
            else
            {
                foreach (var pedido in pedidos)
                {
                    Console.WriteLine($"Pedido ID: {pedido.Id} | Cliente: {pedido.Cliente} | Total: R${pedido.Total:F2} | Status: {pedido.Status}");
                    Console.WriteLine("Itens:");
                    foreach (var item in pedido.Itens)
                        Console.WriteLine($"  Produto: {item.ProdutoNome} | Quantidade: {item.Quantidade} | Subtotal: R${item.Subtotal:F2}");
                    Console.WriteLine("-----------------------------------------------------------------------------------");
                }
            }
            Console.ReadKey();
        }

        static void CriarPedido()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRO DE NOVO PEDIDO ===");
            Console.WriteLine("Deseja realmente registrar um novo pedido?");
            Console.Write("Digite 'S' para continuar ou qualquer outra tecla para voltar ao menu: ");
            string confirmacao = Console.ReadLine().Trim().ToUpper();

            if (confirmacao != "S")
            {
                Console.WriteLine("Voltando ao menu de pedidos...");
                Console.ReadKey();
                return;
            }

            Console.Write("Nome do Cliente: ");
            string cliente = Console.ReadLine();

            Pedido pedido = new Pedido(0, cliente, DateTime.Now, 1, 0);

            while (true)
            {
                Console.WriteLine("\nLista de Produtos Disponíveis:");
                var produtos = ProdutoBLL.ListarProdutos();

                if (produtos.Count == 0)
                {
                    Console.WriteLine("Não há produtos cadastrados.");
                    Console.ReadKey();
                    return;
                }

                foreach (var p in produtos)
                    Console.WriteLine($"ID: {p.Id} | Nome: {p.Nome} | Preço: R${p.Preco:F2}");

                int produtoId;

                while (true)
                {
                    Console.Write("\nDigite o ID do produto (0 para encerrar): ");

                    if (!int.TryParse(Console.ReadLine(), out produtoId))
                    {
                        Console.WriteLine("Valor inválido. Digite um número.");
                        continue;
                    }

                    if (produtoId == 0)
                        break;

                    if (!produtos.Exists(p => p.Id == produtoId))
                    {
                        Console.WriteLine("Produto não encontrado. Digite um ID válido.");
                        continue;
                    }

                    break;
                }

                if (produtoId == 0)
                    break;

                int quantidade;

                while (true)
                {
                    Console.Write("Quantidade: ");
                    if (!int.TryParse(Console.ReadLine(), out quantidade) || quantidade <= 0)
                    {
                        Console.WriteLine("Quantidade inválida. Digite um número maior que zero.");
                        continue;
                    }
                    break;
                }
                
                var produto = ProdutoBLL.GetProdutoById(produtoId);
                PedidoItem item = new PedidoItem(0, 0, produtoId, quantidade, produto.Preco);
                pedido.Itens.Add(item);
                Console.WriteLine($"Produto '{produto.Nome}' adicionado ao pedido!");
            }

            try
            {
                PedidoBLL.CriarPedido(pedido);
                Console.WriteLine("Pedido registrado com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao criar pedido: " + ex.Message);
            }

            Console.ReadKey();
        }

        static void ExcluirPedido()
        {
            Console.Clear();
            Console.WriteLine("=== EXCLUSÃO DE PEDIDO ===");
            var pedidos = PedidoBLL.ListarPedidos();

            if (pedidos.Count == 0)
            {
                Console.WriteLine("Nenhum pedido encontrado.");
                Console.ReadKey();
                return;
            }

            foreach (var pedido in pedidos)
                Console.WriteLine($"ID: {pedido.Id} | Cliente: {pedido.Cliente} | Total: R${pedido.Total:F2}");

            Console.Write("\nDigite o ID do pedido que deseja excluir: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                Console.ReadKey();
                return;
            }

            try
            {
                PedidoBLL.DeletarPedido(id);
                Console.WriteLine("Pedido excluído com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao excluir pedido: " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}

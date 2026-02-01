using System;
Console.Title = "Pizzaria Express - Interface de Autoatendimento";

bool operando = true;

while (operando)
{
  Console.Clear();
  ExibirCabecalho();
  Console.WriteLine("1. Iniciar Novo Pedido");
  Console.WriteLine("2. Ver Promoções do Dia");
  Console.WriteLine("0. Sair");
  Console.Write("\nEscolha uma opção para começar: ");

  string opcao = Console.ReadLine();

  switch (opcao)
  {
    case "1":
      FluxoPedido();
      break;
    case "2":
      ExibirPromocoes();
      break;
    case "0":
      operando = false;
      break;
    default:
      NotificarErro("Opção inválida! Tente novamente.");
      break;
  }
}

void FluxoPedido()
{
  const string SAIR = "C";
  string instrucaoSair = $"\n(Ou digite '{SAIR}' para cancelar o pedido atual)";

  // --- PASSO 1: TAMANHO ---
  Console.Clear();
  Console.WriteLine("=== PASSO 1: ESCOLHA O TAMANHO ===");
  Console.WriteLine("P - Pequena | M - Média | G - Grande");
  Console.WriteLine(instrucaoSair);
  Console.Write("\nDigite a letra: ");
  string tamanho = Console.ReadLine().ToUpper();

  if (tamanho == SAIR) { if (ConfirmarCancelamento()) return; else { FluxoPedido(); return; } }

  if (tamanho != "P" && tamanho != "M" && tamanho != "G")
  {
    NotificarErro("Tamanho inválido.");
    FluxoPedido(); // Reinicia o fluxo para evitar que o usuário se perca
    return;
  }

  // --- PASSO 2: SABOR ---
  Console.Clear();
  Console.WriteLine($"--- TAMANHO SELECIONADO: {tamanho} ---");
  Console.WriteLine("=== PASSO 2: ESCOLHA O SABOR ===");
  Console.WriteLine("1. Margherita | 2. Pepperoni | 3. Frango com Catupiry");
  Console.WriteLine(instrucaoSair);
  Console.Write("\nDigite o número: ");
  string sabor = Console.ReadLine().ToUpper();

  if (sabor == SAIR) { if (ConfirmarCancelamento()) return; }

  // Feedback visual de processamento
  Console.WriteLine("\n[IHC] Verificando disponibilidade dos ingredientes...");
  System.Threading.Thread.Sleep(1500);

  ExibirConfirmacao(tamanho, sabor);
}

// Nova funcionalidade: Prevenção de Erro (Heurística de Nielsen)
bool ConfirmarCancelamento()
{
  Console.ForegroundColor = ConsoleColor.Red;
  Console.Write("\n⚠️ Tem certeza que deseja cancelar o pedido? (S/N): ");
  Console.ResetColor();
  string resposta = Console.ReadLine().ToUpper();

  if (resposta == "S")
  {
    Console.WriteLine("\nPedido cancelado. Voltando ao menu...");
    System.Threading.Thread.Sleep(1000);
    return true;
  }
  return false;
}

void ExibirConfirmacao(string t, string s)
{
  Console.Clear();
  Console.BackgroundColor = ConsoleColor.DarkGreen;
  Console.WriteLine("========================================");
  Console.WriteLine("        PEDIDO FINALIZADO COM SUCESSO!  ");
  Console.WriteLine("========================================");
  Console.ResetColor();

  string saborNome = s switch
  {
    "1" => "Margherita",
    "2" => "Pepperoni",
    "3" => "Frango com Catupiry",
    _ => "Especial do Chef"
  };

  Console.WriteLine($"\nResumo: Pizza {t} de {saborNome}.");
  Console.WriteLine("Pressione qualquer tecla para voltar ao início.");
  Console.ReadKey();
}

void NotificarErro(string mensagem)
{
  Console.ForegroundColor = ConsoleColor.Yellow;
  Console.WriteLine($"\n[AVISO]: {mensagem}");
  Console.ResetColor();
  Console.WriteLine("Pressione uma tecla para continuar...");
  Console.ReadKey();
}

void ExibirPromocoes()
{
  Console.Clear();
  Console.WriteLine(">>> PROMOÇÕES DE HOJE <<<");
  Console.WriteLine("- Terça em Dobro: Peça uma G e ganhe uma P.");
  Console.WriteLine("\nPressione qualquer tecla para voltar.");
  Console.ReadKey();
}

void ExibirCabecalho()
{
  Console.WriteLine("****************************************");
  Console.WriteLine("* PIZZARIA EXPRESS           *");
  Console.WriteLine("****************************************\n");
}
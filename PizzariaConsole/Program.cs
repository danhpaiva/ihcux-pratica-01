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

static void FluxoPedido()
{
  Console.Clear();
  Console.WriteLine("=== PASSO 1: ESCOLHA O TAMANHO ===");
  Console.WriteLine("P - Pequena (4 fatias)");
  Console.WriteLine("M - Média (6 fatias)");
  Console.WriteLine("G - Grande (8 fatias)");
  Console.Write("\nDigite a letra correspondente: ");
  string tamanho = Console.ReadLine().ToUpper();

  // IHC: Validação de entrada para evitar que o sistema avance com dados nulos
  if (tamanho != "P" && tamanho != "M" && tamanho != "G")
  {
    NotificarErro("Tamanho não reconhecido. Retornando ao menu.");
    return;
  }

  Console.Clear();
  Console.WriteLine($"--- VOCÊ ESCOLHEU O TAMANHO: {tamanho} ---");
  Console.WriteLine("=== PASSO 2: ESCOLHA O SABOR ===");
  Console.WriteLine("1. Margherita (Tomate, Manjericão, Queijo)");
  Console.WriteLine("2. Pepperoni (Pepperoni, Queijo, Orégano)");
  Console.WriteLine("3. Frango com Catupiry");
  Console.Write("\nDigite o número do sabor: ");
  string sabor = Console.ReadLine();

  // Simulação de processamento (Feedback visual)
  Console.WriteLine("\nProcessando seu pedido...");
  System.Threading.Thread.Sleep(3500);

  ExibirConfirmacao(tamanho, sabor);
}

static void ExibirConfirmacao(string t, string s)
{
  Console.Clear();
  Console.BackgroundColor = ConsoleColor.DarkGreen;
  Console.WriteLine("========================================");
  Console.WriteLine("        PEDIDO CONFIRMADO!             ");
  Console.WriteLine("========================================");
  Console.ResetColor();

  string saborNome = (s == "1") ? "Margherita" : (s == "2") ? "Pepperoni" : "Frango/Catupiry";

  Console.WriteLine($"\nResumo: Pizza {t} de {saborNome}.");
  Console.WriteLine("Tempo estimado: 30-40 minutos.");
  Console.WriteLine("\nObrigado pela preferência!");
  Console.WriteLine("\nPressione qualquer tecla para finalizar.");
  Console.ReadKey();
}

static void NotificarErro(string mensagem)
{
  Console.ForegroundColor = ConsoleColor.Yellow;
  Console.WriteLine($"\n[AVISO]: {mensagem}");
  Console.ResetColor();
  Console.WriteLine("Pressione uma tecla para continuar...");
  Console.ReadKey();
}

static void ExibirPromocoes()
{
  Console.Clear();
  Console.WriteLine(">>> PROMOÇÕES DE HOJE <<<");
  Console.WriteLine("- Terça em Dobro: Peça uma G e ganhe uma P.");
  Console.WriteLine("- Taxa de entrega grátis para o Centro.");
  Console.WriteLine("\nPressione qualquer tecla para voltar.");
  Console.ReadKey();
}

static void ExibirCabecalho()
{
  Console.WriteLine("****************************************");
  Console.WriteLine("* PIZZARIA EXPRESS            *");
  Console.WriteLine("****************************************\n");
}
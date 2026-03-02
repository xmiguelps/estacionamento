using estacionamento;

Veiculos cliente = null;
string veiculo = "";
int num = 0;

Pix pix = new Pix();
Cartao cartao = new Cartao();
Dinheiro dinheiro = new Dinheiro();

while (veiculo != "Moto" || veiculo != "moto" || veiculo != "Carro" || veiculo != "carro")
{
    Console.Write("Digite seu veiculo: ");
    veiculo = Console.ReadLine();
    Console.Write("Digite a placa do seu veiculo: ");
    string placa = Console.ReadLine();
    Console.Write("Digite sua marca: ");
    string marca = Console.ReadLine();
    Console.Write("Digite o modelo do seu veiculo: ");
    string modelo = Console.ReadLine();
    Console.Write("Digite quantas horas voce ficou no estacionamento: ");
    int horas = int.Parse(Console.ReadLine());
    Console.WriteLine("Fazendo analise dos dados......");
    if (veiculo == "Moto"  || veiculo == "moto")
    {
        cliente = new Moto(placa, marca, modelo, horas);
        break;   
    } 
    else if (veiculo == "Carro" || veiculo == "carro")
    {
        cliente = new Carro(placa, marca, modelo, horas);
        break;
    }
    else
    {
        Console.WriteLine("Algum dado esta incorreto, tente novamente");
    }
}
Console.WriteLine("Por qual metodo de pagamento voce gostaria de pagar?");
        Console.WriteLine("Digite 1 para pagar no pix");
        Console.WriteLine("Digite 2 para pagar no cartão");
        Console.WriteLine("Digite 3 para pagar no dinheiro");
        num = int.Parse(Console.ReadLine());
        switch (num)
        {
            case 1:
                pix.FinalizarPagamento(cliente.CalcularPreco());
                break;
            
            case 2:
                cartao.FinalizarPagamento(cliente.CalcularPreco());
                break;

            case 3:
                dinheiro.FinalizarPagamento(cliente.CalcularPreco());
                break;
        }

/*
// Primeira Solução
Jogador p1 = new Jogador() { Nome = "Jogador 1" };
Jogador p2 = new Jogador() { Nome = "Jogador 2" };

p1.Escolha = Mao.Pedra;
p2.Escolha = Mao.Papel;
Rodada(p1,p2);

p1.Escolha = Mao.Tesoura;
p2.Escolha = Mao.Papel;
Rodada(p1, p2);

p1.Escolha = Mao.Tesoura;
p2.Escolha = Mao.Pedra;
Rodada(p1, p2);

p1.Escolha = Mao.Papel;
p2.Escolha = Mao.Pedra;
Rodada(p1, p2);

p1.Escolha = Mao.Papel;
p2.Escolha = Mao.Tesoura;
Rodada(p1, p2);


void Rodada(Jogador j1, Jogador j2)
{
    if (j1.Escolha == null || j2.Escolha == null) 
    {
        return;
    }

    if(j1.Escolha == j2.Escolha)
    {
        return;
    }

    if (j1.Escolha == j2.Escolha-1)
    {
        j1.Pontuacao++;
        Console.WriteLine("Jogador 1 ganhou a rodada -> "+j1.Escolha.ToString()+" ganha de "+ j2.Escolha.ToString());
        return;
    }
    else 
    {
        j2.Pontuacao++;
        Console.WriteLine("Jogador 2 ganhou a rodada -> " + j2.Escolha.ToString() + " ganha de " + j1.Escolha.ToString());
        return;
    }
}

public class Jogador 
{
    public string Nome { get; set; }
    public Mao Escolha { get; set; }
    public int Pontuacao { get; set; }
}
public enum Mao
{
    Tesoura,
    Papel,
    Pedra
}

*/

//Segunda Solução
Escolha Tesoura = new Escolha { Escolhido = Forma.Tesoura, Vence = new List<Forma> { Forma.Papel, Forma.Lagarto } };
Escolha Papel = new Escolha { Escolhido = Forma.Papel, Vence = new List<Forma> { Forma.Pedra, Forma.Spock } };
Escolha Pedra = new Escolha { Escolhido = Forma.Pedra, Vence = new List<Forma> { Forma.Tesoura, Forma.Lagarto } };
Escolha Lagarto = new Escolha { Escolhido = Forma.Lagarto, Vence = new List<Forma> { Forma.Spock, Forma.Papel } };
Escolha Spock = new Escolha { Escolhido = Forma.Spock, Vence = new List<Forma> { Forma.Tesoura, Forma.Pedra } };

List<Forma> todasAsFormas = Enum.GetValues(typeof(Forma)).Cast<Forma>().ToList();

foreach (var forma1 in todasAsFormas)
{
    foreach (var forma2 in todasAsFormas)
    {
        Jogador p1 = new Jogador { Nome = "Jogador 1", Mao = ObterEscolha(forma1) };
        Jogador p2 = new Jogador { Nome = "Jogador 2", Mao = ObterEscolha(forma2) };

        Console.WriteLine($"Teste: {forma1} vs {forma2}");
        Rodada(p1, p2);
    }
}

Escolha ObterEscolha(Forma forma)
{
    return forma switch
    {
        Forma.Tesoura => new Escolha { Escolhido = Forma.Tesoura, Vence = new List<Forma> { Forma.Papel, Forma.Lagarto } },
        Forma.Papel => new Escolha { Escolhido = Forma.Papel, Vence = new List<Forma> { Forma.Pedra, Forma.Spock } },
        Forma.Pedra => new Escolha { Escolhido = Forma.Pedra, Vence = new List<Forma> { Forma.Tesoura, Forma.Lagarto } },
        Forma.Lagarto => new Escolha { Escolhido = Forma.Lagarto, Vence = new List<Forma> { Forma.Spock, Forma.Papel } },
        Forma.Spock => new Escolha { Escolhido = Forma.Spock, Vence = new List<Forma> { Forma.Tesoura, Forma.Pedra } }
    };
}


void Rodada(Jogador j1, Jogador j2)
{
    if (j1.Mao == null || j2.Mao == null)
    {
        Console.WriteLine("Jogadores não escolheram!");
        return;
    }

    if (j1.Mao.Escolhido == j2.Mao.Escolhido)
    {
        Console.WriteLine("Empate de " + j1.Mao.Escolhido + "!");
    }
    else if (j1.Mao.Vence.Contains(j2.Mao.Escolhido))
    {
        Console.WriteLine($"{j1.Mao.Escolhido} venceu!");
    }
    else
    {
        Console.WriteLine($"{j2.Mao.Escolhido} venceu!");
    }

    Console.WriteLine("");
}
public class Jogador
{
    public string Nome { get; set; }
    public Escolha Mao { get; set; }
    public int Pontuacao { get; set; }
}
public enum Forma
{
    Tesoura,
    Papel,
    Pedra,
    Spock,
    Lagarto
}

public class Escolha
{
    public Forma Escolhido { get; set; }
    public List<Forma> Vence { get; set; }
}
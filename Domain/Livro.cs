namespace Motor_gestao_biblioteca.Domain;

public class Livro
{
    public string Isbn{get; set;} = string.Empty;
    public string Titulo{get; set;} = string.Empty;
    public string Autor{get; set;} = string.Empty;
    public int AnoPublicacao{get; set;}

    public int QuantidadeTotal{get; private set;}

    public bool QuantidadeDisponivel => QuantidadeTotal > 0; 

    public Livro(string isbn, string titulo, string autor, int anoPublicacao, int quantidadeInicial = 1)
    {
        if (quantidadeInicial < 0)
        throw new ArgumentException("A quantidade inicial não pode ser negativo.", nameof(quantidadeInicial));
        Isbn = isbn;
        Titulo = titulo;
        Autor = autor;
        AnoPublicacao = anoPublicacao;
        QuantidadeTotal = quantidadeInicial;
    }

    public void ReservarExemplar()
    {
        if(QuantidadeTotal <= 0)
        throw new InvalidOperationException($"Não há exemeplares disponíveis para o livro '{Titulo}'.");

        QuantidadeTotal--;
    }

    public void DevolverExemplar()
    {
        QuantidadeTotal++;
    }



}
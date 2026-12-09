namespace Motor_gestao_biblioteca.Domain;

public class Emprestimo
{
    public string LivroIsbn {get; private set;} = string.Empty;
    public int LeitorMatricula{get; private set;}
    
    public DateTime DataEmprestimo{get; private set;} = DateTime.Now;
    public DateTime DataPrevistaDevolucao{get; private set;} 
    public DateTime? DataDevolucaoReal {get; private set;}

    public bool EstaAtivo => DataDevolucaoReal is null;

    public bool EstaAtrasado => EstaAtivo && DateTime.Now > DataPrevistaDevolucao;

    public int DiasAtraso => EstaAtrasado ? (DateTime.Now.Date - DataPrevistaDevolucao.Date).Days : 0;

    public Emprestimo(string livroIsbn, int leitorMatricula, int diasPrazo = 7)
    {
        if (string.IsNullOrWhiteSpace(livroIsbn))
        throw new ArgumentException("O ISBN do livro é obrigatório", nameof(livroIsbn));

        if (leitorMatricula <= 0)
        throw new ArgumentException ("A matrícula do leitor deve ser válida", nameof(leitorMatricula));

        LivroIsbn = livroIsbn;
        LeitorMatricula = leitorMatricula;
        DataEmprestimo = DateTime.Now;
        DataPrevistaDevolucao = DataEmprestimo.AddDays(diasPrazo);

        
    }

    public void FinalizarDevolucao()
    {
        if(!EstaAtivo)
        throw new InvalidOperationException("Este empréstimo já foi finalizado anteriormente.");
        DataDevolucaoReal = DateTime.Now;
    }

}
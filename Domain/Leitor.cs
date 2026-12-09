namespace Motor_gestao_biblioteca.Domain;

public class Leitor
{
    public int Matricula{get; set;}
    public string Nome{get; set;} = string.Empty;
    public string Email{get; set;} = string.Empty;
    public int TotalEmprestimo{get; private set;}

    public int EmprestimosAtivos => TotalEmprestimo++;
   

 public Leitor(int matricula, string nome, string email, int totalEmprestimo = 0)
    {
        Matricula = matricula;
        Nome = nome;
        Email = email;
        TotalEmprestimo = totalEmprestimo;
    }

public void PodeEmprestar()
    {
        if(TotalEmprestimo >= 3)
        {
            throw new InvalidOperationException("Leitor excedeu limite de empréstimos (máximo de 3 livros). Necessário realizar pelo menos uma devolução.");
        }
    }

}
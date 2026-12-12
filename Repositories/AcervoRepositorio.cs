using System;
using System.Collections.Generic; 
using Motor_gestao_biblioteca.Domain;
namespace Motor_gestao_biblioteca.Repositories;
public class AcervoRepositorio
{
    private readonly List<Livro> _livros = new();
    public void Adicionar(Livro livro)
    {
        if(livro is null)
        throw new ArgumentNullException(nameof(livro), "O livro não pode ser nulo.");

        _livros.Add(livro);
    }

    public Livro? BuscarPorIsbn(string Isbn)
    {
        if (string.IsNullOrWhiteSpace(Isbn))
        return null;

        string IsbnBusca = Isbn.Trim();
        foreach(var livro in _livros)
        {
            if(livro.Isbn.Trim().Equals(IsbnBusca, StringComparison.OrdinalIgnoreCase))
            return livro;
        }
        return null;
    }
     private readonly List<Leitor> _leitor = new();
     public void AdicionarLeitor(Leitor leitor)
    {
        if (leitor is null)
        
        throw new ArgumentNullException(nameof(leitor),"Os dados do leitor não podem estar vazios");
            
        _leitor.Add(leitor);
        
    }
    public Leitor? BuscarPorMatricula(string matricula)
    {
        if (string.IsNullOrWhiteSpace(matricula))
            return null;

        string matriculaBusca = matricula.Trim();

        foreach (var leitor in _leitor)
        {
            if (leitor.Matricula.Trim().Equals(matriculaBusca, StringComparison.OrdinalIgnoreCase))
                return leitor;
        }

        return null;
        
    }
}
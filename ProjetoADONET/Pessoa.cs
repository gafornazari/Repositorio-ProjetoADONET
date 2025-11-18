using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoADONET
{
    public class Pessoa
    {
        public int Id{ get; private set; }
        public string Nome { get; private set; }
        public string Cpf { get; private set; }
        public DateOnly DataNascimento { get; private set; }
        public List<Telefone> Telefones { get; private set; } = new List<Telefone>();
        public List<Endereco> Enderecos { get; private set; } = new List<Endereco>();

        public Pessoa(string nome, string cpf, DateOnly dataNascimento, List<Telefone> telefone)
        {
            Nome = nome;
            Cpf = cpf;
            DataNascimento = dataNascimento;
            Telefones = telefone;
        }

        public Pessoa(string nome, string cpf, DateOnly dataNascimento)
        {
            Nome = nome;
            Cpf = cpf;
            DataNascimento = dataNascimento;
            Telefones = new List<Telefone>();
        }


        public void SetId(int id)
        {
            Id = id;
        }

        public override string ToString()
        {
            return $"Id: {Id}\nNome:{Nome}\nCPF: {Cpf}\nData Nascimento: {DataNascimento}\n" +
                $"Telefones: {string.Join("\n", Telefones.Select(x => x.ToString()))}";
        }
    }
}

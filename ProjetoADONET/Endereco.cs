namespace ProjetoADONET
{
    public class Endereco
    {
        public int Id { get; set; }
        public string Logradouro { get; set; }
        public int? Numero { get; set; }
        public string? Complemento { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public string CEP { get; set; }
        public int PessoaId { get; set; }

        public Endereco(string logradouro, string bairro, string cidade,
            string estado, string cep, int pessoaId, int? numero = null, string? complemento = null)
        {
            Logradouro = logradouro;
            Numero = numero;
            Complemento = complemento;
            Bairro = bairro;
            Cidade = cidade;
            Estado = estado;
            CEP = cep;
            PessoaId = pessoaId;
        }

        public override string ToString()
        {
            return $"Logradouro: {Logradouro}\nNumero: {Numero}\nComplemento: {Complemento}" +
                $"\nBairro: {Bairro}\nCidade: {Cidade}\nEstado: {Estado}\nCEP: {CEP}";
        }
    }
}
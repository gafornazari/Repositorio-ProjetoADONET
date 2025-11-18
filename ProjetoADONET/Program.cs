using Microsoft.Data.SqlClient;
using ProjetoADONET;
using System.Data;
using System.Data.SqlTypes;

var connection = new SqlConnection(DBConnection.GetConnectionString());

//#region "Insert"

//var pessoa = new Pessoa("Ana Alicia", "45333900234", new DateOnly(2001, 7, 23), new List<Telefone>());

//var sqlInsertPessoa = $"INSERT INTO Pessoas (nome, cpf, dataNascimento) VALUES (@Nome, @Cpf, @DataNascimento); " +
//    $"SELECT SCOPE_IDENTITY();";

//connection.Open();

//var command = new SqlCommand(sqlInsertPessoa, connection);
//command.Parameters.AddWithValue("@Nome", pessoa.Nome);
//command.Parameters.AddWithValue("@Cpf", pessoa.Cpf);
//command.Parameters.AddWithValue("@DataNascimento", pessoa.DataNascimento);

//var pessoaId = Convert.ToInt32(command.ExecuteScalar());

//var telefone = new Telefone("14", "987759921", "Celular", pessoaId);

//var sqlInsertTelefone = $"INSERT INTO Telefones (ddd, numero, tipo, pessoaId) VALUES (@DDD, @Numero, @Tipo, @PessoaId)";

//command = new SqlCommand(sqlInsertTelefone, connection);
//command.Parameters.AddWithValue("@DDD", telefone.Ddd);
//command.Parameters.AddWithValue("@Numero", telefone.Numero);
//command.Parameters.AddWithValue("@Tipo", telefone.Tipo);
//command.Parameters.AddWithValue("@PessoaId", telefone.PessoaId);

//command.ExecuteNonQuery();

//connection.Close();

//#endregion

#region Select
connection.Open();

var sqlSelectPessoas = "SELECT id, nome, cpf, dataNascimento FROM Pessoas";

var command = new SqlCommand(sqlSelectPessoas, connection);

var reader = command.ExecuteReader();

while (reader.Read())
{
    var pessoaLida = new Pessoa(
        reader.GetString(1), //nome
        reader.GetString(2), //cpf
        DateOnly.FromDateTime(reader.GetDateTime(3))//dataNascimento
        );
    pessoaLida.SetId(reader.GetInt32(0)); //id

    Console.WriteLine(pessoaLida);
}

connection.Close();

#endregion

Console.WriteLine("-----------------------------------------");


#region Select com telefone
connection.Open();

var sqlSelectPessoasTelefones = "SELECT Pessoas.Id, Pessoas.nome, Pessoas.cpf, Pessoas.dataNascimento," +
    " Telefones.ddd, Telefones.numero, Telefones.tipo, Telefones.PessoaId " +
    "FROM Pessoas JOIN Telefones ON Telefones.PessoaId = Pessoas.Id";

command = new SqlCommand(sqlSelectPessoasTelefones, connection);

reader = command.ExecuteReader();

var pessoas = new List<Pessoa>();
while (reader.Read())
{
    var telefones = new List<Telefone>
    {
        new Telefone(
            reader.GetString(4),
            reader.GetString(5),
            reader.GetString(6),
            reader.GetInt32(7))
    };

    if (pessoas.Where(x => x.Id == reader.GetInt32(0)).Any())
    {
        var pessoatel = pessoas.Find(x => x.Id == reader.GetInt32(0));

        pessoatel.Telefones.Add(telefones.Last());
        continue;
    }

    pessoas.Add(new Pessoa(
        reader.GetString(1),
        reader.GetString(2),
        DateOnly.FromDateTime(reader.GetDateTime(3)),
        telefones
        ));

    var p = pessoas.Where(x => true).Last();
    p.SetId(reader.GetInt32(0));
}

pessoas.ForEach(x => Console.WriteLine(x));

connection.Close();

#endregion

#region Update

connection.Open();

var sqlUpdatePessoa = "UPDATE Pessoas SET nome = @Nome WHERE id = @Id";

command = new SqlCommand(sqlUpdatePessoa, connection);

command.Parameters.AddWithValue("@Nome", "Heitor Silva Moraes");
command.Parameters.AddWithValue("@Id", 1);
//command.ExecuteNonQuery();
connection.Close();

#endregion

#region Delete

connection.Open();

var sqlDeletePessoa = "DELETE FROM Pessoas WHERE id = @Id";

command = new SqlCommand(sqlDeletePessoa, connection);

command.Parameters.AddWithValue("@Id", 3);
//command.ExecuteNonQuery();

connection.Close();


#endregion

#region Insert Enderecos



#endregion
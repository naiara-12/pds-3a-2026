using AppWebExemplo.Configs;
using AppWebExemplo.Model;
using MySql.Data.MySqlClient;

namespace AppWebExemplo.DAO
{
    public class VeiculoDAO
    {
        private readonly Conexao _conexao;

        public VeiculoDAO(Conexao conexao)
        {
            _conexao = conexao;
        }

        // READ: devolve todos os veículos
        public List<Veiculo> Listar()
        {
            try
            {
                var lista = new List<Veiculo>();

                using var con = _conexao.GetConnection();

                string sql = "SELECT * FROM veiculos ORDER BY id_vei";
                using var comando = con.CreateCommand();
                comando.CommandText = sql;

                using var leitor = comando.ExecuteReader();

                while (leitor.Read())
                {
                    lista.Add(MontarVeiculo(leitor));
                }

                return lista;
            }
            catch
            {
                throw;
            }
        }

        // READ: devolve um veículo pelo id (ou null se não existir)
        public Veiculo? BuscarPorId(int id)
        {
            try
            {
                using var con = _conexao.GetConnection();

                string sql = "SELECT * FROM veiculos WHERE id_vei = @id";
                using var comando = con.CreateCommand();
                comando.CommandText = sql;
                comando.Parameters.AddWithValue("@id", id);

                using var leitor = comando.ExecuteReader();

                Veiculo? veiculo = null;

                if (leitor.Read())
                {
                    veiculo = MontarVeiculo(leitor);
                }

                return veiculo;
            }
            catch
            {
                throw;
            }
        }

        // CREATE: grava um novo veículo
        public void Inserir(Veiculo veiculo)
        {
            try
            {
                using var con = _conexao.GetConnection();

                string sql = @"INSERT INTO veiculos
                    (placa_vei, marca_vei, modelo_vei, ano_vei, cor_vei, combustivel_vei, quilometragem_vei, valor_vei)
                    VALUES
                    (@placa, @marca, @modelo, @ano, @cor, @combustivel, @quilometragem, @valor)";

                using var comando = con.CreateCommand();
                comando.CommandText = sql;
                comando.Parameters.AddWithValue("@placa", veiculo.Placa);
                comando.Parameters.AddWithValue("@marca", veiculo.Marca);
                comando.Parameters.AddWithValue("@modelo", veiculo.Modelo);
                comando.Parameters.AddWithValue("@ano", veiculo.Ano!.Value);
                comando.Parameters.AddWithValue("@cor", veiculo.Cor);
                comando.Parameters.AddWithValue("@combustivel", veiculo.Combustivel);
                comando.Parameters.AddWithValue("@quilometragem", veiculo.Quilometragem!.Value);
                comando.Parameters.AddWithValue("@valor", veiculo.Valor!.Value);

                comando.ExecuteNonQuery();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                // 1062 = entrada duplicada (a placa é UNIQUE no banco)
                throw new InvalidOperationException("Já existe um veículo cadastrado com esta placa.");
            }
            catch
            {
                throw;
            }
        }

        // UPDATE: altera um veículo existente
        public void Atualizar(Veiculo veiculo)
        {
            try
            {
                using var con = _conexao.GetConnection();

                string sql = @"UPDATE veiculos SET
                    placa_vei = @placa,
                    marca_vei = @marca,
                    modelo_vei = @modelo,
                    ano_vei = @ano,
                    cor_vei = @cor,
                    combustivel_vei = @combustivel,
                    quilometragem_vei = @quilometragem,
                    valor_vei = @valor
                    WHERE id_vei = @id";

                using var comando = con.CreateCommand();
                comando.CommandText = sql;
                comando.Parameters.AddWithValue("@placa", veiculo.Placa);
                comando.Parameters.AddWithValue("@marca", veiculo.Marca);
                comando.Parameters.AddWithValue("@modelo", veiculo.Modelo);
                comando.Parameters.AddWithValue("@ano", veiculo.Ano!.Value);
                comando.Parameters.AddWithValue("@cor", veiculo.Cor);
                comando.Parameters.AddWithValue("@combustivel", veiculo.Combustivel);
                comando.Parameters.AddWithValue("@quilometragem", veiculo.Quilometragem!.Value);
                comando.Parameters.AddWithValue("@valor", veiculo.Valor!.Value);
                comando.Parameters.AddWithValue("@id", veiculo.Id);

                comando.ExecuteNonQuery();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                throw new InvalidOperationException("Já existe um veículo cadastrado com esta placa.");
            }
            catch
            {
                throw;
            }
        }

        // DELETE: remove um veículo pelo id
        public void Excluir(int id)
        {
            try
            {
                using var con = _conexao.GetConnection();

                string sql = "DELETE FROM veiculos WHERE id_vei = @id";
                using var comando = con.CreateCommand();
                comando.CommandText = sql;
                comando.Parameters.AddWithValue("@id", id);

                comando.ExecuteNonQuery();
            }
            catch
            {
                throw;
            }
        }

        // Converte a linha que o leitor está apontando em um objeto Veiculo.
        // Criei esse método para não repetir o mesmo código no Listar e no BuscarPorId.
        private static Veiculo MontarVeiculo(MySqlDataReader leitor)
        {
            var veiculo = new Veiculo();
            veiculo.Id = leitor.GetInt32("id_vei");
            veiculo.Placa = leitor.GetString("placa_vei");
            veiculo.Marca = leitor.GetString("marca_vei");
            veiculo.Modelo = leitor.GetString("modelo_vei");
            veiculo.Ano = leitor.GetInt32("ano_vei");
            veiculo.Cor = leitor.GetString("cor_vei");
            veiculo.Combustivel = leitor.GetString("combustivel_vei");
            veiculo.Quilometragem = leitor.GetInt32("quilometragem_vei");
            veiculo.Valor = leitor.GetDecimal("valor_vei");
            return veiculo;
        }
    }
}
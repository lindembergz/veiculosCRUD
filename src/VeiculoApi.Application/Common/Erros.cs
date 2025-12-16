namespace VeiculoApi.Application.Common;

public static class Erros
{
    public static class Veiculo
    {
        public static Erro NaoEncontrado(Guid id) => 
            new("Veiculo.NaoEncontrado", $"Veículo com ID {id} não foi encontrado.");

        public static Erro ValidacaoFalhou(string mensagem) => 
            new("Veiculo.ValidacaoFalhou", mensagem);
    }
}

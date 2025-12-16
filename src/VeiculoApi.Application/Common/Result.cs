namespace VeiculoApi.Application.Common;

public class Result<T>
{
    public bool Sucesso { get; }
    public T? Valor { get; }
    public Erro? Erro { get; }

    private Result(bool sucesso, T? valor, Erro? erro)
    {
        Sucesso = sucesso;
        Valor = valor;
        Erro = erro;
    }

    public static Result<T> Ok(T valor) => new(true, valor, null);

    public static Result<T> Falha(Erro erro) => new(false, default, erro);

    public static Result<T> Fail(string mensagem) => new(false, default, new Erro("Erro.Interno", mensagem));
}

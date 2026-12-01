namespace Turnero.Utils
{
    /// <summary>
    /// Resultado de una operación de la capa de servicio que no devuelve datos
    /// (ej. llamar o cancelar un turno). Indica si tuvo éxito y, si no, el motivo.
    /// </summary>
    public record Result
    {
        public bool IsSuccess { get; init; }
        public string? ErrorMessage { get; init; }

        public static Result Success() => new Result { IsSuccess = true };
        public static Result Failure(string ErrorMessage) => new Result { IsSuccess = false, ErrorMessage = ErrorMessage };
    }

    /// <summary>
    /// Resultado de una operación de la capa de servicio que devuelve un dato de tipo T.
    /// Hereda de Result, así un controlador puede revisar IsSuccess/ErrorMessage igual en ambos casos.
    /// </summary>
    public record Result<T> : Result
    {
        public T? Value { get; init; }

        public static Result<T> Success(T Value) => new Result<T> { IsSuccess = true, Value = Value };

        // "new" oculta el Failure de la clase base para que devuelva Result<T> y no Result
        public static new Result<T> Failure(string ErrorMessage) => new Result<T> { IsSuccess = false, ErrorMessage = ErrorMessage };
    }
}

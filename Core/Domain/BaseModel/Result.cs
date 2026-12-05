namespace I4Terst.Core.Domain;

public class Result
{
    public override string ToString()
        => $"{Success} - {Code} - {(string.IsNullOrWhiteSpace(Message) ? string.Empty : $": {Message}")}";

    public bool Success { get; set; }
    public int Code { get; set; }

    public string Message { get; set; }

    public static Result Failure(int code, string message)
        => new Result { Success = false, Code = code, Message = message };

    public static Result Successful(int code = 0, string message = "")
        => new Result { Success = true, Code = code, Message = message };

    protected object _data;

    public object GetData() => _data;
}

public class Result<T> : Result
{
    public T Data
    {
        get { return (T)_data; }
        set { _data = value; }
    }

    public static Result<T> Failure(int code = -1, string message = "", T data = default)
        => new Result<T> { Success = false, Code = code, Message = message, Data = data };

    public static Result<T> Successful(int code = 0, string message = "", T data = default)
        => new Result<T> { Success = true, Code = code, Message = message, Data = data };

}
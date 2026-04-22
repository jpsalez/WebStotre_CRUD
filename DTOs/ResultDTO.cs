namespace WebStore.ViewModels;

public class ResultDTO<T>
{
    public T Data { get; private set; }

    public List<String> Errors { get; private set; } = new();




    public ResultDTO(T data, List<String> errors)
    {
        Data = data;
        Errors = errors;
    }


    public ResultDTO(String error)
    {
        Errors.Add(error);
    }

  public ResultDTO(T data)
    {
        Data = data;
    }



    public ResultDTO(List<String> errors)
    {
        Errors = errors;
    }













}

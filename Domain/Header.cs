namespace Domain;

public class Header
{
    public string Key { get; set; }
    public string Value { get; set; }
    public Request Request { get; set; }

    public void Change(string key, string value)
    {
        Key = key;
        Value = value;
    }

    public void Remove()
    {
        Request.RemoveHeader(this);
    }
}
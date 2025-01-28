using System.Threading.Tasks;

namespace Domain;

public interface IRequestSender
{
    public Task<bool> Send(Request request);
}
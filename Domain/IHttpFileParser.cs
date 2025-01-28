using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain;

public interface IHttpFileParser
{
    Task<List<Request>> ParseHttpFile(string filePath);
}
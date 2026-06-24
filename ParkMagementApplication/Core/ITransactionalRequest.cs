using System.Data;

namespace ParkMagementApplication.Core;

public interface ITransactionalRequest
{
    public IsolationLevel IsolationLevel { get; }
}
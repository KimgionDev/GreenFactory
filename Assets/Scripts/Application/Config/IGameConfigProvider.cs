using System.Threading;
using System.Threading.Tasks;
using GreenFactory.Domain;

namespace GreenFactory.Application
{
    public interface IGameConfigProvider
    {
        Task<GameConfigSnapshot> LoadAsync(CancellationToken ct = default);
    }
}

using System.Threading;
using System.Threading.Tasks;

public static class FixedUpdate
{

    public static CancellationToken? CancellationToken = new CancellationToken();
    public static async Task UpdateAsync(CancellationToken ct, Action method, int speed)
    {

        while (!ct.IsCancellationRequested)
        {
            method();
            await Task.Delay(speed, ct);
        }
        
    }
}
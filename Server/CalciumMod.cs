using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;

namespace Calcium.Server;

[Injectable(TypePriority = OnLoadOrder.PostLoad)]
public class CalciumMod : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        new MenuDrinkPatch().Enable();
        return Task.CompletedTask;
    }
}

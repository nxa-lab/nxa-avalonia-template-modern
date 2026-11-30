using Avalonia.Controls;
using Avalonia.Markup.Declarative;
using Nxa.Avalonia.Provider;
using Nxa.Avalonia.Router;
public partial class HostView() : ViewBase
{
    protected override object Build()
    {
        var routerProvider = new ProviderHost();
        var router = new Router()
        {
            Routes = [
                new Route("/Page-1",()=>new TextBlock().Text("Page-1")),
                new Route("/Page-2",()=>new TextBlock().Text("Page-2")),
                new Route("/Page-3",()=>new TextBlock().Text("Page-3")),
            ],
        };
        routerProvider.RegisterValue(router);
        return routerProvider.Content(new RootView());
    }
}
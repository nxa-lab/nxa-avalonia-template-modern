using Avalonia.Controls;
using Avalonia.Markup.Declarative;
using Nxa.Avalonia.Provider;
using Nxa.Avalonia.Router;

public partial class RootView() : ViewBase()
{
    protected override object Build()
    {
        return
        new DrawerPage()
            .DrawerHeader(
                new Panel()
                .Classes("banner"))
                .Drawer(
                new StackPanel()
                .HorizontalAlignment(Avalonia.Layout.HorizontalAlignment.Stretch)
                .Children([
                    new Button().HorizontalAlignment(Avalonia.Layout.HorizontalAlignment.Stretch).Content("Page-1").OnClick(_=>this.FetchProvidedValue<Router>().NavigateTo("/Page-1")),
                    new Button().HorizontalAlignment(Avalonia.Layout.HorizontalAlignment.Stretch).Content("Page-2").OnClick(_=>this.FetchProvidedValue<Router>().NavigateTo("/Page-2")),
                    new Button().HorizontalAlignment(Avalonia.Layout.HorizontalAlignment.Stretch).Content("Page-3").OnClick(_=>this.FetchProvidedValue<Router>().NavigateTo("/Page-3")),
                ]))
                .Content(new RouterHost()
                {
                    Router = this.FetchProvidedValue<Router>(),
                });
    }
}
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace GeoStation.Client.Shared;

public abstract class JsComponentBase<T> : ComponentBase, IAsyncDisposable where T : class {
    [Inject] protected IJSRuntime JS { get; set; } = default!;

    protected IJSObjectReference? JsModule { get; private set; }
    protected DotNetObjectReference<T>? DotNetRef { get; private set; }

    /// <summary>
    /// Путь к изолированному JS-файлу (например, "./Features/Auth/Pages/LoginPage.razor.js")
    /// </summary>
    protected abstract string JsModulePath { get; }

    /// <summary>
    /// Дополнительные аргументы, которые передадутся в JS-функцию init(dotNetHelper, ...args)
    /// </summary>
    protected virtual object?[] InitArgs => [];

    protected override async Task OnAfterRenderAsync(bool firstRender) {
        if (firstRender) {
            DotNetRef = DotNetObjectReference.Create((this as T)!);
            JsModule = await JS.InvokeAsync<IJSObjectReference>("import", JsModulePath);

            // Собираем аргументы: первым всегда идет DotNetRef, далее — дополнительные параметры (если заданы)
            var args = new object?[InitArgs.Length + 1];
            args[0] = DotNetRef;
            Array.Copy(InitArgs, 0, args, 1, InitArgs.Length);

            await JsModule.InvokeVoidAsync("init", args);
            await OnJsInitializedAsync();
        }
    }

    /// <summary>
    /// Необязательный хук C#, срабатывающий сразу после успешного выполнения JS-функции init
    /// </summary>
    protected virtual Task OnJsInitializedAsync() => Task.CompletedTask;

    public async ValueTask DisposeAsync() {
        if (JsModule is not null) {
            try {
                // Опционально: вызываем dispose() в JS, если она там объявлена (удобно для очистки карты или глобальных ссылок)
                await JsModule.InvokeVoidAsync("dispose");
            } catch (JSException) {
                // Игнорируем, если в конкретном .js файле функция dispose не нужна и не объявлена
            } catch (JSDisconnectedException) {
                // Игнорируем при разрыве соединения (актуально для InteractiveAuto/Server)
            }

            await JsModule.DisposeAsync();
        }

        DotNetRef?.Dispose();
        GC.SuppressFinalize(this);
    }
}



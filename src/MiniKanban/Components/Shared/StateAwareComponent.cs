using Microsoft.AspNetCore.Components;
using Minikanban.Services;

namespace Minikanban.Components.Shared
{
    public partial class StateAwareComponent : ComponentBase, IDisposable
    {
        [CascadingParameter] public KanbanState State { get; set; } = default!;

        protected override void OnInitialized()
        {
            State.OnChangeAsync += HandleStateChangedAsync;
        }

        protected virtual Task StateChanged() => Task.CompletedTask;

        private async Task HandleStateChangedAsync()
        {
            await StateChanged();
            await InvokeAsync(StateHasChanged);
        }

        public void Dispose()
        {
            if (State is not null)
            {
                State.OnChangeAsync -= HandleStateChangedAsync;
            }
        }
    }
}

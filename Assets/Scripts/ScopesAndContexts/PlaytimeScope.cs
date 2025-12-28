using PlayerInput;
using VContainer;
using VContainer.Unity;

namespace ScopesAndContexts
{
    public class PlaytimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);
            builder.RegisterEntryPoint<KeyboardMouseInputHandler>().As<InputHandlerBase>();;
        }
    }
}
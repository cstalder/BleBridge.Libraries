using Microsoft.Extensions.Logging;
using MvvmCross.Platforms.Wpf.Core;
using HeartRateWpf.ViewModels;
using Serilog;
using Serilog.Extensions.Logging;

namespace HeartRateWpf
{
    public class Setup : MvxWpfSetup<AppViewModel>
    {
        protected override ILoggerFactory CreateLogFactory()
        {
            // serilog configuration
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Trace()
                .CreateLogger();

            return new SerilogLoggerFactory();
        }

        protected override ILoggerProvider CreateLogProvider()
        {
            return new SerilogLoggerProvider();
        }
    }
}

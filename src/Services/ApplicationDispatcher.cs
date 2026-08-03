using COMPASS.Interfaces;
using System;

namespace COMPASS.Services
{
    public class ApplicationDispatcher : IDispatcher
    {
        public void Invoke(Delegate method) => Avalonia.Threading.Dispatcher.UIThread.Invoke(() => method.DynamicInvoke());
        public void Invoke(Delegate method, object[] args) => Avalonia.Threading.Dispatcher.UIThread.Invoke(() => method.DynamicInvoke(args));

        public void BeginInvoke(Delegate method) => Avalonia.Threading.Dispatcher.UIThread.Post(() => method.DynamicInvoke());
        public void beginInvoke(Delegate method, object[] args) => Avalonia.Threading.Dispatcher.UIThread.Post(() => method.DynamicInvoke(args));
    }
}

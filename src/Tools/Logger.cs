using Autofac;
using COMPASS.Interfaces;
using COMPASS.Models;
using COMPASS.Models.ApiDtos;
using COMPASS.Models.Enums;
using COMPASS.Services;
using COMPASS.ViewModels;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.ExceptionServices;

namespace COMPASS.Tools
{
    public static class Logger
    {
        public static void Init()
        {
            log4net.GlobalContext.Properties["CompassDataPath"] = EnvironmentVarsService.CompassDataPath;
            log4net.Config.XmlConfigurator.Configure(new FileInfo("log4net.config"));
            FileLog = log4net.LogManager.GetLogger(nameof(Logger));
            AppDomain.CurrentDomain.UnhandledException += LogUnhandledException;
            Info($"Launching Compass v{Reflection.Version}");
        }

        // Log To file
        public static log4net.ILog? FileLog { get; private set; }

        // Log to Log Tab
        public static ObservableCollection<LogEntry> ActivityLog { get; } = new ObservableCollection<LogEntry>();

        public static void Info(string message) =>
            App.SafeDispatcher.BeginInvoke(()
                => ActivityLog.Add(new(Severity.Info, message)));

        public static void Debug(string message) => FileLog?.Debug(message);


        public static void Warn(string message, Exception? ex = null)
        {
            App.SafeDispatcher.BeginInvoke(() => ActivityLog.Add(new(Severity.Warning, message)));
            if (ex is null)
            {
                FileLog?.Warn(message);
            }
            else
            {
                FileLog?.Warn(message, ex);
            }
        }

        public static void Error(string message, Exception ex)
        {
            App.SafeDispatcher.BeginInvoke(() => ActivityLog.Add(new(Severity.Error, message)));
            FileLog?.Error(message, ex);
        }

        private static void LogUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            // TODO Phase 3: WPF's DispatcherUnhandledException let the app show a recoverable crash
            // dialog (submit report / restart) and keep running. AppDomain.UnhandledException fires
            // right before the process terminates with no way to cancel that, so for now this just
            // logs fatally. Revisit once there's an Avalonia notification window to show the dialog.
            if (e.ExceptionObject is Exception ex)
            {
                FileLog?.Fatal(ex.ToString(), ex);
            }
        }

        public static void LogUnhandledException(object? sender, FirstChanceExceptionEventArgs e)
            => FileLog?.Fatal(e.Exception.ToString(), e.Exception);
    }
}

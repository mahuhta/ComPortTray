using System;
using System.IO.Ports;
using System.Linq;
using System.Management;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace ComPortTray
{
    public class TrayAppContext : ApplicationContext
    {
        private readonly NotifyIcon trayIcon;
        private readonly System.Windows.Forms.Timer uiTimer;
        private readonly ToolStripMenuItem exitItem;
        private readonly ContextMenuStrip trayMenu;

        private HashSet<string> lastPorts = new();
        private Dictionary<string, string> deviceCache = new();
        private bool scanInProgress = false;

        public TrayAppContext()
        {
            // Tray icon
            trayIcon = new NotifyIcon
            {
                Icon = new Icon("com.ico"),
                Visible = true,
                Text = "COM Port Monitor"
            };

            // Context menu with EXIT
            trayMenu = new ContextMenuStrip();
            exitItem = new ToolStripMenuItem("Exit");
            exitItem.Click += (s, e) => ExitThread();
            trayMenu.Items.Add(exitItem); // EXIT is always last
            trayIcon.ContextMenuStrip = trayMenu;

            // Initialize lastPorts but do NOT show notifications
            lastPorts = SerialPort.GetPortNames().ToHashSet();
            foreach (var p in lastPorts)
            {
                deviceCache[p] = GetDeviceNameSafe(p);
            }

            // Timer to refresh ports every 3 seconds
            uiTimer = new System.Windows.Forms.Timer { Interval = 3000 };
            uiTimer.Tick += async (s, e) => await TimerTickAsync();
            uiTimer.Start();

            // Initial menu setup
            UpdateMenuItems();
        }

        private async Task TimerTickAsync()
        {
            if (scanInProgress) return;
            scanInProgress = true;

            try
            {
                await RefreshPortsAsync();
                UpdateMenuItems();
            }
            finally
            {
                scanInProgress = false;
            }
        }

        private async Task RefreshPortsAsync()
        {
            var currentPorts = await Task.Run(() => SerialPort.GetPortNames().ToHashSet());

            var added = currentPorts.Except(lastPorts).ToList();
            var removed = lastPorts.Except(currentPorts).ToList();

            // Handle added ports
            foreach (var p in added)
            {
                var name = GetDeviceNameSafe(p);
                deviceCache[p] = name;

                ShowNotification("COM port connected", $"{p} – {name}");
            }

            // Handle removed ports
            foreach (var p in removed)
            {
                var name = deviceCache.ContainsKey(p) ? deviceCache[p] : "Unknown device";

                ShowNotification("COM port removed", $"{p} – {name}");
                deviceCache.Remove(p);
            }

            lastPorts = currentPorts;
        }

        private void UpdateMenuItems()
        {
            trayMenu.SuspendLayout();

            // Remove all items except EXIT
            while (trayMenu.Items.Count > 1)
                trayMenu.Items.RemoveAt(0);

            // Add current ports at the top
            var ports = SerialPort.GetPortNames().OrderBy(p => p).ToList();
            if (ports.Any())
            {
                foreach (var p in ports)
                {
                    var name = deviceCache.ContainsKey(p) ? deviceCache[p] : "Unknown device";
                    trayMenu.Items.Insert(0, new ToolStripMenuItem($"{p} | {name}") { Enabled = false });
                }
            }
            else
            {
                trayMenu.Items.Insert(0, new ToolStripMenuItem("No COM ports") { Enabled = false });
            }

            trayMenu.ResumeLayout();
        }

        private string GetDeviceNameSafe(string port)
        {
            if (deviceCache.ContainsKey(port))
                return deviceCache[port];

            try
            {
                using var searcher = new ManagementObjectSearcher(
                    $"SELECT Name FROM Win32_PnPEntity WHERE Name LIKE '%({port})%'");

                foreach (var obj in searcher.Get())
                {
                    var name = obj["Name"]?.ToString() ?? "Unknown device";
                    deviceCache[port] = name;
                    return name;
                }
            }
            catch { }

            deviceCache[port] = "Unknown device";
            return "Unknown device";
        }

        private void ShowNotification(string title, string message)
        {
            trayIcon.BalloonTipTitle = title;
            trayIcon.BalloonTipText = message;
            trayIcon.ShowBalloonTip(3000);
        }

        protected override void ExitThreadCore()
        {
            uiTimer?.Stop();
            trayIcon.Visible = false;
            trayIcon.Dispose();
            base.ExitThreadCore();
        }
    }
}
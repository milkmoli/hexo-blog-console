using System;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

class Program {
  static int port = 4180;
  static string dir;

  static int Main(string[] args) {
    dir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
    var cfgPath = Path.Combine(dir, "config.json");
    string nodePath = null;
    if (File.Exists(cfgPath)) {
      try {
        var txt = File.ReadAllText(cfgPath);
        var m = System.Text.RegularExpressions.Regex.Match(txt, "\"port\"\\s*:\\s*(\\d+)");
        if (m.Success) port = int.Parse(m.Groups[1].Value);
        var n = System.Text.RegularExpressions.Regex.Match(txt, "\"nodePath\"\\s*:\\s*\"([^\"]+)\"");
        if (n.Success) nodePath = n.Groups[1].Value.Replace("\\\\", "\\");
      } catch {}
    }
    var serverJs = Path.Combine(dir, "server.js");
    if (!File.Exists(serverJs)) { Msg("找不到 server.js。\n请把本程序放在博客控制台目录里运行。"); return 1; }
    if (!PortOpen()) {
      if (nodePath == null || !File.Exists(nodePath)) nodePath = FindNode();
      if (nodePath == null) { Msg("找不到 node.exe。\n请先安装 Node.js，或在 config.json 中设置 nodePath。"); return 1; }
      var psi = new ProcessStartInfo(nodePath, "\"" + serverJs + "\"");
      psi.WorkingDirectory = dir;
      psi.UseShellExecute = false;
      psi.CreateNoWindow = true;
      Process.Start(psi);
      for (int i = 0; i < 60 && !PortOpen(); i++) Thread.Sleep(500);
    }
    Process.Start("http://127.0.0.1:" + port + "/");
    return 0;
  }

  static bool PortOpen() {
    try {
      using (var c = new TcpClient()) {
        var t = c.BeginConnect("127.0.0.1", port, null, null);
        if (!t.AsyncWaitHandle.WaitOne(400)) return false;
        c.EndConnect(t);
        return true;
      }
    } catch { return false; }
  }

  static string FindNode() {
    var paths = new string[] {
      @"C:\Program Files\nodejs\node.exe",
      @"C:\Program Files (x86)\nodejs\node.exe"
    };
    foreach (var p in paths) if (File.Exists(p)) return p;
    try {
      var psi = new ProcessStartInfo("where", "node");
      psi.RedirectStandardOutput = true; psi.UseShellExecute = false; psi.CreateNoWindow = true;
      var pr = Process.Start(psi);
      var o = pr.StandardOutput.ReadLine();
      if (!string.IsNullOrEmpty(o) && File.Exists(o)) return o;
    } catch {}
    return null;
  }

  static void Msg(string s) { MessageBox.Show(s, "博客控制台", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
}

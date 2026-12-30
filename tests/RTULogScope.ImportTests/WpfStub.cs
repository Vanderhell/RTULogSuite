namespace System.Windows {
 public enum MessageBoxButton { OK }
 public enum MessageBoxImage { Error }
 public static class MessageBox { public static int Count; public static void Show(string msg,string title,MessageBoxButton button,MessageBoxImage icon) { Count++; System.Console.WriteLine("DIALOG "+title+": "+msg); } }
}

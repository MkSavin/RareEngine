using System;
namespace RareEngine{
	public static class Log{
		public static void WrLn(string s){
			Console.WriteLine(s);
		}
		public static void Wr(string s){
			Console.Write(s);
		}
		public static void WrWarn(string s){
			Console.ForegroundColor = Settings.WarningColor;
			WrLn("["+System.DateTime.Now+"] "+s);
			Console.ForegroundColor=ConsoleColor.White;
		}
	}
}
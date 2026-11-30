using System;
namespace RareEngine{
	public class Log{

		public int hasErrors = 0;
		public string LastError = "";

		public Thread thread = Thread.Client;

		public Log(Thread thrd){
			thread = thrd;
		}
		//MessageBox
		File log = new File(Application.logFile);
		File error = new File(Application.errorFile);

		public void Write(string s, ConsoleColor color){
			string str = "["+Time.GetCurrentTime()+"] ["+thread+"] "+s;

			ConsoleColor cc = Console.ForegroundColor;
			Console.ForegroundColor = color;
			Console.WriteLine("[LOG] "+str);
			Console.ForegroundColor = cc;

			log.CreateAndWrite(str);
		}
		public void Write(string s){
			Write(s, Application.consoleColor);
		}
		public void Error(string s){
			hasErrors++;
			error.CreateAndWrite("["+Time.GetCurrentTime()+"] "+s);
			Write("[ERROR] "+s,Application.consoleColorError);
			LastError=s;
		}
	}
}


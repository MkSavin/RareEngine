using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RareEngine{
	public class Core{
		public static string read;

		public static ConsoleColor ccolor = ConsoleColor.White;

		public static string EngineName = "RareEngine";

		public static void Main(string[] args){
			Console.Title = EngineName;
			Console.ForegroundColor = Settings.StandartColor;

			Log.WrLn(EngineName+" Alpha 0.00001B (Console Edition)");
			Log.WrLn(EngineName+" (MkSavin) All rights reserved");
			
			read = Console.ReadLine();
			while(read!="Quit"&&read!="quit"){
				if(read=="Start")
					Log.WrLn(read);
				else if(read=="help"||read=="Help")
					Log.WrLn("Commands: Start; Stop; help/Help; quit/Quit");
				else if(read=="clear"||read=="Clear")
					Console.Clear();
				else 
					Log.WrWarn("Unknow param");
				
				read = Console.ReadLine();
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Input;
using System.Windows;

namespace RareEngine{
	class RareEngine : Base{
		
		public static string EngineName = "RareEngine";
		public static string EngineVersion = "150211.3";

		public static bool AdvVer = false;

		public static void Main (string[] args){
			//First init//
			Console.Title = EngineName;
			//Initialize programm on first start//
			Write.SetColor(ConsoleColor.White);
			App.BuildApp();
			Write.Line(EngineName+" v"+EngineVersion);
			App.SetLanguage(App.GetFirstLang(),false);
			//////////////////////////////////////

			Console.Title = EngineName+" "+LangBases.WConsole;

			string read = Console.ReadLine();
			read=read.ToLower();

			while(read!="quit"){
				if(read == "help")
					Write.GetHelp();
				else if(read == "start"){
					string path = "RareEngine.exe";
					if(System.IO.File.Exists(path))
						App.ExecuteFile(path, System.IO.FileMode.Open);
					else{
						Write.WarnLn(LangBases.WCanNotFind+" RareEngine.exe "+LangBases.wInPath+": '"+path+"'");
						if(AdvVer){
							Write.WarnLn(LangBases.WCanNotFind+" RareEngine.exe "+LangBases.wInPath+": '"+path+"'");
							/////////////////////////
							Write.Line(LangBases.WWritefptfile+" ("+LangBases.wWithout+" \"\"):");
							path = Console.ReadLine();
							if(System.IO.File.Exists(path))
								App.ExecuteFile(path, System.IO.FileMode.Open);
							else
							/////////////////////////
							Write.WarnLn(LangBases.WCanNotFind+" RareEngine.exe "+LangBases.wInPath+": '"+path+"'");
						}
					}
				}
				else if(read == "save")
					Write.badVersion("save");
				else if(read == "rareengine"||read == "about"||read == "aboutengine")
					Write.aboutEngine();
				else if(read == "getplugins"||read=="pl"){
						Write.Line(Write.separator);
						Write.Line(LangBases.WPlugins+":");
						Write.Lines(App.GetPlugins("plugins/")," ");
						Write.Line(Write.separator);//SetLanguage(Language lan)
				}
				else if(read == "русский"||read == "russian"||read == "ru"||read == "ру")
					App.SetLanguage(Language.Russian,true);
				else if(read == "english"||read == "en")
					App.SetLanguage(Language.English,true);

				else if(read == "load")
					Write.badVersion("load");
				else if(read == "version")
					Write.badVersion();
				else if(read == "clear")
					Write.Clear();
				else if(read==""){}
				else{
					Write.WarnLn(LangBases.WUnknowFunc+":");
					Write.GetHelp();
				}
				read=Console.ReadLine();
				read=read.ToLower();
			}
		}
	}
}

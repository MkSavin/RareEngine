using System;
using System.Text;
using System.Threading;
using Microsoft;

namespace RareEngine{
	public class App : Base{

		public static string filenm = "/name.txt";
		
		public static Language startupLang;
		public static Language lang;
		
		public static string pluginsPath = "plugins/";
		public static string langFile = "lang.txt";

		public static void SetLanguage(Language lan, bool wr){
			lang = lan;
			LangBases.UpdateBase();
			Console.Title = RareEngine.EngineName+" "+LangBases.WConsole;
			if(System.IO.File.Exists(langFile)){
				try{
					string s;
					if(lan == Language.Russian)
						s="ru";
					else
						s="en";
					WriteInFile(langFile,s,Encoding.UTF8);
				}catch(Exception e){
					string f = e.Message;
					Write.ErrorLn(LangBases.WException+": "+f);
				}
			}else
				BuildApp();
			if(wr)
				Write.Line(LangBases.WLangSucces);
		}

		public static void BuildApp(){
			try{

				if(!System.IO.Directory.Exists(pluginsPath))
					System.IO.Directory.CreateDirectory(pluginsPath);
				if(!System.IO.File.Exists(langFile)){
					System.IO.StreamWriter file = System.IO.File.CreateText(langFile);
					file.Close();
					WriteInFile(langFile,"en",Encoding.UTF8);
				}

			}catch(Exception e){
				Write.ErrorLn(LangBases.WException+": "+e);
			}
		}
		public static void ExecuteFile(string path, System.IO.FileMode fmode){
			try{
				System.Diagnostics.Process proc = new System.Diagnostics.Process();
				proc.StartInfo.FileName = path;
				//proc.EnableRaisingEvents = true;
				Write.Line(LangBases.WTryingExF);
				proc.Start();
					//Write.Line(proc.StandardOutput.ReadLine());
			}catch(Exception e){
				Write.ErrorLn(LangBases.WException+": "+e);
			}
		}
		public static void ExecutedFileExit(){
			Write.WarnLn(LangBases.WExecutedFileExit);
		}
		public static string[] GetPlugins(string path){
			try{
				if(System.IO.Directory.Exists(path)){
					string[] direct = System.IO.Directory.GetDirectories(path);
					if(direct!=null && direct.Length>0){
						for(int i=0;i<direct.Length;i++){
							if(System.IO.File.Exists(direct[i]+filenm))
								direct[i]=System.IO.File.OpenText(direct[i]+filenm).ReadLine();
							//IF NEED TO WRITE FOLDERS NAMES TO PLUGINS DELETE:
							else 
								direct[i]=LangBases.WHaveNoPl;
							// /
						}
						if(direct!=null && direct.Length>0)
							return direct;
						else 
							return new string[1]{LangBases.WHaveNoPl};
					}else
						return new string[1]{LangBases.WHaveNoPl};
				}
			}catch(Exception e){
				Write.ErrorLn(LangBases.WException+": "+e);
			}
			return new string[1]{LangBases.WHaveNoPl};
		} 
		public static Language GetFirstLang(){
			try{
				if(System.IO.File.Exists(langFile)){
					System.IO.StreamReader fstr = System.IO.File.OpenText(langFile);
					string lang = fstr.ReadLine();
					fstr.Close();
					if(lang == "ru")
						return Language.Russian;
					else
						return Language.English;
				}
			}catch(Exception e){
				Write.ErrorLn(LangBases.WException+": "+e);
			}
			return Language.English;
		}
	}
}


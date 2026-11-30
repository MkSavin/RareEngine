using System;
namespace RareEngine{
	public static class Write{
		//GetPlugins(string path)
		public static string separator="------------";

		public static void Line(string s){
			Console.WriteLine(s);
		}
		public static void Lines(string[] s, string space=""){
			for(int i=0; i<s.Length;i++)
				Console.WriteLine(space+s[i]);
		}
		public static void Usually(string s){
			Console.Write(s);
		}
		public static void Warn(string s){
			SetColor(ConsoleColor.Yellow);
			Usually("["+DateTime.Now+"] ");
			SetColor(ConsoleColor.White);
			Usually(s);
		}
		public static void WarnLn(string s){
			SetColor(ConsoleColor.Yellow);
			Usually("["+DateTime.Now+"] ");
			SetColor(ConsoleColor.White);
			Line(s);
		}
		public static void Error(string s){
			SetColor(ConsoleColor.Red);
			Usually("["+DateTime.Now+"] ");
			SetColor(ConsoleColor.White);
			Usually(s);
		}
		public static void ErrorLn(string s){
			SetColor(ConsoleColor.Red);
			Usually("["+DateTime.Now+"] ");
			SetColor(ConsoleColor.White);
			Line(s);
		}
		public static void SetColor(ConsoleColor cc){
			Console.ForegroundColor = cc;
		}
		//else if(read == "rareengine"||read == "about"||read == "aboutEngine")
		public static void GetHelp(){
			Line(separator);
			Line(LangBases.WHelp+":");
			Line("start - "+LangBases.wStart+" "+LangBases.wEngine);
			Line("version - "+LangBases.wVersionOf+" "+LangBases.RP_wEngine);
			Line("getPlugins / pl - "+LangBases.wGetPluginsWitchExtends+" "+LangBases.wEngine+". "+LangBases.WPath+": ./plugins");
			Line("save - "+LangBases.wSaveProgressIn+" "+LangBases.wEngine);
			Line("load - "+LangBases.wLoadProgressFrom+" "+LangBases.RP_wEngine);
			Line("help - "+LangBases.wReturnHelp);
			Line("clear - "+LangBases.wClearAllWindow);
			Line("rareengine / about / aboutEngine - "+LangBases.wAbout+" "+RareEngine.EngineName);
			Line("(english / en)/(русский / russian / ru / ру) - "+LangBases.wChangeLang+" "+RareEngine.EngineName);
			Line("quit - "+LangBases.wQuitFrom+" "+RareEngine.EngineName);
			Line(separator);
		}
		public static void badVersion(string s){
			Write.Line(LangBases.WEngineCanNot+" "+s+". "+LangBases.wEngineCanNotEnd+" "+RareEngine.EngineVersion);
		}
		public static void badVersion(){
			Write.Line(LangBases.WEngineHaveBadVer+" "+RareEngine.EngineVersion);
		}
		public static void Clear(){
			Console.Clear();
		}
		public static void aboutEngine(){
			Line(separator);
			Line(LangBases.aboutEngine1);
			Line(LangBases.aboutEngine2);
			Line(LangBases.aboutEngine3);
			Line(LangBases.aboutEngine4);
			Line(separator);
		}
	}
}


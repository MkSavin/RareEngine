using System;
using System.Windows.Forms;

namespace RareEngine{
	public class RareEngine{
		public static string EngineName = "RareEngine";
		public static string EngineVersion = "0.1503010.3";
		public static string OpenedProjectName = "Untitled*";

		public static bool deleteLog = false;
		
		public static Log log = new Log(Thread.Client);
		public static Log logServer = new Log(Thread.Server);

		public static bool haveServerLog = true;

		static Application app = new Application();
		
		public static ByteSystem OpenedBytness = ByteSystem._64bit;

		public static string Bytness = "("+(int)(OpenedBytness)+"bit)";
		public static string Title = OpenedProjectName+" - "+EngineName+" "+Bytness;

		public static Window window = new Window(Title, Application.iconsDir+File.separator+RareEngine.EngineName+".ico", FormBorderStyle.None);

		public static RareEngine instance = new RareEngine();

		public Side side;
		static void Main(){
			initialize();
			checkErrors("Succesfull started!", "NOT succesfull started! Last Error was: '", Bytness);
			if(true)
				Application.waitExit();
		}

		public static void initialize(){
			//Console.Title = Title;
			Console.ForegroundColor = Application.consoleColor;
			Application.init();
			log.Write("Init App...");
			window.Show(); window.ShowBG(Application.imagesDir+File.separator+"content.png",-1,-1,0.2F);
			log.Write("Start App...");
		}

		public static void checkErrors(string ss, string nss, string bytness){
			if(log.hasErrors==0){
				log.Write(ss + " " + bytness);
			}else{
				log.Error(nss+log.LastError+"'" + " " + bytness);
			}
			//DO NOT DELETE THIS "{","}"
			if(logServer.hasErrors==0){
				if(haveServerLog)
					logServer.Write(ss + " " + bytness);
			}else{
				if(haveServerLog)
					logServer.Error(nss+logServer.LastError+"'" + " " + bytness);
			}
		}

		public static bool isServer(){
			return side == Side.Server;
		}
	}
}
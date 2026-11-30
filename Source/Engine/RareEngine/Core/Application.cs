using System;
namespace RareEngine{
	public class Application{

		public static string GlobalFolder = "";

		public Application(){
			GlobalFolder = AppDomain.CurrentDomain.BaseDirectory;
		}

		public static string logFile = GlobalFolder+"log.txt";
		public static string assetsDir = GlobalFolder+"assets";
		public static string imagesDir = GlobalFolder+assetsDir+File.separator+"images";
		public static string iconsDir = GlobalFolder+imagesDir+File.separator+"icons";

		public static string errorFile = "error.txt";

		public static ConsoleColor consoleColor = ConsoleColor.White;
		public static ConsoleColor consoleColorError = ConsoleColor.Red;

		public static void init(){
			//Exists of Folders
			FolderExistement(assetsDir);
			Console.ForegroundColor = consoleColor;
			//deleteLog
			if(RareEngine.deleteLog)
				DeleteFileIfExist(logFile);
			File file = new File(logFile);
			file.CreateAndWrite("----["+Time.GetCurrentDate()+" -- "+RareEngine.EngineVersion+"]----");
			DeleteFileIfExist(errorFile);
		}
		public static void FolderExistement(string folder){
			if(!System.IO.Directory.Exists(folder))
				System.IO.Directory.CreateDirectory(folder);
		}
		public static void FileExistement(string file){
			if(!System.IO.File.Exists(file))
				System.IO.File.Create(file).Close();
		}
		public static void DeleteFolderIfExist(string folder){
			if(System.IO.Directory.Exists(folder))
				System.IO.Directory.Delete(folder);
		}
		public static void DeleteFileIfExist(string file){
			if(System.IO.File.Exists(file))
				System.IO.File.Delete(file);
		}

		public static void waitExit(){
			System.Diagnostics.Process proc = System.Diagnostics.Process.GetCurrentProcess();
			proc.WaitForExit();
		}
		
		public static bool changeBytness(ByteSystem bytness){
			try{
				RareEngine.OpenedBytness = bytness;
				RareEngine.window.SetTitle(RareEngine.Title);
				return true;
			}catch(Exception e){
				RareEngine.logServer.Error(e+"");
				return false;
			}
		}
	}
}


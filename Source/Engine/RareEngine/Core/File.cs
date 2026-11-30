using System;
namespace RareEngine{
	public class File{
		string path;

		public static string separator = "/";

		public File(string path){
			this.path = path;
		}

		public void CreateAndWrite(string s){
			CreateAndWrite(s,false);
		}
		public void CreateAndWrite(string s, bool writeMsg){
			if(writeMsg)
				Console.WriteLine("[LOG] ["+Time.GetCurrentTime()+"] Created File "+path);
			Application.FileExistement(path);
			
			System.IO.StreamReader reader = new System.IO.StreamReader(path);
			string text;
			text = reader.ReadToEnd();
			reader.Close();
			System.IO.TextWriter writer = new System.IO.StreamWriter(path);
			writer.WriteLine(text+s);
			writer.Close();
		}
	}
}


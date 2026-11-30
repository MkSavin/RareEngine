using System;
namespace RareEngine{
	public abstract class Base{
		/*public Base (){
		}*/
		/// <summary>
		/// Writes in the file.
		/// </summary>
		/// <param name="path">Path.</param>
		/// <param name="contents">Contents.</param>
		/// <param name="enc">Encoding of file.</param>
		public static void WriteInFile(string path,string contents, System.Text.Encoding enc){
			using(System.IO.StreamWriter streamWriter = new System.IO.StreamWriter (path, false, enc)){
				streamWriter.Write(contents);
				streamWriter.Close();
			}
		}
	}
}


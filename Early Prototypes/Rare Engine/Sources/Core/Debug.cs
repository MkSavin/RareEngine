using System;

public class Debug{
	public Debug(string s){
		Print(s);
	}
	public void Print(string s){
		Console.outPrint(s);
	}
	public void Print(int s){
		this.Print(s+"");
	}
}
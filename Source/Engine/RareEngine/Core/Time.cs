using System;
namespace RareEngine{
	public class Time{
		public Time (){
		}
		public static string GetCurrentTime(){
			return DateTime.Now.Hour+":"+DateTime.Now.Minute+":"+DateTime.Now.Millisecond;
		}
		public static string GetCurrentDate(){
			return DateTime.Now.Day+"."+DateTime.Now.Month+"."+DateTime.Now.Year;
		}
	}
}


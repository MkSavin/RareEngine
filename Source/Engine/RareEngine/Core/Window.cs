using System;
using System.Windows.Forms;

namespace RareEngine{
	public class Window{

		public string title;
		public bool quiting;
		public System.Drawing.Icon icon;

		Form form = new Form();

		public Window(string title, string iconPath, FormBorderStyle style){
			try{
				icon = new System.Drawing.Icon(iconPath);
				this.title = title;
				form.Text = title;
				form.AllowTransparency = true;
				form.FormBorderStyle = style;
			}catch(Exception e){
				RareEngine.log.Error(""+e);
			}
		}

		public void ShowBG(string path,int width,int height,float mini){
			System.Drawing.Image img = System.Drawing.Image.FromFile(path);
			form.BackgroundImage = img;
			if(width<0)
				form.Width=(int)(img.Width*mini);
			else
				form.Width=(int)(width*mini);
			if(height<0)
				form.Height=(int)(img.Height*mini);
			else
				form.Height=(int)(height*mini);
		}

		public void SetIcon(string path){
			icon = new System.Drawing.Icon(path);
		}

		public void Show(){
			form.Show();
			form.ShowIcon = true;
			form.Icon = icon;
		}
		public void SetTitle(string s){
			title = s;
			form.Text = s;
		}
	}
}


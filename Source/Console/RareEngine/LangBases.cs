using System;
namespace RareEngine{
	public class LangBases{
		public static string lang2;

		public static string WConsole;
		public static string WLangSucces;
		public static string WCanNotFind;
		public static string WUnknowFunc;
		public static string WHelp;
		public static string WException;
		public static string WPlugins;
		public static string WExecutedFileExit;

		public static string WWritefptfile;
		public static string wWithout;

		public static string wInPath;
		public static string wEngine, RP_wEngine;
		
		public static string WEngineCanNot, wEngineCanNotEnd;
		public static string WEngineHaveBadVer;
		public static string WHaveNoPl;
		public static string WTryingExF;

		public static string wStart;
		public static string wVersionOf;
		public static string wGetPluginsWitchExtends;
		public static string wSaveProgressIn;
		public static string wLoadProgressFrom;
		public static string wReturnHelp;
		public static string wClearAllWindow;
		public static string wAbout;
		public static string wQuitFrom;
		public static string wChangeLang;

		public static string WPath;
		//Russian_RoditelniyPodezh_word_a
		public static string R_RP_a;

		public static string aboutEngine1,aboutEngine2,aboutEngine3,aboutEngine4;
		//"RareEngine is Advanced Game Engine, witch uses new libraries and technologies"
		public static void UpdateBase(){
			if(App.lang == Language.Russian){
				lang2 = "ru";

				WConsole = "Консоль";
				WLangSucces = "Язык успешно установлен";
				WCanNotFind = "Программа не может найти файл";
				WUnknowFunc = "Не знакомая функция, пожалуйста посмотрите в справке";
				WHelp = "Справка";
				WException = "Ошибка";
				WPlugins = "Плагины";
				WExecutedFileExit = "Выполняемый файл закрыт";

				WWritefptfile = "Напишите полный путь до файла";
				wWithout = "без";

				wInPath = "в пути";
				wEngine = "движок";
				
				WEngineCanNot = "Сейчас движок не может";
				wEngineCanNotEnd = "Вы видели версию? Версия";
				WEngineHaveBadVer = "Сейчас движок имеет плохую версию";
				WHaveNoPl = "Не имеет плагинов";
				WTryingExF = "Попытка запустить файл..";

				wStart = "запустить";
				wVersionOf = "версия";
				wGetPluginsWitchExtends = "показать плагины, которые содержит";
				wSaveProgressIn = "сохранить прогресс в";
				wLoadProgressFrom = "загрузить прогресс из";
				wReturnHelp = "вывести справку";
				wClearAllWindow = "очистить окно";
				wAbout = "об";
				wQuitFrom = "выйти из";
				wChangeLang = "изменить язык";

				WPath = "Путь";

				RP_wEngine = "движка";
				
				aboutEngine1 = "RareEngine это продвинутый игровой движок, который использует новые технологии и библиотеки";
				aboutEngine2 = "Engine был создан MkSavin`ом, для Команды Rare";
				aboutEngine3 = "Сейчас движок на разработке, вы можете увидеть множество лагов или багов";
				aboutEngine4 = "Дождитесь выхода движка. Может быть в 6.04.2020 =)";
			}else if(App.lang == Language.English){
				lang2 = "en";

				WConsole = "Console";
				WLangSucces = "Language success installed";
				WCanNotFind = "Programm can not find file";
				WUnknowFunc = "Unknow function, please look in help";
				WHelp = "Help";
				WException = "Exception";
				WPlugins = "Plugins";
				WExecutedFileExit = "Executed file has been exit";

				WWritefptfile = "Write full path to file";
				wWithout = "without";

				wInPath = "in path";
				wEngine = "engine";
				
				WEngineCanNot = "Now engine can not";
				wEngineCanNotEnd = "Are you see version? Version is";
				WEngineHaveBadVer = "Now Engine have bad version";
				WHaveNoPl = "Have no plugins";
				WTryingExF = "Trying to execute file..";

				wStart = "start";
				wVersionOf = "version of";
				wGetPluginsWitchExtends = "get plugins witch extends";
				wSaveProgressIn = "save progress in";
				wLoadProgressFrom = "load progress from";
				wReturnHelp = "return help";
				wClearAllWindow = "clear all window";
				wAbout = "about";
				wQuitFrom = "quit from";

				wChangeLang = "change language of";

				WPath = "Path";

				RP_wEngine = wEngine;
				
				aboutEngine1 = "RareEngine is Advanced Game Engine, witch uses new libraries and technologies";
				aboutEngine2 = "Engine was created by MkSavin, for Team Rare (MkSavin's development team)";
				aboutEngine3 = "Now Engine is under development, you can see more bugs, and you can have lags";
				aboutEngine4 = "Wait for release date. It's maybe in 6.04.2020 =)";
			}
		}

	}
}


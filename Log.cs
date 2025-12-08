using System;
using System.IO;

namespace api_safi_sura_login
{
    public class Log
    {
        private string _path = @"C:\apiSafiSuraLoginLog\";

        public Log() { 
        }

        public void Add(string sLog)
        {
            CreateDirector();
            string nombre = NombreArchivo();
            string cadena = "";

            cadena += DateTime.Now + " - " + sLog;
            StreamWriter sw = new StreamWriter(_path + "/" + nombre, true);
            sw.WriteLine(cadena);
            sw.Close();
        }

        private string NombreArchivo()
        {
            string nombre = string.Empty;
            nombre = "log_" + DateTime.Now.Day + "_" + DateTime.Now.Month + "_" + DateTime.Now.Year + ".txt";

            return nombre;
        }

        private void CreateDirector()
        {
            try
            {
                if (!Directory.Exists(this._path))
                {
                    Directory.CreateDirectory(this._path);
                }
            } catch (DirectoryNotFoundException ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}

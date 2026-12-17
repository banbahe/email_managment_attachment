using System;
using System.IO;

namespace EmailManagmentAttachment.Controllers
{
    public class AttachController : IAttach
    {
        private readonly string _pathinit = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments, Environment.SpecialFolderOption.Create),
            "emailmanagmentattachment", "iblanquelhotmailcom", "dist");

        public string pathinit => _pathinit;

        public string file { get; set; }
        public string source { get; set; }

        public bool CheckPath()
        {
            try
            {
                // Each attachment type gets its own subfolder under the destination.
                string tmp = Path.Combine(pathinit, Path.GetExtension(file).ToLower());
                if (Directory.Exists(tmp))
                    return true;

                Directory.CreateDirectory(tmp);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }

        public bool Move()
        {
            try
            {
                string extensionFolder = Path.GetExtension(file).ToLower();
                string target = Path.Combine(pathinit, extensionFolder, name());
                File.Copy(source, target, true);
                File.Delete(source);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }

        private string name()
        {
            return string.Concat(DateTimeOffset.Now.ToUnixTimeMilliseconds().ToString(), Path.GetExtension(file));
        }
    }
}
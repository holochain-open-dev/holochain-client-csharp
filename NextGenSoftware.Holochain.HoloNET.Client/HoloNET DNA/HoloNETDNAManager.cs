using System;
using System.IO;
using Newtonsoft.Json;
using NextGenSoftware.Holochain.HoloNET.Client.Interfaces;

namespace NextGenSoftware.Holochain.HoloNET.Client
{
    public static class HoloNETDNAManager
    {
        //public static string HoloNETDNAPath = "HoloNET_DNA.json";
        //public static string HoloNETDNAPath = "HoloNET_DNA.json";
        public static string HoloNETDNAPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NextGenSoftware\\HoloNET\\HoloNETDNA.json");
        public static IHoloNETDNA HoloNETDNA { get; set; } = new HoloNETDNA();

        public static IHoloNETDNA LoadDNA()
        {
            return LoadDNA(HoloNETDNAPath);
        }

        public static IHoloNETDNA LoadDNA(string holoNETDNAPath)
        {
            try
            {
                if (string.IsNullOrEmpty(holoNETDNAPath))
                    throw new ArgumentNullException("holoNETDNAPath", "holoNETDNAPath cannot be null.");

                HoloNETDNAPath = holoNETDNAPath;
                LoadError = null;

                using (StreamReader r = new StreamReader(holoNETDNAPath))
                {
                    string json = r.ReadToEnd();
                    HoloNETDNA = JsonConvert.DeserializeObject<global::NextGenSoftware.Holochain.HoloNET.Client.HoloNETDNA>(json); // Was <IHoloNETDNA>: Newtonsoft cannot instantiate an interface, so this always threw and LoadDNA returned null.
                    IsLoaded = true;
                    return HoloNETDNA;
                }
            }
            catch (ArgumentNullException ex)
            {
                throw;
            }
            catch (Exception ex) 
            {
                // A missing file just means the defaults; a file that cannot be read is reported by the next client created.
                if (!(ex is FileNotFoundException || ex is DirectoryNotFoundException))
                    LoadError = $"HoloNETDNA could not be read from {holoNETDNAPath}, so the default settings are used. {ex.Message}";

                return null; 
            }
        }

        public static bool IsLoaded { get; private set; }

        /// <summary>Why the last <see cref="LoadDNA(string)"/> could not read an existing settings file, or null.</summary>
        public static string LoadError { get; private set; }

        public static bool SaveDNA()
        {
            return SaveDNA(HoloNETDNAPath, HoloNETDNA);
        }

        public static bool SaveDNA(string holoNETDNAPath, IHoloNETDNA holoNETDNA)
        {
            try
            {
                if (string.IsNullOrEmpty(holoNETDNAPath))
                    throw new ArgumentNullException("holoNETDNAPath", "holoNETDNAPath cannot be null."); 

                if (holoNETDNA == null)
                    throw new ArgumentNullException("holoNETDNA", "holoNETDNA cannot be null.");

                FileInfo fileInfo = new FileInfo(holoNETDNAPath);

                if (!Directory.Exists(fileInfo.DirectoryName))
                    Directory.CreateDirectory(fileInfo.DirectoryName);

                HoloNETDNA = holoNETDNA;
                HoloNETDNAPath = holoNETDNAPath;

                string json = JsonConvert.SerializeObject(holoNETDNA);
                using StreamWriter writer = new StreamWriter(holoNETDNAPath);
                writer.Write(json);
                writer.Close();

                return true;
            }
            catch (ArgumentNullException ex)
            {
                throw;
            }
            catch (Exception ex) 
            {
                return false;
            }
        }
    }
}
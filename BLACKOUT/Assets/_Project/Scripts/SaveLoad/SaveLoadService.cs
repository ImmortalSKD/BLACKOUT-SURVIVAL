using System;
using System.IO;
using System.Text;
using Blackout.Core;
using UnityEngine;

namespace Blackout.SaveLoad
{
    public interface ISaveLoadService
    {
        bool Save(SavePayload snapshot);
        SavePayload Load(bool backupOnly = false);
        string Status { get; }
    }

    public sealed class SaveLoadService : ISaveLoadService
    {
        private readonly string path, temporary;
        private readonly SurvivalTuning tuning;
        private string Backup => path + ".bak";
        public string Status { get; private set; } = "";
        public SaveLoadService(string directory, SurvivalTuning tuning)
        {
            path = Path.Combine(directory, "savedata.json");
            temporary = Path.Combine(directory, "savedata_temp.json");
            this.tuning = tuning;
        }

        private static uint Crc(string json)
        {
            uint crc = uint.MaxValue;
            foreach (byte b in Encoding.UTF8.GetBytes(json))
            {
                crc ^= b;
                for (int i = 0; i < 8; i++)
                    crc = (crc >> 1) ^ ((crc & 1) == 0 ? 0u : 0xedb88320u);
            }
            return ~crc;
        }

        public static string Encode(SavePayload data)
        {
            return Seal(JsonUtility.ToJson(data));
        }
        // The previous format ends at clinicHelp. Check the exact older
        // document with its own checksum before accepting default expansion fields.
        private static bool OriginalRecord(string text,SavePayload data)
        {
            if (data.industrial || data.works != 0) return false;
            string current = JsonUtility.ToJson(data);
            int end = current.IndexOf(",\"industrial\":",StringComparison.Ordinal);
            return end > 0 && text == Seal(current.Substring(0,end)+"}");
        }
        private static string Seal(string json)
        {
            return json.Substring(0, json.Length - 1) + ",\"hash\":\"" + Crc(json).ToString("X8") + "\"}";
        }

        private SavePayload Read(string file)
        {
            try
            {
                var info = new FileInfo(file);
                if (!info.Exists || info.Length > 32768 || info.Length < 32) return null;
                string text = File.ReadAllText(file);
                // Canonical JSON comparison rejects missing, reordered, mistyped and duplicate fields.
                if (!text.StartsWith("{\"v\":1,", StringComparison.Ordinal) || !text.EndsWith("\"}")) return null;
                var data = JsonUtility.FromJson<SavePayload>(text);
                if (data == null || !data.Valid(tuning) || (text != Encode(data) && !OriginalRecord(text,data))) return null;
                return data;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException)
            {
                return null;
            }
        }

        public SavePayload Load(bool backupOnly = false)
        {
            var data = backupOnly ? null : Read(path);
            Status = "";
            if (data != null) return data;
            data = Read(Backup);
            Status = data != null ? "Recovered previous save." :
                File.Exists(path) || File.Exists(Backup) ? "Save damaged or incompatible. Start a new game." : "No save yet.";
            return data;
        }

        public bool Save(SavePayload snapshot)
        {
            if (snapshot == null || !snapshot.Valid(tuning)) { Status = "Save rejected. Check game state."; return false; }
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                var bytes = Encoding.UTF8.GetBytes(Encode(snapshot));
                using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(true);
                }
                if (Read(temporary) == null) { Status = "Write verification failed."; return false; }
                if (File.Exists(path)) File.Replace(temporary, path, Read(path) != null ? Backup : null);
                else File.Move(temporary, path);
                Status = "Game saved.";
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is NotSupportedException)
            {
                Status = "Could not save. Previous data retained.";
                return false;
            }
        }
    }
}

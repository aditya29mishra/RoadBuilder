using System.IO;
using System.Xml;
using UnityEditor.Android;

namespace RoadBuilderGame.Ads.Editor
{
    /// <summary>
    /// Google Play Families: a game for children must not ask for the advertising id. The ads SDK adds those permissions by itself,
    /// so the launcher manifest (it wins every merge) takes them out again in each Android build.
    /// </summary>
    public sealed class ChildSafeManifest : IPostGenerateGradleAndroidProject
    {
        private const string Android = "http://schemas.android.com/apk/res/android", Tools = "http://schemas.android.com/tools";
        public static readonly string[] Removed =
        {
            "com.google.android.gms.permission.AD_ID",
            "android.permission.ACCESS_ADSERVICES_AD_ID",
            "android.permission.ACCESS_ADSERVICES_TOPICS",
        };

        /// <summary>Google Analytics keeps counting plays, but collects no advertising or device id and never feeds ad personalisation.</summary>
        public static readonly string[] AnalyticsOff =
        {
            "google_analytics_adid_collection_enabled",
            "google_analytics_ssaid_collection_enabled",
            "google_analytics_default_allow_ad_storage",
            "google_analytics_default_allow_ad_user_data",
            "google_analytics_default_allow_ad_personalization_signals",
        };

        public int callbackOrder => 1000;

        public void OnPostGenerateGradleAndroidProject(string unityLibraryPath)
        {
            string path = Path.Combine(unityLibraryPath, "..", "launcher", "src", "main", "AndroidManifest.xml");
            if (!File.Exists(path)) throw new UnityEditor.Build.BuildFailedException("Launcher manifest not found, the advertising id permission cannot be removed: " + path);
            var doc = new XmlDocument(); doc.Load(path);
            Strip(doc);
            doc.Save(path);
        }

        public static void Strip(XmlDocument doc)
        {
            var root = doc.DocumentElement;
            root.SetAttribute("xmlns:tools", Tools);
            foreach (string name in Removed)
            {
                XmlElement found = null;
                foreach (XmlNode n in root.ChildNodes)
                    if (n is XmlElement e && e.Name == "uses-permission" && e.GetAttribute("name", Android) == name) found = e;
                if (found == null) { found = doc.CreateElement("uses-permission"); found.SetAttribute("name", Android, name); root.AppendChild(found); }
                found.SetAttribute("node", Tools, "remove");
            }
            var app = root["application"];
            if (app == null) app = (XmlElement)root.AppendChild(doc.CreateElement("application"));
            foreach (string name in AnalyticsOff)
            {
                XmlElement found = null;
                foreach (XmlNode n in app.ChildNodes)
                    if (n is XmlElement e && e.Name == "meta-data" && e.GetAttribute("name", Android) == name) found = e;
                if (found == null) { found = doc.CreateElement("meta-data"); found.SetAttribute("name", Android, name); app.AppendChild(found); }
                found.SetAttribute("value", Android, "false");
                found.SetAttribute("replace", Tools, "android:value");
            }
        }
    }
}

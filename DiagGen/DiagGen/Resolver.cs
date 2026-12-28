using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Win32;

namespace DiagGen;

public sealed class Resolver
{
	private const string BASE_PATH = "SOFTWARE\\Siemens\\Automation\\Openness\\";

	private static string AssemblyPath = "";

	private static string AssemblyPathHmi = "";

	private static string _version;

	public static string Version => _version;

	private Resolver()
	{
	}

	private static RegistryKey GetRegistryKey(string keyname)
	{
		RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
		RegistryKey registryKey2 = registryKey.OpenSubKey(keyname);
		if (registryKey2 == null)
		{
			registryKey.Dispose();
			registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Default);
			registryKey2 = registryKey.OpenSubKey(keyname);
		}
		if (registryKey2 == null)
		{
			registryKey.Dispose();
			registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
			registryKey2 = registryKey.OpenSubKey(keyname);
		}
		registryKey.Dispose();
		return registryKey2;
	}

	public static string GetAssemblyPath(string version)
	{
		string[] array = version.Split('.');
		string major = array[0];
		string minor = (array.Length > 1) ? array[1] : "0";
		_version = major + "." + minor;
		RegistryKey registryKey = GetRegistryKey("SOFTWARE\\Siemens\\Automation\\Openness\\" + _version + "\\PublicAPI\\");
		if (registryKey != null)
		{
			using (registryKey)
			{
				string[] subKeys = registryKey.GetSubKeyNames();
				if (subKeys != null && subKeys.Length > 0)
				{
					RegistryKey registryKey2 = registryKey.OpenSubKey(subKeys.Last());
					if (registryKey2 != null)
					{
						using (registryKey2)
						{
							AssemblyPath = registryKey2.GetValue("Siemens.Engineering")?.ToString();
							AssemblyPathHmi = registryKey2.GetValue("Siemens.Engineering.Hmi")?.ToString();
							if (!string.IsNullOrEmpty(AssemblyPath) && File.Exists(AssemblyPath))
							{
								return AssemblyPath;
							}
						}
					}
				}
			}
		}
		string versionFolder = (minor == "0") ? ("V" + major) : ("V" + major + "_" + minor);
		string[] portalDirs = Directory.Exists("C:\\Program Files\\Siemens\\Automation")
			? Directory.GetDirectories("C:\\Program Files\\Siemens\\Automation", "Portal V*")
			: new string[0];
		foreach (string portalDir in portalDirs.OrderByDescending(d => d))
		{
			string candidate = Path.Combine(portalDir, "PublicAPI", versionFolder, "Siemens.Engineering.dll");
			if (File.Exists(candidate))
			{
				AssemblyPath = candidate;
				AssemblyPathHmi = Path.Combine(portalDir, "PublicAPI", versionFolder, "Siemens.Engineering.Hmi.dll");
				return AssemblyPath;
			}
		}
		return null;
	}

	public static Assembly OnResolve(object sender, ResolveEventArgs args)
	{
		Assembly.GetExecutingAssembly();
		AssemblyName assemblyName = new AssemblyName(args.Name);
		if (assemblyName.Name.EndsWith("Siemens.Engineering") && !string.IsNullOrEmpty(AssemblyPath) && File.Exists(AssemblyPath))
		{
			return Assembly.LoadFrom(AssemblyPath);
		}
		if (assemblyName.Name.EndsWith("Siemens.Engineering.Hmi") && !string.IsNullOrEmpty(AssemblyPathHmi) && File.Exists(AssemblyPathHmi))
		{
			return Assembly.LoadFrom(AssemblyPathHmi);
		}
		return null;
	}
}

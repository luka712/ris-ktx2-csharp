using System.Reflection;
using System.Runtime.InteropServices;

namespace RisKtx2.Native
{
    /// <summary>
    /// Locates and loads the native <c>ris_ktx2</c> library (prebuilt binaries from the
    /// <see href="https://github.com/luka712/ris-ktx2-cpp/releases">ris-ktx2-cpp releases</see>).
    /// </summary>
    /// <remarks>
    /// Search order:
    /// <list type="number">
    /// <item><see cref="LibraryPath"/>, if set before the first native call.</item>
    /// <item>The <c>RIS_KTX2_NATIVE_PATH</c> environment variable: a library file, or a directory that contains it
    /// (for example a local ris-ktx2-cpp CMake build directory).</item>
    /// <item><c>runtimes/&lt;rid&gt;/native/</c> next to the application (how the NuGet package ships it).</item>
    /// <item>The application directory.</item>
    /// <item>The default OS search (<c>PATH</c>, <c>LD_LIBRARY_PATH</c>, <c>DYLD_LIBRARY_PATH</c>, system directories).</item>
    /// </list>
    /// </remarks>
    public static class NativeResolver
    {
        private const string BaseName = "ris_ktx2";

        /// <summary>
        /// Name of the environment variable that overrides the native library location.
        /// </summary>
        public const string NativePathEnvironmentVariable = "RIS_KTX2_NATIVE_PATH";

        private static readonly object _lock = new();
        private static bool _isSetup;

        /// <summary>
        /// Optional explicit path to the native library file or to the directory that contains it.
        /// Must be set before the first native call.
        /// </summary>
        public static string? LibraryPath { get; set; }

        /// <summary>
        /// Registers the import resolver. Called automatically by the library; safe to call more than once.
        /// </summary>
        public static void Setup()
        {
            lock (_lock)
            {
                if (_isSetup)
                {
                    return;
                }

                _isSetup = true;
                NativeLibrary.SetDllImportResolver(typeof(NativeResolver).Assembly, Resolve);
            }
        }

        private static IntPtr Resolve(
            string libraryName,
            Assembly assembly,
            DllImportSearchPath? searchPath)
        {
            if (libraryName != BaseName)
            {
                return IntPtr.Zero; // only handle our library
            }

            var searched = new List<string>();
            foreach (string candidate in GetCandidates())
            {
                searched.Add(candidate);
                if (File.Exists(candidate) && NativeLibrary.TryLoad(candidate, out IntPtr handle))
                {
                    return handle;
                }
            }

            if (NativeLibrary.TryLoad(libraryName, assembly, searchPath, out IntPtr systemHandle))
            {
                return systemHandle;
            }

            throw new DllNotFoundException(
                $"Native library '{BaseName}' not found. Searched: {string.Join(", ", searched)} and the default OS search path. " +
                $"Download it from https://github.com/luka712/ris-ktx2-cpp/releases (or run scripts/fetch-native), " +
                $"or set {NativePathEnvironmentVariable} to the library file or its directory.");
        }

        private static IEnumerable<string> GetCandidates()
        {
            string[] fileNames = GetFileNames();

            foreach (string? overridePath in new[] { LibraryPath, Environment.GetEnvironmentVariable(NativePathEnvironmentVariable) })
            {
                if (string.IsNullOrWhiteSpace(overridePath))
                {
                    continue;
                }

                if (Directory.Exists(overridePath))
                {
                    foreach (string fileName in fileNames)
                    {
                        yield return Path.Combine(overridePath, fileName);
                    }
                }
                else
                {
                    yield return overridePath;
                }
            }

            string nativeDir = Path.Combine(AppContext.BaseDirectory, "runtimes", GetRuntimeIdentifier(), "native");
            foreach (string fileName in fileNames)
            {
                yield return Path.Combine(nativeDir, fileName);
            }

            foreach (string fileName in fileNames)
            {
                yield return Path.Combine(AppContext.BaseDirectory, fileName);
            }
        }

        private static string[] GetFileNames()
        {
            if (OperatingSystem.IsWindows())
            {
                return [BaseName + ".dll", "lib" + BaseName + ".dll"];
            }

            string ext = OperatingSystem.IsMacOS() ? ".dylib" : ".so";
            return ["lib" + BaseName + ext, BaseName + ext];
        }

        private static string GetRuntimeIdentifier()
        {
            string os = OperatingSystem.IsWindows() ? "win" :
                        OperatingSystem.IsLinux() ? "linux" :
                        OperatingSystem.IsMacOS() ? "osx" : "unknown";

            string arch = RuntimeInformation.ProcessArchitecture switch
            {
                Architecture.X64 => "x64",
                Architecture.X86 => "x86",
                Architecture.Arm64 => "arm64",
                Architecture.Arm => "arm",
                _ => "unknown"
            };

            return $"{os}-{arch}";
        }
    }
}

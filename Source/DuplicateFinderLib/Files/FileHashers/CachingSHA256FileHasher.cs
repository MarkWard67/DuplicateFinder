using System.Security.Cryptography;

namespace DuplicateFinderLib.Files.FileHashers;

public class CachingSha256FileHasher() : CachingFileHasher(SHA256.Create());
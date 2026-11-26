namespace DuplicateFinder;

internal enum CommandType
{
    ExtractZipFiles,
    FindDuplicatesWithinFolders,
    FindSimilarFilesWithinFolders,
    FindDuplicatesAcrossFolders,
    FindSimilarFilesAcrossFolders,

    DeleteSimilarFilesWithinSpecificFolders,

    FindCroppableImages
}
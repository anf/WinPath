using System;
using System.Globalization;
using System.IO;
using Xunit;

namespace WinPath.Tests
{
    [CollectionDefinition("Backup listing console", DisableParallelization = true)]
    public class BackupListingConsoleCollection { }

    [Collection("Backup listing console")]
    public class BackupListingTests
    {
        [Theory]
        [InlineData(HandleEventType.ListAllBackups)]
        [InlineData(HandleEventType.ListLatestBackups)]
        [InlineData(HandleEventType.ListBackups)]
        public void ListBackupsUsesCreationTimeAfterRename(HandleEventType eventType)
        {
            var directory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()));
            TextWriter originalOutput = Console.Out;
            using var output = new StringWriter(CultureInfo.CurrentCulture);
            try
            {
                string originalFile = Path.Combine(directory.FullName, DateTime.Now.ToFileTime().ToString());
                string renamedFile = Path.Combine(directory.FullName, "renamed.txt");
                File.WriteAllText(originalFile, "example backup");
                File.Move(originalFile, renamedFile);

                Console.SetOut(output);
                Backup.ListBackups(eventType, directory.FullName);

                string expectedDate = File.GetCreationTime(renamedFile).GetDateTimeFormats()[12];
                Assert.Contains("renamed.txt | " + expectedDate, output.ToString());
            }
            finally
            {
                Console.SetOut(originalOutput);
                directory.Delete(recursive: true);
            }
        }
    }
}

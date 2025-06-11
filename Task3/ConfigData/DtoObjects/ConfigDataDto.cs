namespace Task3.ConfigData.DtoObjects
{
    public class ConfigDataDto
    {
        public required string Url { get; set; }
        public required string Browser { get; set; }
        public required int MainPageWaitTimeout { get; set; }
        public required int FindElementWaitTimeout { get; set; }
        public required int FormWaitTimeout { get; set; }
        public required int DefaultWaitTimeout { get; set; }
        public required string LogFilePath { get; set; }
    }
}

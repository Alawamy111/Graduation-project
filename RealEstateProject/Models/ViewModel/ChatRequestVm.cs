using System.Collections.Generic;

public class ChatRequestVm
{
    public string Question { get; set; }
    public List<string> FilePaths { get; set; } = new();
}

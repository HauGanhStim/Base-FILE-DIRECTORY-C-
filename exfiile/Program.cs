using System.Data;
using System.IO;
using System.Xml.XPath;
string folderPath = @"C:\Users\Lenovo\Downloads\MY FILE";

System.Console.WriteLine("Dang Quet Thua Muc...!");
if(!Directory.Exists(folderPath))
{
    System.Console.WriteLine("Thu Muc Khong Ton Tai");
    return;
}
var rules = new Dictionary<string , List<string>>
{
                { "HinhAnh", new List<string> { ".jpg", ".jpeg", ".png", ".gif" } },
                { "TaiLieu", new List<string> { ".pdf", ".docx", ".txt", ".xlsx" } },
                { "PhanMem", new List<string> { ".exe", ".msi", ".zip", ".rar" } }
};

// LẤY DANH SÁCH FILE

string[] Files = Directory.GetFiles(folderPath);
if(Files.Length == 0)
{
    System.Console.WriteLine("khong co files nao trong thuc muc ca!!! broooother");
    return;
}
foreach(var filepath in Files)
{
    string fileName = Path.GetFileName(filepath);
    string fileExtention = Path.GetExtension(filepath);
    string destFolder = "Khac"; // thu muc dich den 
    bool isFound = false;
   // TÌM THƯ MỤC ĐÍCH
    foreach(var rule in rules)
    {
        if(rule.Value.Contains(fileExtention))
        {
            destFolder = rule.Key;
            isFound = true;
            break;
        }      
    }
    if(isFound)
    {
        // TAO DUONG DAN TOI THU MUC DICH'
        string destFolderPath = Path.Combine(folderPath, destFolder);

        // TAO THUC MUC DICH' NEU CHUA CO
        if(!Directory.Exists(destFolderPath))
        {
            Directory.CreateDirectory(destFolderPath);
        }
        //TAO DUONG DAN FILE DEN THU MUC DICH'
        string destFilePath = Path.Combine(destFolderPath, fileName);

        //DI CHUYEN FILE 
        try
        {
            if(File.Exists(destFilePath))
            {
                string fileNmaeWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                string newNamer = $"{fileNmaeWithoutExt}_{DateTime.Now.Ticks}{fileExtention}";
                destFilePath = Path.Combine(destFilePath, newNamer);
            }
            File.Move(filepath, destFilePath);
            Console.WriteLine($"Da Chuyen {fileName} -> {destFilePath}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Loi Khi Chuyen {fileName}: {ex.Message}");

        }
    }
};
System.Console.WriteLine("Hoan Thanh");


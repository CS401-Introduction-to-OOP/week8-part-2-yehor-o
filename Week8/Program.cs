using Week8;

var file = new FileResource("report.txt");
var network = new NetworkResource("api.company.local");
var manager = new ResourseManager<Resourse>();
// TODO:
// 1. Add resources to manager
manager.Add(network);
manager.Add(file);

// 2. Open all resources
manager.OpenAll();

// 3. Demonstrate using with one disposable resource

using (file)
{
    file.Open();
}
// 4. Close all resources
manager.CloseAll();

Console.WriteLine("Done.");
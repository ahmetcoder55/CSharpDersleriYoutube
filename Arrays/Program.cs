//Console.WriteLine("Hello, World!");


//Diziler => Arrays == [] -Listeler

string[] names ={"Ahmet","Mehmet","Ayşe","Ali","Zeynep"};

//foreach (string name in names)
//{
//    Console.WriteLine($"İSİM:{name}");
//}

for(int i = 0; i < names.Length; i++)
{
    Console.WriteLine($"İSİM:{names[i]}");
}
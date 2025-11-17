try
{
    string[] lines = File.ReadAllLines("C:\\Users\\m.a.oliveira.junior\\OneDrive - Avanade\\Documents\\Personal\\bootcamp-dio-avanade-ai\\ExemploExceptions\\ExemploExceptions\\Files\\testfile1.txt");

    foreach (var line in lines)
    {
        Console.WriteLine(line);
    }
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"Ocorreu um erro na leitura do arquivo. O arquivo não foi encontrado. {ex.Message}");
}
catch (DirectoryNotFoundException ex)
{ 
    Console.WriteLine($"Ocorreu um erro na leitura do arquivo. O caminho da pasta não foi encontrado. {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Ocorreu uma exceção genérica. {ex.Message}");
}
finally
{
    Console.WriteLine("Concluindo a execução do arquivo.");
}
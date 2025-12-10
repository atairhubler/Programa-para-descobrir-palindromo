// See https://aka.ms/new-console-template for more information
using Programa_para_clube.Models;



menuPrincipal();

void menuPrincipal()
{

    Console.Write("Digite a palavra que quer saber se é palíndromo: ");
    var palavraDigitada = Console.ReadLine();

    int contagem = palavraDigitada!.Length;

    VerificarPalavra(contagem, palavraDigitada);
    Console.ReadKey();
    Console.Clear();

    menuPrincipal();

}

bool VerificarPalavra(int contagem, string palavraDigitada)
{
    for (int i = 0; i < contagem; i++)
    {
        var a = char.ToUpper(palavraDigitada[i]);
        var b = char.ToUpper(palavraDigitada[contagem - i -1]);

        if (a == b)
        {
            continue;
        }
        else
        {
            Console.WriteLine($"\nPalavra {palavraDigitada} não é palíndromo");
            return false;            
        }
    }
    Console.WriteLine($"\nPalavra {palavraDigitada} é palíndromo");
    return true;
}




// 1. Peça a nota de um aluno e classifique: Aprovado (>=7), Recuperação (>=5) ou Reprovado.

using System.Net.Http.Headers;

Console.WriteLine("Digite a primeira nota: "); // Pede ao usuário que insira a primeira nota
string nota1 = Console.ReadLine(); // Consome o dado inserido pelo usuário
Console.WriteLine("Digite a segunda nota: "); // Pede ao usuário que insira a segunda nota
string nota2 = Console.ReadLine(); // Consome o dado inserido pelo usuário
Console.WriteLine("Digite a terceira nota: "); // Pede ao usuário que insira a terceira nota
string nota3 = Console.ReadLine(); // Consome o dado inserido pelo usuário

// Começa estrutura de condição para converter valores string em double

// Estrutura de condição para nota1
if (double.TryParse(nota1, out double n1)) // Condição para converter nota1(string) para nota1(double)
{
    Console.WriteLine("Convertido!"); // Imprime na tela que o número foi convertido com sucesso
}
else // Condição se não para caso o usuário digite um dado que não sejá númerico
{
    Console.WriteLine("Não convertido! Tente um número."); // Imprime na tela o erro e demonstra como resolve-lo
}

// Estrutura de condição para nota2
if (double.TryParse(nota2, out double n2)) // Condição para converter nota2(string) para nota2(double)
{
    Console.WriteLine("Convertido!"); // Imprime na tela que que o número foi convertido com sucesso
}
else
{
    Console.WriteLine("Não convertido! Tente um número."); // Imprime na tela o erro e demonstra como resolve-lo
}

// Estrutura de condição para nota3
if (double.TryParse(nota3, out double n3)) // Condição para converter nota3(string) para nota3(double)
{
    Console.WriteLine("Convertido!"); // Imprime na tela que o número foi convertido com sucesso
}
else
{
    Console.WriteLine("Não convertido! Tente um número."); // Imprime na tela o erro e demonstra como resolve-lo
}

double media = (n1 + n2 + n3) / 3; // Declara variável média como double e faz a operação para consumir a média

// Estrutura de condição para validar se o aluno vai ser aprovado || reprovado || recuperação
if (media >= 7) // Se nota for maior ou igual a 7
{
    Console.WriteLine($"O aluno foi aprovado! Sua média final foi: {media}"); // Imprime na tela que o aluno foi aprovado e sua média final
}
else if (media >= 5) // Se nota for maior ou igual a 5
{
    Console.WriteLine($"O aluno está em recuperação! Sua média final foi: {media}"); // Imprime na tela que o aluno está de recuperação e sua média final
}
else // Se as duas condições não forem verdadeiras (se não)
{
    Console.WriteLine($"O aluno está reprovado! Sua média final foi: {media}"); // Imprime na tela que o aluno está reprovado e sua média final
}

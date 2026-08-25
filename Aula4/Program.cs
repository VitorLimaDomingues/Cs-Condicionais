// 1. Peça a nota de um aluno e classifique: Aprovado (>=7), Recuperação (>=5) ou Reprovado.

using System.Net.Http.Headers;
using System.Numerics;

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

// 2. Solicite um número de 1 a 7 e exiba o dia da semana correspondente usando switch

Console.WriteLine("Digite um número e 1 a 7"); // Imprime na tela para que o usuário digite um número de 1 a 7

string dia = Console.ReadLine(); // Consome o dado inserido pelo usuário

// Começa estrutura de condição para converter string(dia) para int(dia);

if (int.TryParse(dia, out int d)) // Condição para conversão 
{
    Console.WriteLine("Convertido!"); // Imprime na tela que o número foi convertido com sucesso
}
else // Se a condição não for verdadeira (se não)
{
    Console.WriteLine("Não convertido! Tente um número."); // Imprime na tela o erro e demonstra como resolve-lo
}

// Estrutura de condição (SWITCH)
switch(d) // Condição switch
{
    case 1: // Caso for igual a 1
        Console.WriteLine("Segunda-Feira"); // Imprime na tela que 1 = segunda-feira
        break; // Quebra o código
    case 2: // Caso for igual a 2 
        Console.WriteLine("Terça-Feira"); // Imprime na tela que 2 = terça-feira
        break; // Quebra o código
    case 3: // Caso for igual a 3 
        Console.WriteLine("Quarta-Feira"); // Imprime na tela que 3 = quarta-feira
        break; // Quebra o código
    case 4: // Caso for igual a 4 
        Console.WriteLine("Quinta-Feira"); // Imprime na tela que 4 = quinta-feira
        break; // Quebra o código
    case 5: // Caso for igual a 5 
        Console.WriteLine("Sexta-Feira"); // Imprime na tela que 5 = sexta-feira
        break; // Quebra o código
    case 6: // Caso for igual a 6 
        Console.WriteLine("Sabádo"); // Imprime na tela que 6 = sabádo
        break; // Quebra o código
    case 7: // Caso for igual a 7 
        Console.WriteLine("Domingo"); // Imprime na tela que 7 = domingo
        break; // Quebra o código
    default: // Se não atender nenhum case
        Console.WriteLine("Número inválido. Digite um número de 1 a 7"); // Imprime na tela que o número é inválido e mostra ao usuário como resolver
        break; // Quebra o código
}

// 3. Use uma switch expression para converter um código HTTP em uma mensagem. [professor: informe os códigos e as mensagens que devem ser usados.]

int http = 200; // Declara a variável http com o valor 200
// Estrutura de condição switch expression
string mensagem = http switch // começa estrutura de condição switch expression
{
    200 => "OK", // se o valor for 200, retorna a mensagem OK
    404 => "Não encontrado", // se o valor for 404, retorna NÃO ENCONTRADO
    500 => "Erro interno", // se o valor for 500, retorna erro interno
    _ => "Código desconhecido" // Se não atender nenhuma das condições acima, retorna código desconhecido (se não)
};

Console.WriteLine(mensagem); // Imprime na tela a mensagem

// 4. Solicite três números e exiba o maior valor usando operador ternário.

Console.WriteLine("Digite o primeiro número:"); // Imprime na tela para informar o usuário para digitar o primeiro número
string numero1 = Console.ReadLine(); // Consome o dado digitado pelo usuário
Console.WriteLine("Digite o segundo número:"); // Imprime na tela para informar o usuário para digitar o segundo número
string numero2 = Console.ReadLine(); // Consome o dado digitado pelo usuário
Console.WriteLine("Digite o terceiro número:"); // Imprime na tela para informar o usuário para digitar o terceiro número
string numero3 = Console.ReadLine(); // Consome o dado digitado pelo usuário

// Estrutura de condição para converter as strings
if (int.TryParse(numero1, out int nu1)) // Converte a variável numero1(string) para nu1(int)
{
    Console.WriteLine("Convertido!"); // Imprime na tela que o número foi convertido com sucesso
} else
{
    Console.WriteLine(""); // Imprime na tela o erro e demonstra como resolve-lo
}

if (int.TryParse(numero2, out int nu2)) // Converte a variável numero2(string) para nu2(int)
{
    Console.WriteLine("Convertido!"); // Imprime na tela que o número foi convertido com sucesso
}
else
{
    Console.WriteLine(""); // Imprime na tela o erro e demonstra como resolve-lo
}

if (int.TryParse(numero3, out int nu3)) // Converte a variável numero3(string) para nu3(int)
{
    Console.WriteLine("Convertido!"); // Imprime na tela que o número foi convertido com sucesso
}
else
{
    Console.WriteLine(""); // Imprime na tela o erro e demonstra como resolve-lo
}

if (nu1 > nu2 && nu1 > nu3) // Condição para verificar se nu1 é maior que nu2 e nu3
{
    Console.WriteLine($"O maior número é: {nu1}"); // Imprime na tela que o maior número é nu1
}
else if (nu2 > nu1 && nu2 > nu3) // Condição para verificar se nu2 é maior que nu1 e nu3
{
    Console.WriteLine($"O maior número é: {nu2}"); // Imprime na tela que o maior número é nu2
}
else if (nu3 > nu1 && nu3 > nu2) // Condição para verificar se nu3 é maior que nu1 e nu2
{
    Console.WriteLine($"O maior número é: {nu3}"); // Imprime na tela que o maior número é nu3
}
else // Se não atender nenhuma das condições acima
{
    Console.WriteLine("Os números são iguais."); // Imprime na tela que os números são iguais
}

// 5.

Console.WriteLine("Digite sua altura:"); // Imprime na tela para informar o usuário para digitar sua altura
string altura = Console.ReadLine(); // Consome o dado digitado pelo usuário
Console.WriteLine("Digite seu peso:"); // Imprime na tela para informar o usuário para digitar seu peso
string peso = Console.ReadLine(); // Consome o dado digitado pelo usuário


// Estrutura de condição para converter as strings altura e peso

if (double.TryParse(altura, out double a))// Condição para converter altura(string) para h(double) e peso(string) para p(double)
{
    Console.WriteLine("Convertido!"); // Imprime na tela que o número foi convertido com sucesso
}
else // Se não atender a condição acima
{
    Console.WriteLine("Não convertido! Tente um número."); // Imprime na tela o erro e demonstra como resolve-lo
}
if (double.TryParse(peso, out double p)) // Condição para converter peso(string) para p(double)
{
    Console.WriteLine("Convertido!"); // Imprime na tela que o número foi convertido com sucesso
}
else // Se não atender a condição acima
{
    Console.WriteLine("Não convertido! Tente um número."); // Imprime na tela o erro e demonstra como resolve-lo
}


double imc = p / (a * a); // Declara variável imc como double e faz a operação para consumir o IMC

if (imc < 18.5) // Condição para verificar se o IMC é menor que 18.5
{
    Console.WriteLine($"Seu IMC é: {imc}. Você está abaixo do peso."); // Imprime na tela que o IMC é menor que 18.5 e que a pessoa está abaixo do peso
}
else if (imc >= 18.5 && imc < 25) // Condição para verificar se o IMC é maior ou igual a 18.5 e menor que 25
{
    Console.WriteLine($"Seu IMC é: {imc}. Você está com o peso normal."); // Imprime na tela que o IMC está entre 18.5 e 24.9
}
else if (imc >= 25 && imc < 30) // Condição para verificar se o IMC é maior ou igual a 25 e menor que 30
{
    Console.WriteLine($"Seu IMC é: {imc}. Você está acima do peso."); // Imprime na tela que o IMC está entre 25 e 29.9
}
else if (imc >= 30) // Condição para verificar se o IMC é maior ou igual a 30
{
    Console.WriteLine($"Seu IMC é: {imc}. Você está com obesidade."); // Imprime na tela que o IMC é maior ou igual a 30
}
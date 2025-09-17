// Lista de Exercícios – Sintaxe Básica em C#
// 1 - Soma de 3 notas e mostre a média deles.
double num1, num2, num3, resultado, media;

Console.WriteLine("Digite a primeira Nota:");
num1 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite a segunda Nota:");
num2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite a terceira Nota:");
num3 = Convert.ToDouble(Console.ReadLine());

resultado = num1 + num2 + num3;
media = resultado / 3;
Console.WriteLine($"A soma das notas é: {resultado}; E sua média é: {media}");



// 2 - Temperatura Leia uma temperatura em Celsius e converta para Fahrenheit usando a fórmula: F = (C * 9 / 5) + 32
double celsius, fahrenheit;

Console.WriteLine("Digite a temperatura em Celsius:");
celsius = Convert.ToDouble(Console.ReadLine());

fahrenheit = (celsius * 9 / 5) + 32;
Console.WriteLine($"A temperatura em Fahrenheit é: {fahrenheit}°F");



// 3 - Área de Quadrado: Leia o lado de um quadrado e calcule a área (lado * lado). Mostre o resultado.
double lado, area;

Console.WriteLine("Digite o valor do lado do quadrado:");
lado = Convert.ToDouble(Console.ReadLine());
area = lado * lado;
Console.WriteLine($"A área do quadrado é: {area}");



// 4 - Área de Triângulo: Leia a base e a altura de um triângulo e calcule a área: (base * altura) / 2
double baseTriangulo, altura, areaTriangulo;

Console.WriteLine("Digite o valor da base do triângulo:");
baseTriangulo = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite o valor da altura do triângulo:");
altura = Convert.ToDouble(Console.ReadLine());

areaTriangulo = (baseTriangulo * altura) / 2;
Console.WriteLine($"A área do triângulo é: {areaTriangulo}");




// 5 - Constante – Área do Círculo Declare uma constante PI = 3.14159. Peça o raio de um círculo e calcule a área (PI * raio * raio).
const double PI = 3.14159;
double raio, areaCirculo;

Console.WriteLine("Digite o valor do raio do círculo:");
raio = Convert.ToDouble(Console.ReadLine());

areaCirculo = PI * raio * raio;
Console.WriteLine($"A área do círculo é: {areaCirculo}");




// 6 - Perímetro do Retângulo Peça a largura e a altura de um retângulo e calcule o perímetro: Perímetro = 2 * (largura + altura)
double largura, alturaRetangulo, perimetro;

Console.WriteLine("Digite o valor da largura do retângulo:");
largura = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite o valor da altura do retângulo:");
alturaRetangulo = Convert.ToDouble(Console.ReadLine());

perimetro = 2 * (largura + alturaRetangulo);
Console.WriteLine($"O perímetro do retângulo é: {perimetro}");
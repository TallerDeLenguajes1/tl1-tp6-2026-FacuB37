Console.WriteLine("Hello, World!");

int a;

int b;

a=10;

b=a;

Console.WriteLine("valor de a:"+a);
Console.WriteLine("valor de b:"+b);

Console.WriteLine("----Ejercicio 1------");

string s=Console.ReadLine();
int i=0;
bool resultado=int.TryParse(s,out i);
if(resultado && i> 0){
    Console.WriteLine("i:"+i);
}
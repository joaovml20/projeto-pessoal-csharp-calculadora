public class Principal{
    public static void Main(string[]args){
        double numero1, numero2, resultado;
        System.Console.WriteLine("Digite o valor do prmeiro numero:");
        numero1 = Double.parse(System.Console.ReadLine());
        System.Console.WriteLine("Digite o valor do segundo numero: ");
        numero2 = Double.parse(System.Console.ReadLine());
        resultado = numero1 + numero2;
        System.Console.WriteLine("resultado: {0}",resultado);
    }
}

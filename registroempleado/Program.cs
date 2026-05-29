
Empleado[] empleados = new Empleado[10];
void agregarEmpleado(int pos)
{
    Console.Write("Nombre:");
    empleados[pos].Nombres = Console.ReadLine()!;
    Console.Write("Apellido: ");
    empleados[pos].Apellidos = Console.ReadLine()!;
    Console.Write("Cargo: ");
    empleados[pos].Cargo = Console.ReadLine()!;
    Console.Write("Salario: ");
    empleados[pos].Salario = double.Parse(Console.ReadLine()!);
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("registro guardado satisfactoriamente");
    Console.ResetColor();
}

struct Empleado
{
    public string Nombres;
    public string Apellidos;
    public string Cargo;
    public double Salario;
}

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

int menu()
{
    Console.WriteLine("1.agregar \n2.mostrar \n3 eliminar \n4.salir \nDigite su opción: ");
    int op = int.Parse(Console.ReadLine()!);
    return op;
}

int main()
{
    int op = 0, i = 0;

    do
    {
        Console.WriteLine($"registro: {i + 1}");
        op = menu();
        switch (op)
        {
            case 1:
                agregarEmpleado(i++);
                break;
        }
    } while (op != 4);
    return 0;
}

main();

struct Empleado
{
    public string Nombres;
    public string Apellidos;
    public string Cargo;
    public double Salario;
}
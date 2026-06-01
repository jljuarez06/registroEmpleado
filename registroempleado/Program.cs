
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
    Console.ReadKey();
    Console.ResetColor();
}
void mostrarDatos(int pos)
{

    Console.WriteLine("mostrar registros");
    for(int i = 0; i < pos; i++)
    {
        Console.WriteLine($"Nombre: {empleados[i].Nombres} \nApellidos: {empleados[i].Apellidos} \nCargo: {empleados[i].Cargo} \nSalario: {empleados[i].Salario}");
    }
    Console.ReadKey();
}

int menu()
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("1.agregar \n2.mostrar \n3 guardar \n4.salir \nDigite su opción: ");
    Console.ForegroundColor = ConsoleColor.Blue;
    int op = int.Parse(Console.ReadLine()!);
    Console.ResetColor();
    return op;
    
}

void guardarEmpleados(int pos)
{
    StreamWriter archivo = new StreamWriter("C:\\semana 12\\empleados.csv");
    for(int i = 0; i < pos; i++)
    {
        archivo.WriteLine($"{empleados[i].Nombres}; {empleados[i].Apellidos}; {empleados[i].Cargo}; {empleados[i].Salario}");
    }
    archivo.Close();
    Console.WriteLine("registros guardados.");
    Console.ReadKey();
}



int main()
{
    int op = 0, i = 0;
    Console.Write("cargando");
    for(int j = 0; j < 10; j++)
    {
        Thread.Sleep(1000);
        Console.Write(".");

    }
    do
    {
        Console.WriteLine($"registro: {i + 1}");
        op = menu();
        switch (op)
        {
            case 1:
                agregarEmpleado(i++);
                break;
            case 2:
                mostrarDatos(i);
                break;
            case 3:
                guardarEmpleados(i);
                break;
            default:
            
                Console.WriteLine("opcion invalidad");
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
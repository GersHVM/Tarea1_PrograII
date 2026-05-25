using System;

class Program
{
    static void Main()
    {
        string cedula, nombre;
        int tipo, horas;

        double precioHora;
        double salarioOrdinario, aumento;
        double salarioBruto, deduccion, salarioNeto;

        char continuar;

        // Variables para estadísticas
        int cantOperario = 0;
        int cantTecnico = 0;
        int cantProfesional = 0;

        double acumOperario = 0;
        double acumTecnico = 0;
        double acumProfesional = 0;

        do
        {
            Console.Write("Digite la cedula: ");
            cedula = Console.ReadLine();

            Console.Write("Digite el nombre: ");
            nombre = Console.ReadLine();

            Console.Write("Tipo de empleado (1-Operario, 2-Tecnico, 3-Profesional): ");
            tipo = Convert.ToInt32(Console.ReadLine());

            Console.Write("Cantidad de horas laboradas: ");
            horas = Convert.ToInt32(Console.ReadLine());

            Console.Write("Precio por hora: ");
            precioHora = Convert.ToDouble(Console.ReadLine());

            // Salario ordinario
            salarioOrdinario = horas * precioHora;

            // Aumento
            if (tipo == 1)
            {
                aumento = salarioOrdinario * 0.15;
            }
            else if (tipo == 2)
            {
                aumento = salarioOrdinario * 0.10;
            }
            else
            {
                aumento = salarioOrdinario * 0.05;
            }

            // Cálculos
            salarioBruto = salarioOrdinario + aumento;

            deduccion = salarioBruto * 0.0917;

            salarioNeto = salarioBruto - deduccion;

            // Mostrar datos
            Console.WriteLine("\n------ DATOS DEL EMPLEADO ------");

            Console.WriteLine("Cedula: " + cedula);
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Tipo Empleado: " + tipo);
            Console.WriteLine("Salario por Hora: " + precioHora);
            Console.WriteLine("Cantidad Horas: " + horas);
            Console.WriteLine("Salario Ordinario: " + salarioOrdinario);
            Console.WriteLine("Aumento: " + aumento);
            Console.WriteLine("Salario Bruto: " + salarioBruto);
            Console.WriteLine("Deduccion CCSS: " + deduccion);
            Console.WriteLine("Salario Neto: " + salarioNeto);

            // Estadísticas
            if (tipo == 1)
            {
                cantOperario++;
                acumOperario += salarioNeto;
            }
            else if (tipo == 2)
            {
                cantTecnico++;
                acumTecnico += salarioNeto;
            }
            else if (tipo == 3)
            {
                cantProfesional++;
                acumProfesional += salarioNeto;
            }

            Console.Write("\nDesea registrar otro empleado? (s/n): ");
            continuar = Convert.ToChar(Console.ReadLine());

        } while (continuar == 's' || continuar == 'S');


        // Mostrar estadísticas
        Console.WriteLine("\n======= ESTADISTICAS =======");

        Console.WriteLine("\nOperarios");
        Console.WriteLine("Cantidad: " + cantOperario);
        Console.WriteLine("Acumulado Salario Neto: " + acumOperario);

        if (cantOperario > 0)
            Console.WriteLine("Promedio: " + (acumOperario / cantOperario));
        else
            Console.WriteLine("Promedio: 0");


        Console.WriteLine("\nTecnicos");
        Console.WriteLine("Cantidad: " + cantTecnico);
        Console.WriteLine("Acumulado Salario Neto: " + acumTecnico);

        if (cantTecnico > 0)
            Console.WriteLine("Promedio: " + (acumTecnico / cantTecnico));
        else
            Console.WriteLine("Promedio: 0");


        Console.WriteLine("\nProfesionales");
        Console.WriteLine("Cantidad: " + cantProfesional);
        Console.WriteLine("Acumulado Salario Neto: " + acumProfesional);

        if (cantProfesional > 0)
            Console.WriteLine("Promedio: " + (acumProfesional / cantProfesional));
        else
            Console.WriteLine("Promedio: 0");

    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // --- Bloques originales y ejemplos (todos comentados) ---

            // Auto examples
            // Auto coche1 = new Auto("Toyota", "Corolla", 2020);
            // Auto coche2 = new Auto("Honda", "Civic", 2019);
            // coche1.MostrarInfo();
            // coche2.MostrarInfo();
            // coche1._anio = 2021; // modificar el año del coche1
            // coche1.MostrarInfo();

            //---------------------------------Aprendiz---------------------------------
            // Console.WriteLine("Ingrese el nombre del aprendiz: ");
            // string nombre = Console.ReadLine();
            // Console.WriteLine("Ingrese la edad del aprendiz: ");
            // int edad = int.Parse(Console.ReadLine());
            // Console.WriteLine("Ingrese la direccion del aprendiz: ");
            // string direccion = Console.ReadLine();
            // // Crear objeto
            // Aprendiz estudiante = new Aprendiz(nombre, edad, direccion);
            // estudiante.EsMayorDeEdad();

            //---------------------------------ProductoCRUD (ejemplo)-------------------
            // ProductoCRUD productoCRUD = new ProductoCRUD();
            // bool continuar = true;
            // while (true)
            // {
            //     Console.WriteLine("\nSeleccione una opción");
            //     Console.WriteLine("1. Crear producto");
            //     Console.WriteLine("2. Listar producto");
            //     Console.WriteLine("3. Actualizar producto");
            //     int opcion = int.Parse(Console.ReadLine());
            //     switch (opcion)
            //     {
            //         case 1:
            //             productoCRUD.CrearProducto();
            //             break;
            //         case 2:
            //             productoCRUD.LeerProductos();
            //             break;
            //         case 3:
            //             productoCRUD.ActualizarProducto();
            //             break;
            //     }
            // }


            //---------------------------------------Taller--------------------------------------------------

            // A partir de aquí están los puntos del taller (Punto 1.... etc).
            // Lo que está arriba se mantiene comentado (ejemplos previos: Aprendiz, ProductoCRUD).

            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("\n--- Menú Taller ---");
                Console.WriteLine("1. Ejercicio1 - Préstamo");
                Console.WriteLine("2. Ejercicio2 - Colilla de pago");
                Console.WriteLine("3. Punto3 - Persona");
                Console.WriteLine("4. Punto4 - Biblioteca");
                Console.WriteLine("5. Punto5 - Matrícula");
                Console.WriteLine("6. Punto6 - COMPUTRONIC");
                Console.WriteLine("7. Punto7 - Accidentes");
                Console.WriteLine("8. Punto8 - Bonos TikTok");
                Console.WriteLine("9. Punto9 - Carga Camiones");
                Console.WriteLine("10. Salir");
                Console.Write("Seleccione un punto: ");
                
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        EjecutarEjercicio1();
                        break;
                    case "2":
                        EjecutarEjercicio2();
                        break;
                    case "3":
                        EjecutarPersona();
                        break;
                    case "4":
                        var biblioteca = new Biblioteca();
                        EjecutarBiblioteca(biblioteca);
                        break;
                    case "5":
                        EjecutarMatricula();
                        break;
                    case "6":
                        EjecutarComputronic();
                        break;
                    case "7":
                        EjecutarAccidentes();
                        break;
                    case "8":
                        EjecutarBonosTikTok();
                        break;
                    case "9":
                        EjecutarCargaCamiones();
                        break;
                    case "10":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }
        }

        //punto 1
        static void EjecutarEjercicio1()
        {
            const float interes = 0.05f;
            const int anios = 5;

            Console.Write("Ingrese el monto del préstamo: ");
            if (!float.TryParse(Console.ReadLine(), out float prestamo))
            {
                Console.WriteLine("Entrada inválida. Volviendo al menú.");
                return;
            }

            float interesAnual = prestamo * interes;
            float interesTrimestre = interesAnual / 4f;
            float interesMes = interesAnual / 12f;
            float totalIntereses = interesAnual * anios;
            float totalPagar = prestamo + totalIntereses;

            Console.WriteLine("\n--- RESULTADOS ---");
            Console.WriteLine("Intereses pagados en un año: " + interesAnual);
            Console.WriteLine("Intereses pagados en el tercer trimestre del año: " + interesTrimestre);
            Console.WriteLine("Intereses pagados en el primer mes: " + interesMes);
            Console.WriteLine("Total de intereses pagados en 5 años: " + totalIntereses);
            Console.WriteLine("Total a pagar (capital + intereses): " + totalPagar);
        }

        //punto 2
        static void EjecutarEjercicio2()
        {
            const float EPS = 0.125f;
            const float Pensiones = 0.16f;

            Console.Write("Ingrese el salario mensual del empleado: ");
            if (!float.TryParse(Console.ReadLine(), out float salario))
            {
                Console.WriteLine("Entrada inválida. Volviendo al menú.");
                return;
            }

            Console.Write("Ingrese el valor del ahorro mensual programado: ");
            if (!float.TryParse(Console.ReadLine(), out float ahorroMensual))
            {
                Console.WriteLine("Entrada inválida. Volviendo al menú.");
                return;
            }

            float DescuentoSalud = salario * EPS;
            float DescuentoPension = salario * Pensiones;
            float totalDescuentos = DescuentoSalud + DescuentoPension + ahorroMensual;
            float totalRecibir = salario - totalDescuentos;

            Console.WriteLine("\n--- Colilla de pago ---");
            Console.WriteLine("Salario del empleado: " + salario);
            Console.WriteLine("Ahorro mensual: " + ahorroMensual);
            Console.WriteLine("Descuento por salud: " + DescuentoSalud);
            Console.WriteLine("Descuento por pension: " + DescuentoPension);
            Console.WriteLine("Total a recibir: " + totalRecibir);
        }

    

        //punto 3
        static void EjecutarPersona()
        {
            Console.WriteLine("\n--- Punto 3: Persona ---");
            var persona = Persona.CrearDesdeEntrada();
            bool volver = false;
            while (!volver)
            {
                Console.WriteLine("\n1. Imprimir detalles");
                Console.WriteLine("2. Calcular edad en días");
                Console.WriteLine("3. Editar información");
                Console.WriteLine("4. Volver");
                Console.Write("Seleccione: ");
                string op = Console.ReadLine();
                switch (op)
                {
                    case "1": persona.ImprimirDetalles(); break;
                    case "2": Console.WriteLine($"Edad en días: {persona.CalcularEdadEnDias()}"); break;
                    case "3": persona.EditarInformacion(); break;
                    case "4": volver = true; break;
                    default: Console.WriteLine("Opción inválida."); break;
                }
            }
        }

        //-----------------punto 4-----------------------
        static void EjecutarBiblioteca(Biblioteca biblioteca)
        {
            bool volver = false;
            while (!volver)
            {
                Console.WriteLine("\n1. Agregar libro");
                Console.WriteLine("2. Listar libros");
                Console.WriteLine("3. Buscar por título");
                Console.WriteLine("4. Volver");
                Console.Write("Opción: ");
                string op = Console.ReadLine();
                switch (op)
                {
                    case "1":
                        Console.Write("Título: ");
                        string titulo = Console.ReadLine();
                        Console.Write("Autor: ");
                        string autor = Console.ReadLine();
                        Console.Write("Editorial: ");
                        string editorial = Console.ReadLine();
                        Console.Write("Año: ");
                        int.TryParse(Console.ReadLine(), out int anio);
                        biblioteca.AgregarLibro(new Libro(titulo, autor, editorial, anio));
                        break;
                    case "2": biblioteca.ListarLibros(); break;
                    case "3":
                        Console.Write("Título a buscar: ");
                        string bus = Console.ReadLine();
                        var encontrado = biblioteca.BuscarPorTitulo(bus);
                        if (encontrado != null) encontrado.ImprimirDetalles(); else Console.WriteLine("No se encontró el libro.");
                        break;
                    case "4": volver = true; break;
                    default: Console.WriteLine("Opción inválida."); break;
                }
            }
        }

        //-----------------punto 5-----------------------
        static void EjecutarMatricula()
        {
            const int valorPorCredito = 200000;

            int inscritosIng = 0;
            int inscritosPsic = 0;
            int inscritosEco = 0;
            int inscritosCom = 0;
            int inscritosAdm = 0;

            int totalCreditos = 0;
            int totalSinDescuento = 0; 
            int totalDescuentos = 0;   

            Console.Write("Ingrese la cantidad de estudiantes a matricular: ");
            if (!int.TryParse(Console.ReadLine(), out int numEstudiantes) || numEstudiantes <= 0)
            {
                Console.WriteLine("Número inválido. Volviendo al menú.");
                return;
            }

            for (int i = 0; i < numEstudiantes; i++)
            {
                Console.WriteLine($"\nEstudiante {i + 1}:");
                Console.WriteLine("1 - Ingeniería de Sistemas (20 créditos)");
                Console.WriteLine("2 - Psicología (16 créditos)");
                Console.WriteLine("3 - Economía (18 créditos)");
                Console.WriteLine("4 - Comunicación Social (18 créditos)");
                Console.WriteLine("5 - Administración de Empresas (20 créditos)");

                Console.Write("Seleccione el número del programa (1-5): ");
                if (!int.TryParse(Console.ReadLine(), out int seleccion) || seleccion < 1 || seleccion > 5)
                {
                    Console.WriteLine("Selección inválida. Se asigna Ingeniería de Sistemas por defecto.");
                    seleccion = 1;
                }

                int credits = 0;
                int descuentoPorcentaje = 0;
                switch (seleccion)
                {
                    case 1: credits = 20; descuentoPorcentaje = 18; inscritosIng++; break;
                    case 2: credits = 16; descuentoPorcentaje = 12; inscritosPsic++; break;
                    case 3: credits = 18; descuentoPorcentaje = 10; inscritosEco++; break;
                    case 4: credits = 18; descuentoPorcentaje = 5;  inscritosCom++; break;
                    case 5: credits = 20; descuentoPorcentaje = 15; inscritosAdm++; break;
                }

                totalCreditos += credits;
                int valor = credits * valorPorCredito; 
                totalSinDescuento += valor;

                Console.Write("Forma de pago - efectivo (E) o línea (L): ");
                string pago = Console.ReadLine();
                char pagoChar = string.IsNullOrWhiteSpace(pago) ? 'L' : char.ToUpper(pago[0]);

                if (pagoChar == 'E')
                {
                    int descuento = (valor * descuentoPorcentaje) / 100;
                    totalDescuentos += descuento;
                }
            }

            int valorNeto = totalSinDescuento - totalDescuentos;

            Console.WriteLine("\n--- Resultados Matrícula Tercer Periodo 2020 ---");
            Console.WriteLine($"Ingeniería de Sistemas: {inscritosIng} estudiantes");
            Console.WriteLine($"Psicología: {inscritosPsic} estudiantes");
            Console.WriteLine($"Economía: {inscritosEco} estudiantes");
            Console.WriteLine($"Comunicación Social: {inscritosCom} estudiantes");
            Console.WriteLine($"Administración de Empresas: {inscritosAdm} estudiantes");

            Console.WriteLine($"Total de créditos inscritos: {totalCreditos}");
            Console.WriteLine($"Valor total sin descuentos: {totalSinDescuento}");
            Console.WriteLine($"Valor total de descuentos aplicados: {totalDescuentos}");
            Console.WriteLine($"Valor neto de las inscripciones: {valorNeto}");
        }


        //-----------------punto 6-----------------------
        static void EjecutarComputronic()
        {
            const int pagoBase = 500000;

            Console.Write("Ingrese la cantidad de empleados: ");
            if (!int.TryParse(Console.ReadLine(), out int numEmpleados) || numEmpleados <= 0)
            {
                Console.WriteLine("Entrada inválida. Volviendo al menú.");
                return;
            }

            for (int e = 0; e < numEmpleados; e++)
            {
                Console.WriteLine($"\nEmpleado {e + 1}:");
                Console.Write("Ingrese la cantidad de ventas realizadas por el empleado: ");
                if (!int.TryParse(Console.ReadLine(), out int numVentas) || numVentas < 0)
                {
                    Console.WriteLine("Entrada inválida. Se asume 0 ventas.");
                    numVentas = 0;
                }

                int countMenorIgual300 = 0;
                int countEntre300y800 = 0;
                int countMayorIgual800 = 0;
                int totalVentasEmpleado = 0;
                int totalBonificacionEmpleado = 0;

                for (int v = 0; v < numVentas; v++)
                {
                    Console.Write($"Valor venta {v + 1}: ");
                    if (!int.TryParse(Console.ReadLine(), out int valor) || valor < 0)
                    {
                        Console.WriteLine("Valor inválido. Se usa 0.");
                        valor = 0;
                    }

                    totalVentasEmpleado += valor;

                    if (valor <= 300000) countMenorIgual300++;
                    else if (valor < 800000) countEntre300y800++;
                

                    
                    int bono = 0;
                    if (valor <= 400000)
                    {
                        bono = (valor * 3) / 100; 
                    }
                    else if (valor <= 800000)
                    {
                        bono = (valor * 5) / 100; 
                    }
                    else
                    {
                        bono = (valor * 10) / 100;
                    }

                    totalBonificacionEmpleado += bono;
                }

                int pagoTotal = pagoBase + totalBonificacionEmpleado;

                Console.WriteLine("\n--- Resumen empleado ---");
                Console.WriteLine($"Ventas <= $300.000: {countMenorIgual300}");
                Console.WriteLine($"Ventas > $300.000 y < $800.000: {countEntre300y800}");
                Console.WriteLine($"Ventas >= $800.000: {countMayorIgual800}");
                Console.WriteLine($"Total ventas (monto): {totalVentasEmpleado}");
                Console.WriteLine($"Bonificación total: {totalBonificacionEmpleado}");
                Console.WriteLine($"Pago básico: {pagoBase}");
                Console.WriteLine($"Pago total a recibir: {pagoTotal}");
            }
        }

        //Punto 7
        static void EjecutarAccidentes()
        {
            Console.Write("Ingrese la cantidad de conductores: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Número inválido. Volviendo al menú.");
                return;
            }

            int menores30 = 0;
            int hombres = 0;
            int mujeres = 0;
            int hombres12a30 = 0;
            int fueraBogota = 0;

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nConductor {i + 1}:");

                Console.Write("Edad: ");
                int.TryParse(Console.ReadLine(), out int edad);

                Console.Write("Sexo (1=Femenino,2=Masculino): ");
                int.TryParse(Console.ReadLine(), out int sexo);

                Console.Write("Registro (1=Bogotá,2=Otras ciudades): ");
                int.TryParse(Console.ReadLine(), out int registro);

                if (edad < 30) menores30++;

                if (sexo == 2) {
                    hombres++;
                    if (edad >= 12 && edad <= 30) hombres12a30++;
                } else if (sexo == 1) {
                    mujeres++;
                }

                if (registro == 2) fueraBogota++;
            }

            double pctMenores30 = (double)menores30 *100.0 / n;
            double pctHombres = (double)hombres *100.0 / n;
            double pctMujeres = (double)mujeres *100.0 / n;
            double pctHombres12a30 = (double)hombres12a30 *100.0 / n;
            double pctFueraBogota = (double)fueraBogota *100.0 / n;

            Console.WriteLine("\n--- Estadísticas accidentes ---");
            Console.WriteLine("% menores de30: " + pctMenores30.ToString("F2") + "%");
            Console.WriteLine("% hombres: " + pctHombres.ToString("F2") + "%");
            Console.WriteLine("% mujeres: " + pctMujeres.ToString("F2") + "%");
            Console.WriteLine("% hombres (12-30): " + pctHombres12a30.ToString("F2") + "%");
            Console.WriteLine("% carros fuera de Bogotá: " + pctFueraBogota.ToString("F2") + "%");
        }

        //Punto 8
        static void EjecutarBonosTikTok()
        {
            Console.Write("Ingrese la cantidad de empleados: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <=0)
            {
                Console.WriteLine("Número inválido. Volviendo al menú.");
                return;
            }

            int[] mesesCuenta = new int[13]; 
            int[] mesesElegibles = new int[13];
            int sumaEdades =0;
            DateTime hoy = DateTime.Today;
            const int BONO =150000;

            for (int i =0; i < n; i++)
            {
                Console.WriteLine($"\nEmpleado {i +1}:");
                DateTime fecha;
                while (true)
                {
                    Console.Write("Fecha de nacimiento (dd/MM/yyyy): ");
                    string entrada = Console.ReadLine();
                    if (DateTime.TryParse(entrada, out fecha)) break;
                    Console.WriteLine("Fecha inválida, intente de nuevo.");
                }

                int edad = hoy.Year - fecha.Year;
                if (hoy < fecha.AddYears(edad)) edad--;

                sumaEdades += edad;

                int mes = fecha.Month;
                mesesCuenta[mes]++;
                if (edad >18 && edad <50) mesesElegibles[mes]++;
            }

            double promedioEdades = (double)sumaEdades / n;
            string[] nombresMes = new string[] { "", "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" };

            Console.WriteLine("\n--- Bonos TikTok ---");
            Console.WriteLine("Promedio de edades: " + promedioEdades.ToString("F2"));
            Console.WriteLine();
            Console.WriteLine("Mes\tEmpleados\tDinero en Bonos");

            int totalDinero =0;
            for (int m =1; m <=12; m++)
            {
                int c = mesesCuenta[m];
                int dinero = mesesElegibles[m] * BONO;
                totalDinero += dinero;
                if (c >0)
                {
                    Console.WriteLine(nombresMes[m] + "\t" + c + " empleados\t" + "$" + dinero.ToString("N0"));
                }
            }

            Console.WriteLine("\nTotal dinero a pagar en bonos: " + "$" + totalDinero.ToString("N0"));
        }

        //Punto 9
        static void EjecutarCargaCamiones()
        {
            const int camionesPorDia =20;
            const int capacidadMinCamion =18000;
            const int capacidadMaxCamion =28000;
            const int capacidadDefecto =20000;
            const int tanqueMin =3000;
            const int tanqueMax =9000;

            Console.WriteLine("\n--- Carga de Camiones ---");
            int[] capacidades = new int[camionesPorDia];
            for (int i =0; i < camionesPorDia; i++)
            {
                Console.Write($"Capacidad camión {i +1} ({capacidadMinCamion}-{capacidadMaxCamion}) [ENTER para {capacidadDefecto}]: ");
                string s = Console.ReadLine();
                int cap;
                if (!int.TryParse(s, out cap) || cap < capacidadMinCamion || cap > capacidadMaxCamion)
                {
                    cap = capacidadDefecto;
                }
                capacidades[i] = cap;
            }

            Console.Write("\nIngrese la cantidad de tanques en la línea de producción: ");
            if (!int.TryParse(Console.ReadLine(), out int cantidadTanques) || cantidadTanques <=0)
            {
                Console.WriteLine("Número inválido. Volviendo al menú.");
                return;
            }

            int[] tanques = new int[cantidadTanques];
            for (int t =0; t < cantidadTanques; t++)
            {
                Console.Write($"Volumen tanque {t +1} ({tanqueMin}-{tanqueMax}): ");
                if (!int.TryParse(Console.ReadLine(), out int vol) || vol < tanqueMin || vol > tanqueMax)
                {
                    Console.WriteLine($"Valor inválido. Se usará {tanqueMin}.");
                    vol = tanqueMin;
                }
                tanques[t] = vol;
            }

            int indiceCamion =0;
            int cargaActual =0;
            int[] cargado = new int[camionesPorDia];
            int[] tanquesPorCamion = new int[camionesPorDia];
            int indiceTanque =0;

            while (indiceCamion < camionesPorDia && indiceTanque < cantidadTanques)
            {
                int vol = tanques[indiceTanque];

                if (cargaActual + vol > capacidades[indiceCamion])
                {
                    cargado[indiceCamion] = cargaActual;
                    indiceCamion++;
                    cargaActual =0;
                    continue;
                }

                cargaActual += vol;
                tanquesPorCamion[indiceCamion]++;
                indiceTanque++;

                if (cargaActual == capacidades[indiceCamion])
                {
                    cargado[indiceCamion] = cargaActual;
                    indiceCamion++;
                    cargaActual =0;
                }
            }

            if (indiceCamion < camionesPorDia && cargaActual >0)
            {
                cargado[indiceCamion] = cargaActual;
                indiceCamion++;
            }

            Console.WriteLine("\n--- Resultado de la carga ---");
            int totalCargado =0;
            int camionesUsados =0;
            for (int i =0; i < camionesPorDia; i++)
            {
                if (cargado[i] >0)
                {
                    Console.WriteLine($"Camión {i +1}: {cargado[i]} litros / Capacidad {capacidades[i]} litros - Tanques: {tanquesPorCamion[i]}");
                    totalCargado += cargado[i];
                    camionesUsados++;
                }
            }

            Console.WriteLine($"\nTotal camiones usados: {camionesUsados} de {camionesPorDia}");
            Console.WriteLine($"Total litros cargados: {totalCargado}");
            Console.WriteLine($"Tanques procesados (cargados): {indiceTanque} de {cantidadTanques}");
            if (indiceTanque < cantidadTanques)
            {
                Console.WriteLine($"Tanques restantes sin cargar: {cantidadTanques - indiceTanque}");
            }
        }
    }
}



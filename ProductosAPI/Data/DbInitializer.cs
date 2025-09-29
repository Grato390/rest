using Microsoft.EntityFrameworkCore;
using ProductosAPI.Models;

namespace ProductosAPI.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // Asegurar que la base de datos esté creada
            context.Database.EnsureCreated();

            // Verificar si ya hay datos
            if (context.Materias.Any())
            {
                return; // La base de datos ya tiene datos
            }

            // Crear materias de ejemplo
            var materias = new Materia[]
            {
                new Materia { Nombre = "Programación I", Descripcion = "Fundamentos de programación con C#", Codigo = "PROG101", Creditos = 4, Profesor = "Dr. Carlos Mendoza", Activa = true },
                new Materia { Nombre = "Base de Datos", Descripcion = "Diseño y administración de bases de datos", Codigo = "BD201", Creditos = 3, Profesor = "Ing. Ana García", Activa = true },
                new Materia { Nombre = "Desarrollo Web", Descripcion = "Desarrollo de aplicaciones web con ASP.NET", Codigo = "WEB301", Creditos = 4, Profesor = "Lic. Roberto Silva", Activa = true },
                new Materia { Nombre = "Matemáticas Discretas", Descripcion = "Lógica matemática y estructuras discretas", Codigo = "MATH101", Creditos = 3, Profesor = "Dr. María López", Activa = true },
                new Materia { Nombre = "Algoritmos y Estructuras", Descripcion = "Análisis y diseño de algoritmos eficientes", Codigo = "ALG201", Creditos = 4, Profesor = "Dr. José Ramírez", Activa = true },
                new Materia { Nombre = "Ingeniería de Software", Descripcion = "Metodologías de desarrollo de software", Codigo = "IS301", Creditos = 3, Profesor = "Ing. Carmen Torres", Activa = true },
                new Materia { Nombre = "Redes de Computadoras", Descripcion = "Fundamentos de redes y protocolos", Codigo = "RED201", Creditos = 3, Profesor = "Ing. Luis Herrera", Activa = true },
                new Materia { Nombre = "Inteligencia Artificial", Descripcion = "Algoritmos de IA y machine learning", Codigo = "IA401", Creditos = 4, Profesor = "Dr. Elena Vargas", Activa = true }
            };

            foreach (var materia in materias)
            {
                context.Materias.Add(materia);
            }
            context.SaveChanges();

            // Crear alumnos de ejemplo
            var alumnos = new Alumno[]
            {
                // Programación I
                new Alumno { Nombre = "Juan", Apellido = "Pérez", Email = "juan.perez@universidad.edu", Edad = 20, Telefono = "555-0101", FechaInscripcion = DateTime.Now.AddDays(-30), Activo = true, MateriaId = 1 },
                new Alumno { Nombre = "María", Apellido = "González", Email = "maria.gonzalez@universidad.edu", Edad = 19, Telefono = "555-0102", FechaInscripcion = DateTime.Now.AddDays(-25), Activo = true, MateriaId = 1 },
                new Alumno { Nombre = "Carlos", Apellido = "Rodríguez", Email = "carlos.rodriguez@universidad.edu", Edad = 21, Telefono = "555-0103", FechaInscripcion = DateTime.Now.AddDays(-20), Activo = true, MateriaId = 1 },
                new Alumno { Nombre = "Ana", Apellido = "Martínez", Email = "ana.martinez@universidad.edu", Edad = 20, Telefono = "555-0104", FechaInscripcion = DateTime.Now.AddDays(-15), Activo = true, MateriaId = 1 },

                // Base de Datos
                new Alumno { Nombre = "Luis", Apellido = "Hernández", Email = "luis.hernandez@universidad.edu", Edad = 22, Telefono = "555-0105", FechaInscripcion = DateTime.Now.AddDays(-28), Activo = true, MateriaId = 2 },
                new Alumno { Nombre = "Laura", Apellido = "Díaz", Email = "laura.diaz@universidad.edu", Edad = 19, Telefono = "555-0106", FechaInscripcion = DateTime.Now.AddDays(-22), Activo = true, MateriaId = 2 },
                new Alumno { Nombre = "Diego", Apellido = "Morales", Email = "diego.morales@universidad.edu", Edad = 21, Telefono = "555-0107", FechaInscripcion = DateTime.Now.AddDays(-18), Activo = true, MateriaId = 2 },
                new Alumno { Nombre = "Sofía", Apellido = "Jiménez", Email = "sofia.jimenez@universidad.edu", Edad = 20, Telefono = "555-0108", FechaInscripcion = DateTime.Now.AddDays(-12), Activo = true, MateriaId = 2 },

                // Desarrollo Web
                new Alumno { Nombre = "Andrés", Apellido = "Castro", Email = "andres.castro@universidad.edu", Edad = 23, Telefono = "555-0109", FechaInscripcion = DateTime.Now.AddDays(-35), Activo = true, MateriaId = 3 },
                new Alumno { Nombre = "Valentina", Apellido = "Ruiz", Email = "valentina.ruiz@universidad.edu", Edad = 20, Telefono = "555-0110", FechaInscripcion = DateTime.Now.AddDays(-30), Activo = true, MateriaId = 3 },
                new Alumno { Nombre = "Sebastián", Apellido = "Vargas", Email = "sebastian.vargas@universidad.edu", Edad = 21, Telefono = "555-0111", FechaInscripcion = DateTime.Now.AddDays(-25), Activo = true, MateriaId = 3 },
                new Alumno { Nombre = "Camila", Apellido = "Torres", Email = "camila.torres@universidad.edu", Edad = 19, Telefono = "555-0112", FechaInscripcion = DateTime.Now.AddDays(-20), Activo = true, MateriaId = 3 },

                // Matemáticas Discretas
                new Alumno { Nombre = "Miguel", Apellido = "Flores", Email = "miguel.flores@universidad.edu", Edad = 20, Telefono = "555-0113", FechaInscripcion = DateTime.Now.AddDays(-32), Activo = true, MateriaId = 4 },
                new Alumno { Nombre = "Isabella", Apellido = "Ramos", Email = "isabella.ramos@universidad.edu", Edad = 19, Telefono = "555-0114", FechaInscripcion = DateTime.Now.AddDays(-28), Activo = true, MateriaId = 4 },
                new Alumno { Nombre = "Nicolás", Apellido = "Herrera", Email = "nicolas.herrera@universidad.edu", Edad = 21, Telefono = "555-0115", FechaInscripcion = DateTime.Now.AddDays(-24), Activo = true, MateriaId = 4 },
                new Alumno { Nombre = "Gabriela", Apellido = "Mendoza", Email = "gabriela.mendoza@universidad.edu", Edad = 20, Telefono = "555-0116", FechaInscripcion = DateTime.Now.AddDays(-16), Activo = true, MateriaId = 4 },

                // Algoritmos y Estructuras
                new Alumno { Nombre = "Fernando", Apellido = "Guerrero", Email = "fernando.guerrero@universidad.edu", Edad = 22, Telefono = "555-0117", FechaInscripcion = DateTime.Now.AddDays(-40), Activo = true, MateriaId = 5 },
                new Alumno { Nombre = "Alejandra", Apellido = "Paredes", Email = "alejandra.paredes@universidad.edu", Edad = 20, Telefono = "555-0118", FechaInscripcion = DateTime.Now.AddDays(-35), Activo = true, MateriaId = 5 },
                new Alumno { Nombre = "Ricardo", Apellido = "Vega", Email = "ricardo.vega@universidad.edu", Edad = 21, Telefono = "555-0119", FechaInscripcion = DateTime.Now.AddDays(-30), Activo = true, MateriaId = 5 },
                new Alumno { Nombre = "Daniela", Apellido = "Cruz", Email = "daniela.cruz@universidad.edu", Edad = 19, Telefono = "555-0120", FechaInscripcion = DateTime.Now.AddDays(-22), Activo = true, MateriaId = 5 },

                // Ingeniería de Software
                new Alumno { Nombre = "Alejandro", Apellido = "Medina", Email = "alejandro.medina@universidad.edu", Edad = 23, Telefono = "555-0121", FechaInscripcion = DateTime.Now.AddDays(-38), Activo = true, MateriaId = 6 },
                new Alumno { Nombre = "Paola", Apellido = "Sánchez", Email = "paola.sanchez@universidad.edu", Edad = 20, Telefono = "555-0122", FechaInscripcion = DateTime.Now.AddDays(-33), Activo = true, MateriaId = 6 },
                new Alumno { Nombre = "Javier", Apellido = "Luna", Email = "javier.luna@universidad.edu", Edad = 21, Telefono = "555-0123", FechaInscripcion = DateTime.Now.AddDays(-28), Activo = true, MateriaId = 6 },
                new Alumno { Nombre = "Natalia", Apellido = "Espinoza", Email = "natalia.espinoza@universidad.edu", Edad = 20, Telefono = "555-0124", FechaInscripcion = DateTime.Now.AddDays(-20), Activo = true, MateriaId = 6 },

                // Redes de Computadoras
                new Alumno { Nombre = "Roberto", Apellido = "Aguilar", Email = "roberto.aguilar@universidad.edu", Edad = 22, Telefono = "555-0125", FechaInscripcion = DateTime.Now.AddDays(-36), Activo = true, MateriaId = 7 },
                new Alumno { Nombre = "Mónica", Apellido = "Delgado", Email = "monica.delgado@universidad.edu", Edad = 19, Telefono = "555-0126", FechaInscripcion = DateTime.Now.AddDays(-31), Activo = true, MateriaId = 7 },
                new Alumno { Nombre = "Eduardo", Apellido = "Peña", Email = "eduardo.pena@universidad.edu", Edad = 21, Telefono = "555-0127", FechaInscripcion = DateTime.Now.AddDays(-26), Activo = true, MateriaId = 7 },
                new Alumno { Nombre = "Adriana", Apellido = "Rojas", Email = "adriana.rojas@universidad.edu", Edad = 20, Telefono = "555-0128", FechaInscripcion = DateTime.Now.AddDays(-18), Activo = true, MateriaId = 7 },

                // Inteligencia Artificial
                new Alumno { Nombre = "Héctor", Apellido = "Campos", Email = "hector.campos@universidad.edu", Edad = 23, Telefono = "555-0129", FechaInscripcion = DateTime.Now.AddDays(-42), Activo = true, MateriaId = 8 },
                new Alumno { Nombre = "Lucía", Apellido = "Molina", Email = "lucia.molina@universidad.edu", Edad = 20, Telefono = "555-0130", FechaInscripcion = DateTime.Now.AddDays(-37), Activo = true, MateriaId = 8 },
                new Alumno { Nombre = "Óscar", Apellido = "Reyes", Email = "oscar.reyes@universidad.edu", Edad = 21, Telefono = "555-0131", FechaInscripcion = DateTime.Now.AddDays(-32), Activo = true, MateriaId = 8 },
                new Alumno { Nombre = "Patricia", Apellido = "Navarro", Email = "patricia.navarro@universidad.edu", Edad = 22, Telefono = "555-0132", FechaInscripcion = DateTime.Now.AddDays(-24), Activo = true, MateriaId = 8 }
            };

            foreach (var alumno in alumnos)
            {
                context.Alumnos.Add(alumno);
            }
            context.SaveChanges();
        }
    }
}

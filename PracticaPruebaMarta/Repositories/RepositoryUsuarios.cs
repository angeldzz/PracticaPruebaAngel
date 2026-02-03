using Microsoft.Data.SqlClient;
using PracticaPruebaMarta.Models;
using System.Data;

namespace PracticaPruebaMarta.Repositories
{
    #region ProceduresYViews
    /*
    CREATE VIEW vw_inscripciones_completa
AS
SELECT
    -- Curso
    c.IDCURSO,
    c.NOMBRE        AS NombreCurso,
    c.FECHAINICIO,
    c.FECHAFIN,
    c.ACTIVO,

    -- Usuario
    u.IDUSUARIO,
    u.NOMBRE        AS NombreUsuario,
    u.APELLIDOS,
    u.EMAIL,
    u.IMAGEN,

    -- Inscripción
    i.id_inscripcion,
    i.quiere_ser_capitan,
    i.fecha_inscripcion,

    -- Evento
    e.id_evento,
    e.IdProfesor,
    e.fecha_evento,

    -- Relación evento-actividad
    ea.IdEventoActividad,
    ea.IdActividad
FROM inscripciones i
INNER JOIN USUARIOSTAJAMAR u
    ON i.id_usuario = u.IDUSUARIO
INNER JOIN CURSOSTAJAMAR c
    ON u.IDCURSO = c.IDCURSO
INNER JOIN evento_actividades ea
    ON i.IdEventoActividad = ea.IdEventoActividad
INNER JOIN eventos e
    ON ea.IdEvento = e.id_evento;
GO

SELECT * FROM vw_inscripciones_completa;
     */
    #endregion
    public class RepositoryUsuarios
    {

        private DataSet ds;
        string connectionString = "Data Source=LOCALHOST\\DEVELOPER;Initial Catalog=RetoMarta;Persist Security Info=True;User ID=SA;Trust Server Certificate=True";

        public RepositoryUsuarios()
        {
            this.ds = new DataSet();
            string sql = "SELECT * FROM USUARIOSTAJAMAR";
            SqlDataAdapter adUsuarios = new SqlDataAdapter("SELECT * FROM USUARIOSTAJAMAR", connectionString);
            SqlDataAdapter adInscripcionesCompletas = new SqlDataAdapter("SELECT * FROM vw_inscripciones_completa", connectionString);

            adUsuarios.Fill(ds, "Usuarios");
            adInscripcionesCompletas.Fill(ds, "InscripcionesCompletas");
        }
        public List<Usuario> GetUsuarios()
        {
            var consulta = from DataRow datos in this.ds.Tables["Usuarios"].Rows 
                           select datos;
            List<Usuario> usuarios = new List<Usuario>();
            foreach (var row in consulta)
            {
                Usuario usuario = new Usuario();
                usuario.IDUSUARIO = row.Field<int>("IDUSUARIO");
                usuario.NOMBRE = row.Field<string>("NOMBRE");
                usuario.APELLIDOS = row.Field<string>("APELLIDOS");
                usuario.EMAIL = row.Field<string>("EMAIL");
                usuario.IMAGEN = row.Field<string>("IMAGEN");
                usuario.IDCURSO = row.Field<int>("IDCURSO");
                usuarios.Add(usuario);
            }
            return usuarios;
        }

        public List<InscripcionCompleta> GetInscripcionesCompletas(int idUsuario)
        {
            var consulta = from DataRow datos in this.ds.Tables["InscripcionesCompletas"].Rows
                           where datos.Field<int>("IDUSUARIO") == idUsuario
                           select datos;
            List<InscripcionCompleta> inscripciones = new List<InscripcionCompleta>();
            foreach (var row in consulta)
            {
                InscripcionCompleta inscripcion = new InscripcionCompleta();
                
                // Curso
                inscripcion.IDCURSO = row.Field<int>("IDCURSO");
                inscripcion.NombreCurso = row.Field<string>("NombreCurso");
                inscripcion.FECHAINICIO = row.Field<DateTime>("FECHAINICIO");
                inscripcion.FECHAFIN = row.Field<DateTime>("FECHAFIN");
                inscripcion.ACTIVO = row.Field<bool>("ACTIVO");

                // Usuario
                inscripcion.IDUSUARIO = row.Field<int>("IDUSUARIO");
                inscripcion.NombreUsuario = row.Field<string>("NombreUsuario");
                inscripcion.APELLIDOS = row.Field<string>("APELLIDOS");
                inscripcion.EMAIL = row.Field<string>("EMAIL");
                inscripcion.IMAGEN = row.Field<string>("IMAGEN");

                // Inscripción
                inscripcion.id_inscripcion = row.Field<int>("id_inscripcion");
                inscripcion.quiere_ser_capitan = row.Field<bool>("quiere_ser_capitan");
                inscripcion.fecha_inscripcion = row.Field<DateTime>("fecha_inscripcion");

                // Evento
                inscripcion.id_evento = row.Field<int>("id_evento");
                inscripcion.IdProfesor = row.Field<int>("IdProfesor");
                inscripcion.fecha_evento = row.Field<DateTime>("fecha_evento");

                // Relación evento-actividad
                inscripcion.IdEventoActividad = row.Field<int>("IdEventoActividad");
                inscripcion.IdActividad = row.Field<int>("IdActividad");

                inscripciones.Add(inscripcion);
            }
            return inscripciones;
        }

    }
}

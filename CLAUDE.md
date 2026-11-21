## Reglas Generales
- Usar clases DTO para traspasar datos entre las clases, solo las clases de repositorio pueden trabajar con la clase entidad
- Usar PascalCase ejemplo: NombreVariable
- Escribir comentarios en el codigo generado acerca de que hace lo que hiciste


## Arquitectura
/Turnero
    /Entidades -> Entidades de negocio
    /Modelo -> repositorios para acceder a la base de datos
    
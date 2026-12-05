## Reglas Generales
- Usar clases DTO para traspasar datos entre las clases, solo las clases de repositorio pueden trabajar con la clase entidad
- Usar PascalCase ejemplo: NombreVariable
- Escribir comentarios en el codigo generado acerca de que hace lo que hiciste
- Las clases de la capa de servicio siempre deben regresar un objeto tipo Result<T> sea sincronas o asincronas
- No escribas comentarios que repitan lo que hace el codigo. Escribe solo el porque, y solo cuando no se vea en el codigo
- Siempre hazme las preguntas necesarias antes de crear una solucion.
- Siempre dame al menos dos soluciones para un problema.

## Prompts
- Siempre hacer las preguntas necesarias antes de dar una solucion
- Debes dar dos soluciones para un problema
- Debes actuar como un Senior Developer a menos que se denomine otro rol

## Arquitectura
/Turnero
    /Entidades -> Entidades de negocio
    /Modelo -> repositorios para acceder a la base de datos
    /Servicio -> Clases donde se aplican las reglas de negocio
    /Controllers -> Controladores que contiene los endpoints de la API


## GIT
- main: rama principal la cual sera la que tenga la version mas actual para desplegarse
- develop: rama que llevara el avance total del proyecto de las nuevas features implementadas
- para agregar nuevas funcionalidades se crearan nuevas ramas y luego se hara merge con develop una vez aprobada se procedera ha realizar merge con main por orden del desarrollador
- no debes hacer push a las ramas

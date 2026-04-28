# Proyecto LoL

## 1. Justificación y Motivación del Proyecto
Este proyecto ha sido creado como una página informativa para jugadores de League of Legends, donde los usuarios pueden consultar de forma rápida tanto el lore como las estadísticas de combate de sus campeones favoritos.

**Motivación:**
* **Centralización de datos:** Ofrecer una interfaz unificada para visualizar títulos, roles y atributos (ataque, defensa, magia) de cada personaje.
* **Experiencia de Usuario (UX) Avanzada:** Implementar un diseño oscuro y dorado basado en la estética oficial Hextech del juego para mejorar la inmersión del usuario.
* **Aprendizaje Técnico:** Completar el ciclo de desarrollo profesional, desde la lógica de servidor en C# hasta el despliegue real en producción utilizando **myASP.NET**.

## 2. Esquema de Arquitectura
La aplicación se sustenta sobre un stack tecnológico moderno que garantiza fluidez y un acabado visual de alto nivel:

* **Front-end:** Desarrollado con Razor Pages (HTML5/CSS3). Se ha integrado la librería GSAP (GreenSock Animation Platform) para gestionar efectos de scroll dinámicos y la implementación de un **carrusel 3D** interactivo para la selección de campeones.
* **Back-end:** Framework ASP.NET Core que actúa como motor de la aplicación, gestionando las peticiones, el enrutamiento y el procesamiento de datos.
* **Servidor/Hosting:** La aplicación está alojada en myASP.NET.
* **Gestión de Despliegue:** Se ha utilizado el flujo de trabajo `dotnet publish -c release` para optimizar el rendimiento y la entrega de archivos en el servidor.

## 3. Arquitectura Modelo-Vista-Controlador (MVC)
El código se ha organizado siguiendo el patrón **MVC**, separando estrictamente las responsabilidades para facilitar el mantenimiento:

* **Modelo (Model):** Contiene las clases de datos como : `Champion.cs`. Aquí se definen los atributos de cada campeón como el nombre, descripción, rol y niveles de estadísticas.
* **Vista (View):** Archivos `.cshtml` encargados de la capa visual. Utilizan la lógica de Razor para renderizar dinámicamente las tarjetas de campeones y se apoyan en GSAP para las transiciones y animaciones de la interfaz.
* **Controlador (Controller):** Actúa como intermediario. Recibe las entradas del usuario, filtra la lista de modelos y devuelve la información procesada a la vista correspondiente.

## 4. Propuestas de Mejora y Nuevas Funcionalidades
Para futuras versiones del proyecto, se han planificado las siguientes evoluciones:

* **Conexión con la Riot Games API:** Para actualizar los datos de forma automática según los parches oficiales del juego en tiempo real.
* **Detalle de Campeones:** Crear una vista individual por campeón que incluya guías de juego y vídeos de sus habilidades.
* **Sistema de Filtros Avanzado:** Permitir filtrar campeones por dificultad, tipo de daño o posición en el mapa (Top, Jungle, Mid, etc)

**Link:** http://mikegc2005-001-site1.ntempurl.com/


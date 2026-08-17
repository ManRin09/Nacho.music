# 🎵 Nacho.Music

> Tu reproductor de música personal en la nube impulsado por **Google Drive**, con salas de escucha colaborativa en tiempo real.

Nacho.Music es una aplicación web Fullstack diseñada para transmitir música directamente desde tu cuenta de Google Drive sin necesidad de descargar los archivos localmente (Streaming HTTP 206). Además, permite crear "Jam Rooms" para escuchar música en sincronía con tus amigos.

---

## 🛠️ Stack Tecnológico

| Capa | Tecnología |
| :--- | :--- |
| **Backend** | ASP.NET Core Web API (.NET 10) |
| **Base de Datos** | PostgreSQL 16 |
| **Frontend** | Angular 19 |
| **Estilos** | Tailwind CSS |
| **Tiempo Real** | SignalR (WebSockets) |
| **Almacenamiento**| Google Drive API v3 |
| **Infraestructura**| Docker & Docker Compose |

---

## 🏗️ Arquitectura del Sistema

El backend está construido bajo una **Arquitectura en N-Capas** aplicando principios de separación de responsabilidades y abstracción para mantener el código limpio y escalable:

*   **`Nacho.Music.Entities`**: Modelos de dominio puros (`User`, `Song`, `Playlist`). No tiene dependencias externas.
*   **`Nacho.Music.DAL` (Data Access Layer)**: Capa de persistencia. Contiene el `AppDbContext` de Entity Framework y los repositorios que se comunican con PostgreSQL y Google Drive.
*   **`Nacho.Music.BLL` (Business Logic Layer)**: El cerebro de la app. Contiene los servicios (`PlaylistService`, `SyncService`) que aplican las reglas de negocio usando interfaces del DAL.
*   **`Nacho.Music.API` (Presentación)**: Controladores HTTP que exponen los endpoints al frontend.

El frontend utiliza una arquitectura modular basada en **Features** (Auth, Player, Playlists, Jam-Room) gestionada mediante carga perezosa (Lazy Loading) y servicios Singleton en el Core.

---

## 🚀 Guía de Inicio Rápido (Local)

La forma más fácil de levantar todo el ecosistema (Base de Datos, API y Frontend) es utilizando Docker.

### 1. Pre-requisitos
*   [Docker](https://www.docker.com/) y Docker Compose instalados.
*   Credenciales de la API de Google Drive (Client ID y Secret).

### 2. Configurar Variables de Entorno
Clona el repositorio y entra a la carpeta del proyecto. Crea un archivo `.env` en la raíz copiando la plantilla base:

```bash
cp .env.example .env
